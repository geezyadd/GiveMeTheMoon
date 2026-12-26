using Features.DioramaModule.Level;
using Mirror;
using UnityEngine;

namespace Features.DioramaModule.Cube {
    // The cube with a maze on every face and the raft that takes the runner from one face to the next. The watching
    // player picks a side: the raft goes there, only empty, or the runner would be driven past the maze; the side it
    // already stands at rolls the cube, and the raft carries whoever is on it over to the face that comes up. Who falls
    // begins again where the last roll put them down. The server decides, every peer plays the move in its physics steps, before
    // the riders (execution order).
    [DefaultExecutionOrder(-200)]
    public sealed class DioramaCube : DioramaLevelPiece {
        private const float FACE_UP = 0.9f;
        private const float FALLEN_BELOW_RAFT = 1f;

        [SerializeField] private Rigidbody _cube;
        [SerializeField] private DioramaPlatform _raft;
        [SerializeField] private DioramaWater _level;
        [Tooltip("The walls' colliders of every face, each object's up is its face's. Only the upper face's are on.")]
        [SerializeField] private GameObject[] _faceWalls;
        [SerializeField] private DioramaCubeSide _homeSide = DioramaCubeSide.West;
        [SerializeField] private DioramaCubePath _path = new();

        [SyncVar(hook = nameof(OnStateSynced))] private DioramaCubeState _state;
        // Nobody would be left on the rolling cube.
        [SyncVar] private bool _isCubeEmpty;
        [SyncVar] private bool _isRaftEmpty;

        private DioramaCubeState _from;
        private DioramaCubeState _to;
        private float _share = 1f;

        public DioramaCubeSide RaftSide => _to.Side;
        public bool IsMoving => _share < 1f;
        public bool CanRoll => _isCubeEmpty && IsMoving == false;
        public bool CanCall => _isRaftEmpty && IsMoving == false;

        private DioramaCubeState Home => new() { Turn = Quaternion.identity, Side = _homeSide, LandingSide = _homeSide };

        private void Awake() =>
            Place(Home);

        public override void OnStartServer() =>
            _state = Home;

        // Who joins sees it where it lies.
        public override void OnStartClient() =>
            Place(_state);

        private void Update() {
            if (isServer)
                ServerLookAtRunners();
        }

        private void FixedUpdate() {
            if (IsMoving) {
                _share = Mathf.Min(1f, _share + Time.fixedDeltaTime / _path.GetSeconds(_from, _to));
                if (IsMoving == false)
                    ShowFaceWalls();
            }

            _cube.MoveRotation(transform.rotation * _path.GetTurn(_from, _to, _share));
            _raft.Move(transform.TransformPoint(_path.GetRaft(_from, _to, _share)), transform.rotation);
        }

        public Vector3 GetSpot(DioramaCubeSide side) =>
            transform.TransformPoint(_path.GetSpot(side));

        // On the peer whose mouse it is.
        public void Choose(DioramaCubeSide side) =>
            CmdChoose(side);

        [Server]
        public override void ServerReturnHome() =>
            _state = Home;

        [Command(requiresAuthority = false)]
        private void CmdChoose(DioramaCubeSide side) {
            if (IsMoving || (int)side >= DioramaCubeSides.COUNT)
                return;

            ServerLookAtRunners();
            if (side != _state.Side && _isRaftEmpty)
                _state = _state.Moved(side);
            else if (side == _state.Side && _isCubeEmpty)
                _state = _state.Rolled();
        }

        private void ServerLookAtRunners() {
            bool isCubeEmpty = true;
            bool isRaftEmpty = true;
            bool hasFallen = false;
            foreach (NetworkConnectionToClient connection in NetworkServer.connections.Values) {
                NetworkIdentity player = connection.identity;
                if (player == null || _level.IsInLevel(player) == false)
                    continue;

                bool isOnRaft = _raft.Holds(player.transform.position);
                isRaftEmpty &= isOnRaft == false;
                isCubeEmpty &= isOnRaft;
                float height = transform.InverseTransformPoint(player.transform.position).y;
                hasFallen |= height < _path.GetSpot(_state.Side).y - FALLEN_BELOW_RAFT;
            }

            _isCubeEmpty = isCubeEmpty;
            _isRaftEmpty = isRaftEmpty;
            if (hasFallen && isRaftEmpty && IsMoving == false && _state.Side != _state.LandingSide)
                _state = _state.Moved(_state.LandingSide);
        }

        // Runs on the host too: its own state is set by the server half.
        private void OnStateSynced(DioramaCubeState previous, DioramaCubeState current) {
            if (isClient == false)
                return;

            // From where it is shown: the first state of who joins has no real one before it.
            DioramaCubeState shown = _to;
            bool isMove = shown.HasTurnOf(current) || shown.Rolled().HasTurnOf(current);
            if (isMove == false) {
                Place(current);
                return;
            }

            _from = shown;
            _to = current;
            _share = 0f;
            ShowFaceWalls();
        }

        private void Place(DioramaCubeState state) {
            _from = _to = state;
            _share = 1f;
            _cube.transform.localRotation = state.Turn;
            _cube.rotation = _cube.transform.rotation;
            _raft.Place(transform.TransformPoint(_path.GetRaft(state, state, 1f)), transform.rotation);
            ShowFaceWalls();
        }

        // None while it rolls: the walls would sweep through the raft's riders.
        private void ShowFaceWalls() {
            bool isRolling = IsMoving && _from.HasTurnOf(_to) == false;
            Quaternion turn = transform.rotation * _to.Turn;
            foreach (GameObject walls in _faceWalls) {
                Vector3 up = turn * (walls.transform.localRotation * Vector3.up);
                walls.SetActive(isRolling == false && Vector3.Dot(up, transform.up) > FACE_UP);
            }
        }
    }
}
