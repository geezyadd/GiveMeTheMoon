# VoiceModule — voice chat

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

## How it works
Dissonance records, encodes, sends and decodes the voices (over Mirror); FMOD plays them. Between the two each player
has a `VoiceStream`, a ring buffer anything can read:

    Dissonance -> RemoteVoicePlayback -> VoiceStream -+-> VoiceSpeaker: the 3D or the 2D FMOD event
    microphone -> LocalVoiceRecorder  -> VoiceStream  +-> a radio, a mimic, ...: a reader of its own

- **Streams** (`Scripts/Streams`). `VoiceRingBuffer`: one writer, any number of readers, no locks, the last
  `BufferSeconds`. `VoiceStreamReader` plays it a fixed delay behind the writer: silence when it runs out, until the
  delay has built up again; a skip ahead when it is too far behind. Readers do not affect each other.
  `VoiceStreamsModel` holds every stream by voice id, the local player's included.
- **Session** (`Scripts/Session`, the `VoiceChat` prefab in GlobalScene beside `DissonanceComms`).
  `RemoteVoicePlayback` is Dissonance's playback prefab: it plays nothing itself, AudioModule's `MixerPump` makes it
  write the decoded voice (or silence) into the stream for every block FMOD mixes, so the writing and the events share
  one clock. `LocalVoiceRecorder` writes the player's own voice, only while it is being sent (silence when muted or
  when voice activation is off). `VoiceRooms` sets the Dissonance rooms. `VoiceSession` sets the peer's voice id.
- **Who hears whom** (`VoiceLifeRule`). Everyone hears the living, in 3D. Only the dead hear the dead, in 2D. It holds
  twice: the rooms (the living speak and listen in `Living`; the dead speak in `Dead` and listen in both, so their
  voice is not sent to the living) and the speakers.
- **Speakers** (`Scripts/Speakers`). `VoiceSpeakerSystem` gives each other player the speaker they need now, at
  `PlayerVoice`'s mouth (the player prefab's `SlapHeadCenter`, on the head), and replaces it when a life state or the
  stream changes. `VoiceSpeakersModel` is where the playing events are registered, by player.
- **Effects** (`Scripts/Effects`). `IVoiceEffectService.SetEffect / ClearEffect / ClearEffects(player)`: a
  `VoiceEffect` asset is the name of an FMOD parameter and its neutral value. `VoiceEffectsModel` keeps what is on, so
  a new speaker (after a death or a revive) gets it before it starts; going to the menu clears all. Local to each
  peer: for everyone to hear an effect, each peer sets it from a synced cause.
- **Distance** (`Scripts/Distance`). `VoiceDistanceSystem` sets three parameters of each living player's 3D voice by
  the distance from the FMOD listener (`StudioListener` on `GameCameraRoot`, its attenuation object if it has one) to
  their mouth, every frame, smoothed; a new speaker gets them before its event starts (no loud first frame). The 2D
  voices of the dead are left alone. `VoiceDistanceSettings` (in `VoiceConfiguration` > Distance, pure, tested) holds the
  max distance (how far a player is heard: farther the volume is 0), a curve per parameter, 0..1 on both axes (X is
  the distance as a share of the max distance), and the smoothing time. See
  "Distance in FMOD Studio" below.
- **Near fade** (`VoiceNearFade`, `VoiceConfiguration` > Near Fade, since 2026-12-30): 0 dB up to 1 m, -3 dB at 5 m,
  -6 dB from 15 m on, the volume of the whole 3D event (`PcmSoundInstance.SetVolume`), so FMOD Studio needs nothing. It
  goes by the real distance, not the one the radio shortens: without it a voice was at full volume anywhere within the
  radio's reach and did not tell near from far. The distance is from the camera (the FMOD listener). Not listened to.
- **Passages** (`Scripts/Passages`, since 2026-12-30): a console game's level lies 1500 m from its television, so its
  watcher and runner did not hear each other (the watcher listens from the view, 50 to 90 m off the runner). `VoicePassage`
  on the level's root carries the voices while the level is on: who is inside, who looks in and who stands within
  `Entrance Reach` (8 m) of the glass hear each other with no fade by the way, only the near one. The runner hears the
  watcher from the view, those at the glass hear the runner from it. `VoiceSourceService` tells both systems where a voice
  comes from. A new far place needs only the component. Two players unchecked.
  Pitch (`VoicePassagePitch`, `VoiceConfiguration` > Passage Pitch): who looks into the level hears the one inside
  squeaky (`Small` 1.6), the one inside hears those outside low (`Big` 0.7); two inside, two who look in, who only stands
  at the glass and the dead hear voices unchanged (`VoicePassageRule.GetSize`). The runner's peer does not know who of
  those at the glass looks in, so all of them sound low. They also get the 3D event's own reverb (`Giant Reverb` 0.9 of
  `DistanceReverb`), like a voice from the sky. It is `PcmSoundInstance.SetVoicePitch`, nothing in FMOD Studio.
