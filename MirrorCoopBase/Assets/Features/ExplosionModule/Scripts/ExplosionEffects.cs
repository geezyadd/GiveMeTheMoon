using Features.AudioModule;
using Features.CameraModule.Scripts.Services;
using Features.ExplosionModule.Configuration;
using Features.ExplosionModule.Darkness;
using Features.ExplosionModule.Stage;
using Features.ScreenShakeModule;
using Features.VfxModule;
using UnityEngine;

namespace Features.ExplosionModule {
    // Plays the preset's effect and sound at the centre and shakes this peer's camera, fully at the centre and less with the
    // camera's distance, to nothing at the preset's shake distance. An explosion that went off on wide flat ground
    // (ExplosionGroundProbe) plays one of the preset's ground effects, at random, on the surface instead of the air one.
    // A huge one flashes an impact frame over the view and darkens the sky and the view too (the preset's darkness);
    // in a scene with a stage for it the stage plays instead (ExplosionStageModel).
    public sealed class ExplosionEffects : IExplosionEffects {
        private readonly IVfxService _vfxService;
        private readonly IScreenShakeService _screenShakeService;
        private readonly IGameCameraService _gameCameraService;
        private readonly IAudioService _audioService;
        private readonly ExplosionConfiguration _configuration;
        private readonly ExplosionDarknessPlayer _darknessPlayer;
        private readonly ExplosionStageModel _stageModel;
        private readonly ExplosionCrowd _crowd;
        private readonly ExplosionGroundProbe _groundProbe = new();

        public ExplosionEffects(IVfxService vfxService, IScreenShakeService screenShakeService, IGameCameraService gameCameraService,
                                IAudioService audioService, ExplosionConfiguration configuration,
                                ExplosionDarknessPlayer darknessPlayer, ExplosionStageModel stageModel) {
            _stageModel = stageModel;
            _darknessPlayer = darknessPlayer;
            _vfxService = vfxService;
            _screenShakeService = screenShakeService;
            _gameCameraService = gameCameraService;
            _audioService = audioService;
            _configuration = configuration;
            _crowd = new ExplosionCrowd(configuration.Crowd);
        }

        public void Play(Vector3 center, ExplosionPreset preset) {
            if (preset.UsesStage && _stageModel.TryPlay())
                return;

            VfxDefinition groundEffect = preset.PickGroundEffect();
            if (groundEffect != null
                && _groundProbe.TryFindGround(center, preset.GroundFlatRadius, _configuration.Ground, out Vector3 groundPoint))
                _vfxService.Play(groundEffect, groundPoint, Quaternion.identity, preset.GroundEffectScale);
            else if (preset.Effect != null)
                _vfxService.Play(preset.Effect, center, Quaternion.identity, preset.EffectScale);

            PlayOnPlayer(center, Vector3.up, preset);
        }

        public void PlayOnSurface(Vector3 center, Vector3 up, ExplosionPreset preset) {
            if (preset.Effect != null)
                _vfxService.Play(preset.Effect, center, Quaternion.FromToRotation(Vector3.up, up), preset.EffectScale);

            PlayOnPlayer(center, up, preset);
        }

        // What reaches the player whatever the effect looks like: the sound, the impact frame, the dark and the shakes.
        private void PlayOnPlayer(Vector3 center, Vector3 up, ExplosionPreset preset) {
            PlaySound(center, preset);

            if (preset.ImpactFrame != null && TryGetCameraDistance(center, out float frameDistance))
                _vfxService.Play(preset.ImpactFrame, center, Quaternion.identity, frameDistance * preset.ImpactFrameScalePerMeter);

            if (preset.Darkness != null)
                _darknessPlayer.Play(preset.Darkness, center + up * preset.LightHeight, preset.LightShare);

            if (preset.Shake != null)
                _screenShakeService.Shake(preset.Shake, ShakeStrength(center, preset));
            if (preset.Rumble != null)
                _screenShakeService.Shake(preset.Rumble, ShakeStrength(center, preset));
        }

        private void PlaySound(Vector3 center, ExplosionPreset preset) {
            if (preset.Sound.IsNull)
                return;

            Vector3 point = SoundPoint(center, preset);
            TryGetCameraDistance(point, out float distance);
            if (_crowd.TryJoin(Time.time, distance, out float volume))
                _audioService.PlayOneShot(preset.Sound, point, volume);
        }

        private Vector3 SoundPoint(Vector3 center, ExplosionPreset preset) {
            Camera camera = _gameCameraService.OutputCamera;
            if (camera == null || preset.MaxSoundDistance <= 0f)
                return center;

            Vector3 ear = camera.transform.position;
            return ear + Vector3.ClampMagnitude(center - ear, preset.MaxSoundDistance);
        }

        private float ShakeStrength(Vector3 center, ExplosionPreset preset) =>
            TryGetCameraDistance(center, out float distance) ? Mathf.Clamp01(1f - distance / preset.ShakeDistance) : 0f;

        private bool TryGetCameraDistance(Vector3 center, out float distance) {
            Camera camera = _gameCameraService.OutputCamera;
            distance = camera != null ? Vector3.Distance(camera.transform.position, center) : 0f;
            return camera != null;
        }
    }
}
