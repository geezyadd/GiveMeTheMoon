using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Features.MenuSkitModule {
    // Draws where a body crosses the television's glass (its slice by the glass) into a small picture on every frame: the
    // screen's shader glows around that shape, the body's shader glows at the same edge.
    public sealed class MenuSkitGlassContact : MonoBehaviour {
        private static readonly int ContactId = Shader.PropertyToID("_MenuSkitContact");
        private static readonly int ContactGlowId = Shader.PropertyToID("_MenuSkitContactGlow");
        private static readonly int PictureFromWorldId = Shader.PropertyToID("_MenuSkitPictureFromWorld");
        private static readonly int CrossingsId = Shader.PropertyToID("_MenuSkitCrossings");
        // As in the slice's shader.
        private const int MostCrossings = 8;
        // How far in front of the glass and behind it bodies are looked for.
        private const float InFront = 4f;
        private const float Behind = 4f;

        [Tooltip("The middle of the glass, z out of the screen.")]
        [SerializeField] private Transform _glass;
        [Tooltip("Half the glass's width and height, in the glass's own metres.")]
        [SerializeField] private Vector2 _halfSize = new Vector2(1f, 0.75f);
        [Tooltip("The parts of the body, without those that are open shells (the head, the cap).")]
        [SerializeField] private Renderer[] _parts = new Renderer[0];
        [Tooltip("The body's bones, parents and children in turn (upper arm, forearm, forearm, hand, ...): the slice is looked for "
            + "only where one of these crosses the glass.")]
        [SerializeField] private Transform[] _boneEnds = new Transform[0];
        [Tooltip("How thick the body is around a bone, in the glass's own metres.")]
        [SerializeField, Min(0.01f)] private float _thickness = 0.3f;
        [Tooltip("Menu Skits / Glass Slice.")]
        [SerializeField] private Material _slice;
        [SerializeField, Min(16)] private int _height = 192;
        [Tooltip("How bright the edge glows, keyed by the timeline.")]
        [SerializeField, Min(0f)] private float _glow = 1f;

        private readonly Vector4[] _crossings = new Vector4[MostCrossings];
        private RenderTexture _contact;
        private CommandBuffer _commands;

        private void OnEnable() {
            int width = Mathf.RoundToInt(_height * _halfSize.x / _halfSize.y);
            _contact = new RenderTexture(width, _height, 0, RenderTextureFormat.RGHalf) {
                name = "Menu skit glass contact", useMipMap = true, autoGenerateMips = true, filterMode = FilterMode.Trilinear
            };
            _commands = new CommandBuffer { name = "Menu skit glass contact" };
            RenderPipelineManager.beginContextRendering += Draw;
        }

        private void OnDisable() {
            RenderPipelineManager.beginContextRendering -= Draw;
            Shader.SetGlobalFloat(ContactGlowId, 0f);
            Shader.SetGlobalTexture(ContactId, Texture2D.blackTexture);
            _commands.Release();
            _contact.Release();
            Destroy(_contact);
        }

        // When the frame is drawn: the bodies' skins are in this frame's pose by then.
        private void Draw(ScriptableRenderContext context, List<Camera> cameras) {
            Shader.SetGlobalFloat(ContactGlowId, _glow);
            Shader.SetGlobalTexture(ContactId, _contact);

            Matrix4x4 viewer = Matrix4x4.TRS(new Vector3(0f, 0f, InFront), Quaternion.Euler(0f, 180f, 0f), new Vector3(1f, 1f, -1f));
            Matrix4x4 view = viewer.inverse * _glass.worldToLocalMatrix;
            Matrix4x4 projection = Matrix4x4.Ortho(-_halfSize.x, _halfSize.x, -_halfSize.y, _halfSize.y, 0f, InFront + Behind);

            // Places on the picture (0 to 1), as the screen's own: its x runs against the glass's.
            Shader.SetGlobalMatrix(PictureFromWorldId, Matrix4x4.TRS(new Vector3(0.5f, 0.5f, 0f), Quaternion.identity,
                new Vector3(-0.5f / _halfSize.x, 0.5f / _halfSize.y, 1f)) * _glass.worldToLocalMatrix);

            FindCrossings();
            Shader.SetGlobalVectorArray(CrossingsId, _crossings);

            _commands.Clear();
            _commands.SetRenderTarget(_contact);
            _commands.ClearRenderTarget(false, true, Color.clear);
            _commands.SetViewProjectionMatrices(view, projection);
            foreach (Renderer part in _parts)
                for (int i = 0; i < part.sharedMaterials.Length; i++)
                    _commands.DrawRenderer(part, _slice, i, 0);
            context.ExecuteCommandBuffer(_commands);
        }

        private void FindCrossings() {
            float thickness = _thickness * _glass.lossyScale.x;
            int count = 0;
            for (int i = 0; i + 1 < _boneEnds.Length && count < MostCrossings; i += 2) {
                Vector3 start = _boneEnds[i].position;
                Vector3 end = _boneEnds[i + 1].position;
                float startInFront = _glass.InverseTransformPoint(start).z;
                float endInFront = _glass.InverseTransformPoint(end).z;
                if (startInFront > 0f == endInFront > 0f)
                    continue;

                Vector3 crossing = Vector3.Lerp(start, end, startInFront / (startInFront - endInFront));
                _crossings[count++] = new Vector4(crossing.x, crossing.y, crossing.z, thickness);
            }

            for (; count < MostCrossings; count++)
                _crossings[count] = Vector4.zero;
        }
    }
}