- **Volume per player** (`Scripts/Volume`). The pause menu (lobby and flight) shows a slider (0..1) per other player
  at its top right (`VoiceVolumesView` in `PauseMenuWindow`, rows from the `VoiceVolumeRow` prefab, names from the
  profile registry). `VoiceVolumesModel` keeps the values on this peer only, for the session (not saved);
  `VoiceVolumeSystem` sets them on the FMOD parameter `VoiceConfiguration` > Volume Parameter (`VoiceIntensity`, local,
  0..1, wired in FMOD to the voice's volume and gain), default `DefaultVolume` 0.7, on a new speaker before it starts.
  The parameter should be in both voice events (an event without it reports once per speaker).
- **Whose voice it is**: `PlayerVoice` (the bridge of the per-player model `PlayerVoice`, on the player prefab) syncs
  each player's voice id, a new one each time the game starts. `IVoiceStreamService.TryGetStream(player, ...)` finds
  the stream by player. A player who joins or rejoins gets everyone's id with the model.

## Microphone choice (`Scripts/Microphone`)
The settings window's Audio tab has a "Microphone" row (`audio.microphone`, applies instantly, saved with the other
settings). `MicrophoneSettingDefinition` (a `ChoiceSettingDefinitionBase` of this module; the asset
`Setting_Microphone` is in SettingsModule's `Definitions/` and catalog) lists "System default" (the empty id) and the
connected recording devices from `FMODMicrophoneInput.GetDevices`, the same FMOD record drivers the capture opens
(not `UnityEngine.Microphone`: Unity's audio is off). The value is the device name. `MicrophoneSettingApplier` (on
`VoiceChat` beside `DissonanceComms`) sets `DissonanceComms.MicrophoneName` on enable and on every change; Dissonance
restarts the capture on that device. `MicrophoneDeviceChoice.Resolve` (pure, tested): empty, or a device that is not
connected now, is null = the system default; the saved name stays, so the device is used again after a restart once
it is back. The list is read when the settings window opens; a device plugged in while the game runs is applied on
the next change of the setting or the next start.

## When the microphone is sent (`Scripts/Microphone`, since 2026-12-30)
The sound goes through Dissonance's own suppression (`Assets/Plugins/Dissonance/Resources/VoiceSettings.asset`:
RNNoise 0.61, WebRTC Very High). That removes noise, not breath or chewing, so the channel opens only when both agree:
- Dissonance's speech detector, `VadSensitivity` Low (was Medium);
- the loudness: `MicrophoneThresholdGate` measures the suppressed sound (`MicrophoneLevel`, decibels) and holds it
  against the player's setting `audio.microphone_threshold` (-70 to -20 dB, default -45, applies instantly).
  `VoiceThreshold` keeps it open for `VoiceConfiguration` > Threshold Hold Seconds (0.35) after the last loud piece.

`ThresholdVoiceBroadcastTrigger` (in place of Dissonance's `VoiceBroadcastTrigger` on `VoiceChat`) asks both. The
setting's row draws the microphone's level along the slider (`MicrophoneLevelBar` from `MicrophoneLevelModel`): bright
while it is over the handle. Dissonance records only in a session, so in the main menu the bar stays empty. The
default is not tuned by ear yet.

## Using a voice elsewhere (a radio, a mimic)
`IVoiceStreamService.TryGetStream(player, out stream)`, `stream.CreateReader(delaySeconds)` (up to half of
`BufferSeconds` late), then `IAudioService.CreatePcmInstance(event, reader)`: its `SetPosition`, `Start`, `Dispose`.
Each consumer takes its own reader. The local player's stream is there too, so a mimic can repeat them. Something that
records a phrase and plays it later copies it out of a reader into a buffer of its own. Nothing uses this yet.

## FMOD
- `VoiceConfiguration_Default` (`GameResources/Configurations`, Addressables `Configurations`, bound in
  `ConfigurationInstaller`): `SpatialVoice` = `event:/Voice/player_voice3d` (with the spatializer) and `FlatVoice` =
  `event:/Voice/player_voice2d` (without), both in the bank `Voice`, routed to the group `bus:/All/Voice`. An empty
  reference: those voices are not heard.
- Each event has one programmer instrument; `PcmSoundInstance` (AudioModule) feeds it. On a timeline it must be
  **Async**, with Cut off: a synchronous one ends with its region. An action sheet's instruments are always
  asynchronous.
- Change the pitch only with the **Pitch Shifter** effect (0.5 to 2; FMOD Studio adds it at 0.5, the neutral value is
  1). The pitch of the event or the instrument, and doppler, change how fast the live voice is read: it runs out or
  falls behind, and breaks up.
- `VoiceEffect_Pitch`: parameter `Pitch`, neutral 1. A parameter must not be global (each player's event has its own
  value) and must be in both events. A new effect: a parameter in both events and a `VoiceEffect` asset, no code.

## The radio tower (since 2026-12-20; the crew's tower since 2026-12-22)
The upgrade `radio` ([UpgradeModule](../UpgradeModule/AGENTS.md), `VoiceConfiguration` `Radio Upgrade`): 12 m with nothing
bought, then 60 / 120 / 300. It is the crew's (crew-wide): bought once, every player has it. `RadioTower` (a prefab of
primitives, PLACEHOLDER art, `Tower/CrewRadioTower`) stands on the shop platform of `DiveScene` behind the van: one lamp
lights for each level bought, the top one blinks once any is. `VoiceDistanceSystem` takes the better radio of the two players off the distance
(`VoiceRadioRule`), so within its reach a voice is as loud and clear as next to the ear, and past it fades by the same
curves. The voice still comes from the friend's side. No radio hiss yet: it needs an effect in the FMOD project. Not
listened to.

