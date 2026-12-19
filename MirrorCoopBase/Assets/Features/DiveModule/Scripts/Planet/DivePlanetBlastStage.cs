using System.Collections;
using Features.ExplosionModule;
using Features.ExplosionModule.Stage;
using Features.VfxModule;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.Planet {
    // The dive scene's stage for a huge explosion: blasts go off at random over the planet's seen side, then the
    // whole planet blows up and is gone. A look only, played on every peer by itself: the places differ between peers. Called
    // again, it brings the planet back to be blown up once more: a test stand for the opening scene.
    public sealed class DivePlanetBlastStage : MonoBehaviour, IExplosionStage {
        [SerializeField] private DivePlanetView _planet;
        [SerializeField] private DivePlanetBlastSequence _sequence;

        private IExplosionEffects _effects;
        private IVfxService _vfxService;
        private IVfxPoolRegistry _vfxPools;
        private ExplosionStageModel _stageModel;
        private bool _isPlaying;

        [Inject]
        private void InjectDependencies(IExplosionEffects effects, IVfxService vfxService, IVfxPoolRegistry vfxPools,
                                        ExplosionStageModel stageModel) {
            _vfxPools = vfxPools;
            _vfxService = vfxService;
            _effects = effects;
            _stageModel = stageModel;
        }

        private void Start() {
            _stageModel.Set(this);
            PrepareEffects();
        }

        private void OnDestroy() =>
            _stageModel?.Clear(this);

        // While the blasts go on: nothing.
        public void Play() {
            if (_isPlaying)
                return;

            if (_planet.IsShown)
                StartCoroutine(BlowUp());
            else
                _planet.IsShown = true;
        }

        // Their pools fill up now: a dozen of them made on the frame of the blast would stop it for a moment.
        private void PrepareEffects() {
            _vfxPools.Get(_sequence.SurfaceBlast.Effect);
            foreach (DivePlanetBurst burst in _sequence.Bursts)
                _vfxPools.Get(burst.Effect);
        }

        private IEnumerator BlowUp() {
            _isPlaying = true;
            Vector3[] directions = DivePlanetBlastLayout.Directions(_sequence.SurfaceBlastCount,
                _sequence.ViewedFrom - _planet.Center, _sequence.MaxDegrees, _sequence.GapDegrees, new System.Random());
            for (int i = 0; i < directions.Length; i++) {
                if (i > 0)
                    yield return new WaitForSeconds(Random.Range(_sequence.MinInterval, _sequence.MaxInterval));

                BlowOnSurface(directions[i]);
            }

            yield return new WaitForSeconds(_sequence.PauseSeconds);
            _effects.Play(_planet.Center, _sequence.PlanetBlast);
            StartCoroutine(PlayBursts());
            yield return new WaitForSeconds(_sequence.VanishSeconds);
            _planet.IsShown = false;
            // Their cracks and scorch marks lie on its surface.
            _vfxService.StopAll(_sequence.SurfaceBlast.Effect);
            _isPlaying = false;
        }

        // Goes on after the planet is gone.
        private IEnumerator PlayBursts() {
            float seconds = 0f;
            foreach (DivePlanetShot shot in DivePlanetShotRoll.Roll(_sequence.Bursts, _sequence.ViewedFrom - _planet.Center,
                         _sequence.GapDegrees, new System.Random())) {
                while (seconds < shot.Delay) {
                    yield return null;
                    seconds += Time.deltaTime;
                }

                _vfxService.Play(shot.Effect, _planet.Center + shot.Offset * _planet.Radius,
                    Quaternion.FromToRotation(Vector3.up, shot.Up), shot.Scale);
            }
        }

        private void BlowOnSurface(Vector3 up) =>
            _effects.PlayOnSurface(_planet.Center + up * _planet.Radius, up, _sequence.SurfaceBlast);
    }
}
