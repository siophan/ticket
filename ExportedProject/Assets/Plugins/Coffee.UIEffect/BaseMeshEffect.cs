// [recovered] Coffee.UIEffect v3.0 (MIT, mob-sakai) - from the original ISIL (BaseMeshEffect.txt).
// The original build has no TextMeshPro support compiled in (isTMPro returns false).
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Coffee.UIExtensions
{
    [ExecuteInEditMode]
    public abstract class BaseMeshEffect : UIBehaviour, IMeshModifier
    {
        RectTransform _rectTransform;
        Graphic _graphic;
        CanvasRenderer _canvasRenderer;
        bool _initialized;
        static readonly Material[] s_EmptyMaterials = new Material[0];
        readonly Material[] _materials = new Material[1];

        public Graphic graphic { get { Initialize(); return _graphic; } }
        public CanvasRenderer canvasRenderer { get { Initialize(); return _canvasRenderer; } }
        protected RectTransform rectTransform { get { Initialize(); return _rectTransform; } }

        public virtual AdditionalCanvasShaderChannels requiredChannels => AdditionalCanvasShaderChannels.None;

        public bool isTMPro => false;

        public virtual Material material
        {
            get { return graphic ? graphic.material : null; }
            set { if (graphic) graphic.material = value; }
        }

        public virtual Material[] materials
        {
            get
            {
                if (graphic)
                {
                    _materials[0] = graphic.material;
                    return _materials;
                }
                return s_EmptyMaterials;
            }
        }

        public virtual void ModifyMesh(Mesh mesh)
        {
            using (var vh = new VertexHelper(mesh))
            {
                ModifyMesh(vh);
                vh.FillMesh(mesh);
            }
        }

        public virtual void ModifyMesh(VertexHelper vh)
        {
        }

        protected virtual void SetVerticesDirty()
        {
            if (graphic)
            {
                graphic.SetVerticesDirty();
            }
        }

        protected virtual bool isLegacyMeshModifier => false;

        protected virtual void Initialize()
        {
            if (_initialized) return;
            _initialized = true;
            _graphic = _graphic ? _graphic : GetComponent<Graphic>();
            _canvasRenderer = _canvasRenderer ? _canvasRenderer : GetComponent<CanvasRenderer>();
            _rectTransform = _rectTransform ? _rectTransform : GetComponent<RectTransform>();
        }

        protected override void OnEnable()
        {
            _initialized = false;
            SetVerticesDirty();

            if (graphic)
            {
                var channels = requiredChannels;
                var canvas = graphic.canvas;
                if (canvas && (canvas.additionalShaderChannels & channels) != channels)
                {
                    Debug.LogWarningFormat(this, "Enable {1} of Canvas.additionalShaderChannels to use {0}.", GetType().Name, channels);
                }
            }
        }

        protected override void OnDisable()
        {
            SetVerticesDirty();
        }

        protected override void OnDidApplyAnimationProperties()
        {
            SetVerticesDirty();
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            SetVerticesDirty();
        }
#endif
    }
}