## Distance in FMOD Studio
The whole falloff by distance is ours: `VoiceConfiguration_Default` > Distance holds the max distance (40 m: how far
a player is heard) and the curves, each 0..1 by the share of the max distance; the sound of each parameter is drawn in
FMOD Studio. Three parameters, each **local** (not global), 0 to 1, must be in
`event:/Voice/player_voice3d` (not in the 2D event):

| Parameter | Default curve (at 40 m max) | Wire it to |
| --- | --- | --- |
| `DistanceAttenuation` | 1 up to 0.075 (3 m), 0.3 at 0.5 (20 m), 0 at 1 (40 m); 0 farther | the voice's volume (1 full, 0 silence) |
| `DistanceReverb` | 0 up to 0.075 (3 m), rising to 1 at 1 (40 m) | a reverb send (or the wet of a reverb) |
| `DistanceDelay` | 0 up to 0.125 (5 m), rising to 0.5 at 1 (40 m) | a delay effect (its wet or its mix) |

In FMOD Studio, on `player_voice3d`:
1. The spatializer on the master track: turn its distance attenuation off (Distance Attenuation: Off / the "no
   attenuation" curve), keep the panning (3D position). Otherwise the volume falls twice.
2. Add the three parameters (Parameters > New: continuous, local, range 0 to 1; the initial value does not matter, it
   is set before the event starts).
3. Attenuation: automate the master track's (or the instrument's) volume on `DistanceAttenuation`: about -80 dB at 0,
   0 dB at 1. Reverb: a send to a reverb return (or a reverb effect) with its level automated on `DistanceReverb`.
   Delay: a delay effect with its wet automated on `DistanceDelay`.
4. Build the banks.

A parameter missing from the event is reported once per speaker and changes nothing (the voice plays at full volume
until `DistanceAttenuation` exists). An empty parameter name in the configuration turns that parameter off.

## Limits
- Unity's audio is off in this project (Project Settings > Audio), so the microphone goes through `FMODMicrophoneInput`
  and Dissonance's echo cancellation cannot work (it needs Unity's mixer): players without headphones are echoed.
- Speaking is by voice activation (the `VoiceBroadcastTrigger` on `VoiceChat`). There is no push to talk, mute or voice
  volume setting yet.
- The speakers add to Dissonance's own delay: `SpeakerDelaySeconds` (0.06) and FMOD's stream buffer (1024 samples at a
  time, about 20 ms).
- Dissonance needs Run In Background (Project Settings > Player), on since this module.
- 2026-12-02 the user heard it work with the real events. Not checked yet: a build, Steam with two machines.
- The distance system (2026-12-03) is not compiled or checked in Unity yet; its tests have not run.
- The voice events have no effects yet (no `Pitch` parameter): `VoiceEffect_Pitch` reports once that the event
  lacks it and changes nothing.

## Assembly
`Features.VoiceModule` (layer 6; references: AudioModule, PlayerLifeModule, NetworkModelModule,
GameCoreModule.Contracts, SettingsModule.Data, DissonanceVoip, DissonanceFMOD_Recording, Mirror, FMODUnity, Zenject). `VoiceModuleInstaller` is called from
`GlobalSceneInstaller`; the models are bound in `DataInstaller`. Dissonance is in `Assets/Plugins/Dissonance` and
`Assets/Dissonance`, where it expects to be. Its Mirror integration has no asmdef, so the code does not reference it:
it is only a component on `VoiceChat`.

## Tests
- `Features.VoiceModule.Editor.Tests`: `MicrophoneDeviceChoiceTests` (default, connected device, case, a device that is
  gone), `VoiceStreamReaderTests` (the delay, order across the end of the buffer,
  independent readers, running out, skipping ahead), `VoiceThresholdTests` (the threshold, the hold, the level in
  decibels), `VoiceNearFadeTests` (the default points, never louder farther, the smoothing), `VoicePassageRuleTests` (who is carried and from where), `VoiceLifeRuleTests` (every pair of life states; the rooms and the
  speakers agree), `VoiceDistanceTests` (the default curves' points, direction and range, silence at and beyond the max distance, the share,
  the smoothing).
- 2026-12-01, a temporary Play mode test on a host (deleted): speech from a WAV file as the microphone opened the
  channel and reached the local stream; a 440 Hz tone sent as a bot's voice left the 3D and the 2D event at 439 Hz
  without gaps (an FMOD oscillator measured the same), at 879 Hz with `Pitch` 2, and at 439 Hz after clearing it; the
  speakers and the rooms followed the deaths and the revive; an event read 48 000 samples a second.
