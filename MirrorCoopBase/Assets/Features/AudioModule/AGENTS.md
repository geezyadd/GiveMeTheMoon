# AudioModule — playing sounds through FMOD

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

## The idea
Every game sound goes through `IAudioService`, never through `RuntimeManager` or `AudioSource` in a feature module.
The service will grow: long and looping sounds, parameters, buses and VCAs for the settings. Sounds are local: each
peer plays a sound where it sees its cause, nothing goes over the network.

## Status
Started 2026-11-27: one-shots only. No sound goes over the network of its own: each hooks onto something every peer
already gets. Users now:
- ExplosionModule: `ExplosionPreset.Sound` at the centre when the look plays (all three presets on
  `event:/Weapon/explosion_mid` for now).
- WeaponModule: `WeaponFeelProfile.ShotSound` at the muzzle and `ImpactSound` where a shot strikes, played by
  `WeaponShotPresenter`, which shows each shot once on every peer. Pistol and knockdown gun: `blaster_shot` /
  `blaster_hit`; grenade and rocket launchers: `rocket_launch`, no impact sound (their explosion has its own); the
  turret tiers have none.
- ConstellationModule: a star of a revealed constellation lights up (`star_earning`, everyone, 2D);
  ConstellationSearchModule: the player lined the chart up (`constellation_matching`, only that player, 2D).
- WeaponModule's `DrillFeel`: `WeaponFeelProfile.FiringLoopSound` at the drill while its trigger is held
  (`drill_simple`, looped; the drill, the impact drill and the crusher drill share the profile).
- DiveModule: `DiveAsteroidFieldConfiguration.BreakSound` where a dive rock bursts (`rock_break`); `ShineSound`
  looped at a rock that glows (`rock_shine`); `CollectSound` when a
  crystal goes into the local player (`green_gem_earn`, only that player, 2D).
- PlaneModule: the engine loop of a player's plane (`PlaneEngineSound`: `plane_loop`, the space ship `spaceship_loop`), 5
  semitones lower than made, as made in a boost.
- GrabModule: `Grabbable.EquipSound` where an item comes into a hand (pickup or taken out of an inventory slot), played
  by `HeldItemRegistry` on every peer from the hand model's change. The four hand weapons use `weapon_equip`; any other
  item gets one by setting the field.

## FMOD
- The FMOD for Unity integration is in `Assets/Plugins/FMOD` (assembly `FMODUnity`); the FMOD Studio project is
  `Assets/FMOD/Project/GiveMeTheMoon/GiveMeTheMoon.fspro`, its banks are built into its `Build` folder and the editor
  reads them from there (FMOD settings: source project). Its `.cache/` and `.user/` and the integration's
  `Plugins/FMOD/Cache/` are git-ignored.
- A feature module holds a sound as an `FMODUnity.EventReference` field (picked in the inspector) and references
  `FMODUnity` and `Features.AudioModule` in its asmdef.

- `SessionMusicModel`: whether the session's background music plays now (see AmbienceModule).

## Assembly
Tests: `Features.AudioModule.Editor.Tests`. `Features.AudioModule` (layer 2; references Zenject, FMODUnity, Features.SettingsModule.Data). Bindings: `AudioModuleInstaller`, called from
GameCore's `GlobalSceneInstaller`.

## Parts
- `IAudioService` / `FmodAudioService`: `PlayOneShot(sound, position, volume)` (3D, at a world point) and
  `PlayOneShot2D(sound, pitch)` (no position: the event should have no spatializer in FMOD Studio). An empty reference plays
  nothing.
- `SoundInstance` (`IAudioService.CreateInstance(sound)`): a long sound (music, ambience, loops) around one FMOD
  `EventInstance`: `Start`, `Stop(fadeOut)`, `IsPlaying`, `SetPosition` (a 3D event's source, before `Start` and as it moves), `SetVolume` (0 to 1), `SetPitch` (1 as made, 2 an octave higher), `SetIntensity` (the event's own FMOD parameter `Intensity`, 0 to 1; an event without it is reported once and plays on; a snapshot fades with it too, its volume does not change its strength). The music uses it (AmbienceModule). Its owner must `Dispose` it: that stops it with its fade and
  releases the instance. An empty reference gives an instance that does nothing.
- `PcmSoundInstance` (`IAudioService.CreatePcmInstance(sound, source)`, `Scripts/Streaming`): an event whose programmer
  instrument plays live mono samples from an `IPcmSource`, read on FMOD's threads: `SetPosition`, `Start`,
  `SetParameter`, `IsPlaying`, `SetVoicePitch` (`EventPitchShift`: an FMOD pitch shifter on the event, the speed stays,
  set every frame; the event's own pitch breaks a live source up). Its owner must `Dispose` it. VoiceModule uses it.
- `MixerPump` (`IAudioService.CreateMixerPump(onMix)`): calls back on FMOD's mixer thread for every mixed block, at
  `MixerSampleRate`; what it plays is silence. Its owner must `Dispose` it. VoiceModule writes the voices by it.
- `Mix/EffectsBusGuard` (since 2026-12-28, numbers in `AudioMixConfiguration_Default`): on the bus `bus:/All/Sfx`, before its fader, a
  limiter (`Ceiling` -6 dB, so there is room left for voices and music) and after it a gain that takes the effects 9 dB down while
  the bus `bus:/All/Voice` is heard (`VoiceDuck`: down in 0.08 s, back in 1 s). Made in code, not in the FMOD project: FMOD's own
  compressor with a sidechain from the voices' bus was tried and did not hear them. Measured in the lobby (effects slider at 100 %): 12
  explosions at once peaked at 6.8 (1 is the most there is), now 0.5, under a voice 0.18. Checked with a tone in place of a voice,
  not with two players. Tests: `VoiceDuckTests`.
- FMOD settings (`FMODStudioSettings`, the default platform): 128 real channels and 1024 virtual ones in a build; was FMOD's 32 and 128,
  too few for a dozen explosions of three sounds each, so sounds cut each other off (the editor always had 256).
- `SetBusVolume(busPath, volume)`: an FMOD Studio bus's volume (0–1); a bus the banks lack is warned about once.
- `Volume/AudioVolumeSettingsApplier` (bound in `AudioModuleInstaller`): the settings `audio.master_volume`,
  `audio.music_volume`, `audio.sfx_volume` (0–100 %) into the buses `bus:/All`, `bus:/All/Music`, `bus:/All/Sfx`; at
  startup and on every change. Ambiance has no slider of its own and follows All. Renaming a group in FMOD Studio
  means changing its path here.
