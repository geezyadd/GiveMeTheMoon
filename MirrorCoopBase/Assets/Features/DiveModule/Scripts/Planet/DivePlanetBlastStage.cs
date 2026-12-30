using System;
using System.Collections;
using Features.ExplosionModule;
using Features.ExplosionModule.Stage;
using Features.VfxModule;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.Planet {
    // The dive scene's stage for a huge explosion: blasts go off at random over the planet's seen side, then the
    // whole planet blows up and is gone, and the huge rocks left of it fly apart. A look only, played
    // on every peer by itself, the same from the same seed; the path's rocks are thrown by the server. DiveOpening plays
    // it at the start of a run; the debug window's huge explosion brings the planet back and blows it up again.
    public sealed class DivePlanetBlastStage : MonoBehaviour, IExplosionStage {
        [SerializeField] private DivePlanetView _planet;
        [SerializeField] private DivePlanetRemains _remains;
        [SerializeField] private DiveRockPath _path;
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

        public bool IsPlanetGone => _planet.IsShown == false;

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

            if (_planet.IsShown) {
                BlowUp(Environment.TickCount);
                return;
            }

            _remains.Hide();
            _path.Remove();
            _planet.IsShown = true;
        }

        // The same seed blows it up the same way on every peer. Nothing while it goes on or with the planet gone.
        public void BlowUp(int seed) {
            if (_isPlaying == false && _planet.IsShown)
                StartCoroutine(BlowUp(new System.Random(seed)));
        }

        // As it is after the blast, with no blast: for a player who comes later or a run that starts at the shop. The
        // path's rocks come from the server.
        public void ShowBlownUp() {
            _planet.IsShown = false;
            _remains.ShowAtRest();
            _path.FlyIn();
        }

        // Their pools fill up now: a dozen of them made on the frame of the blast would stop it for a moment.
        private void PrepareEffects() {
            _vfxPools.Get(_sequence.SurfaceBlast.Effect);
            foreach (DivePlanetBurst burst in _sequence.Bursts)
                _vfxPools.Get(burst.Effect);
        }

        private IEnumerator BlowUp(System.Random random) {
            _isPlaying = true;
            Vector3[] directions = DivePlanetBlastLayout.Directions(_sequence.SurfaceBlastCount,
                _sequence.ViewedFrom - _planet.Center, _sequence.MaxDegrees, _sequence.GapDegrees, random);
            for (int i = 0; i < directions.Length; i++) {
                if (i > 0)
                    yield return new WaitForSeconds(Mathf.Lerp(_sequence.MinInterval, _sequence.MaxInterval,
                        (float)random.NextDouble()));

                BlowOnSurface(directions[i]);
            }

            yield return new WaitForSeconds(_sequence.PauseSeconds);
            _effects.Play(_planet.Center, _sequence.PlanetBlast);
            StartCoroutine(PlayBursts(random));
            yield return new WaitForSeconds(_sequence.VanishSeconds);
            _planet.IsShown = false;
            _remains.FlyApart();
            _path.FlyIn();
            // Their cracks and scorch marks lie on its surface.
            _vfxService.StopAll(_sequence.SurfaceBlast.Effect);
            _isPlaying = false;
        }

        // Goes on after the planet is gone.
        private IEnumerator PlayBursts(System.Random random) {
            float seconds = 0f;
            foreach (DivePlanetShot shot in DivePlanetShotRoll.Roll(_sequence.Bursts, _sequence.ViewedFrom - _planet.Center,
                         _sequence.GapDegrees, random)) {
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
