# AmbienceModule — the session's music

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

## How it works
- `AmbienceSystem` (local on each peer): the idle and the tension music start together, both silent, when
  `SessionMusicModel` (AudioModule) goes on, and stop when it goes off. Since 2026-12-20 it is off in the lobby and on in
  the dive once its opening is over (`DiveOpeningMusic` in DiveModule); before, the music played from the lobby on. A
  new run scene must turn it on itself (the old `GameScene` does not). Their targets are
  idle = 1 - danger and tension = danger (`DangerModel`, DangerModule), also during a search. `IntensityTrack` moves an
  intensity toward its target at a constant rate (0 to 1 in `IntensityFadeSeconds`) and sets it with
  `SoundInstance.SetIntensity` (AudioModule).
- **Background ambience** (2026-12-19): `Ambience` of the configuration (`event:/Ambiance/simple_ambiance`, 2D, about 10
  minutes, no loop region) plays all the session, the lobby too, under the music, never muted by a search; the system starts it over
  when it ends.
- **Constellation search** (ConstellationSearchModule's synced model, `Phase` other than `None`: the lobby's whole
  training course, the time a found constellation is lit included): `StarFindingMusic` cross-fades in
  `SearchFadeSeconds`: the snapshot `SearchMuteSnapshot` goes from intensity 0 to 1, and the other music with it into
  silence, while the star finding music starts from its beginning and goes from 0 to 1. After the search both go back
  together, slower (`SearchEndFadeSeconds` 8), and stop at 0. A search that begins or ends on the way goes on from where the intensities are. Leaving the session during a search cuts the muted music at
  once, so its fade-out is not heard. New music that a search must mute only needs the muted group in FMOD, no code.
  When the contract's hints start searches, decide whether the flight after a find still counts
  (`AmbienceSystem.IsSearchOn`).

- **Quiet** (2026-12-20): while `MusicMuteModel.IsQuiet` (every cutscene, through CutsceneModule's stage) the same snapshot
  goes only to `QuietIntensity` 0.4 (about -17 dB) instead of 1, at the search's fade speeds: about 0.8 s down, 3 s back.

## FMOD
- Events `event:/Music/idle_music`, `tension_music`, `star_finding_music`: all use the parameter preset `Intensity`
  (0 to 1, starts at 0, **not global**: each instance gets its own value) on the event's master volume: 0 = -80 dB,
  1 = 0 dB. An event whose intensity the code does not set stays silent. With a straight line in dB a music is very
  quiet halfway (-40 dB at 0.5), so a cross-fade dips in the middle; a point at 0.5 = -6 dB makes it even. The same
  goes for the snapshot's curve. The star finding event's own fade-in (4.5 s on 2026-11-30) adds to the cross-fade.
- Routing: idle and tension go to the group `bus:/All/Music/IdleMusic`, star finding straight to `bus:/All/Music` (the
  settings' music volume, so do not rename or move it).
- `snapshot:/IdleMusicMute` (overriding) lowers the volume of `IdleMusic`, automated by the same preset `Intensity`
  (0 = 0 dB, about 1 = -80 dB). Measured in the editor's FMOD system on 2026-11-30, `IdleMusic`'s final volume:
  0 -> 0 dB, 0.25 -> -10.5, 0.5 -> -21.6, 0.75 -> -39, 1 -> silent, and the same on the way back; `Music` and the
  settings' slider are not changed. Its fade is the code's: a snapshot without the parameter or an AHDSR switches at
  once, and the instance's volume does not change its strength. Overriding or blending makes no difference to that:
  overriding replaces the group's volume, blending adds its dB to it.

## Assembly
`Features.AmbienceModule` (layer 3; references: AudioModule, FMODUnity, DangerModule.Data,
ConstellationSearchModule.Data, GameFlowStateMachineModule, Zenject); `AmbienceModuleInstaller` is called from
`GlobalSceneInstaller`. `AmbienceConfiguration_Default` (`GameResources/Configurations`, Addressables `Configurations`,
bound in `ConfigurationInstaller`): the three events, the snapshot, `IntensityFadeSeconds` 3 and `SearchFadeSeconds` 2 / `SearchEndFadeSeconds` 8. Until 2026-11-30 the system was in
GameCore, the configuration in AudioModule, and only `tension_music` played.

## Tests
- `Features.AmbienceModule.Editor.Tests` (`IntensityTrackTests`: starts at 0, steps, stop and start again;
  `StarFindingMusicTests`: the cross-fade both ways, a change on the way, the end).
