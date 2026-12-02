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
- **Whose voice it is**: `PlayerVoice` (the bridge of the per-player model `PlayerVoice`, on the player prefab) syncs
  each player's voice id, a new one each time the game starts. `IVoiceStreamService.TryGetStream(player, ...)` finds
  the stream by player. A player who joins or rejoins gets everyone's id with the model.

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

## Limits
- Unity's audio is off in this project (Project Settings > Audio), so the microphone goes through `FMODMicrophoneInput`
  and Dissonance's echo cancellation cannot work (it needs Unity's mixer): players without headphones are echoed.
- Speaking is by voice activation (the `VoiceBroadcastTrigger` on `VoiceChat`). There is no push to talk, microphone
  choice, mute or voice volume setting yet.
- The speakers add to Dissonance's own delay: `SpeakerDelaySeconds` (0.06) and FMOD's stream buffer (1024 samples at a
  time, about 20 ms).
- Dissonance needs Run In Background (Project Settings > Player), on since this module.
- 2026-12-02 the user heard it work with the real events. Not checked yet: a build, Steam with two machines.
- The voice events have no effects yet (no `Pitch` parameter): `VoiceEffect_Pitch` reports once that the event
  lacks it and changes nothing.

## Assembly
`Features.VoiceModule` (layer 6; references: AudioModule, PlayerLifeModule, NetworkModelModule,
GameCoreModule.Contracts, DissonanceVoip, Mirror, FMODUnity, Zenject). `VoiceModuleInstaller` is called from
`GlobalSceneInstaller`; the models are bound in `DataInstaller`. Dissonance is in `Assets/Plugins/Dissonance` and
`Assets/Dissonance`, where it expects to be. Its Mirror integration has no asmdef, so the code does not reference it:
it is only a component on `VoiceChat`.

## Tests
- `Features.VoiceModule.Editor.Tests`: `VoiceStreamReaderTests` (the delay, order across the end of the buffer,
  independent readers, running out, skipping ahead), `VoiceLifeRuleTests` (every pair of life states; the rooms and the
  speakers agree).
- 2026-12-01, a temporary Play mode test on a host (deleted): speech from a WAV file as the microphone opened the
  channel and reached the local stream; a 440 Hz tone sent as a bot's voice left the 3D and the 2D event at 439 Hz
  without gaps (an FMOD oscillator measured the same), at 879 Hz with `Pitch` 2, and at 439 Hz after clearing it; the
  speakers and the rooms followed the deaths and the revive; an event read 48 000 samples a second.
