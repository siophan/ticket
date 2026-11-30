// [recovered] Coffee.UIEffect v3.0 (MIT, mob-sakai) - from the original ISIL (UIEffectBase.txt)
using UnityEngine;
using UnityEngine.UI;

namespace Coffee.UIExtensions
{
    [RequireComponent(typeof(Graphic))]
    [DisallowMultipleComponent]
    public abstract class UIEffectBase : BaseMeshEffect, IParameterTexture
    {
        protected static readonly Vector2[] splitedCharacterPosition = { Vector2.up, Vector2.one, Vector2.right, Vector2.zero };

        [SerializeField] protected int m_Version;
        [SerializeField] protected Material m_EffectMaterial;

        public int parameterIndex { get; set; }

        public virtual ParameterTexture ptex => null;

        public Graphic targetGraphic => graphic;

        public Material effectMaterial => m_EffectMaterial;

        /// The graphic draws with the effect material while the effect is enabled.
        protected virtual void ModifyMaterial()
        {
            targetGraphic.material = isActiveAndEnabled ? m_EffectMaterial : null;
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            if (ptex != null)
            {
                ptex.Register(this);
            }
            ModifyMaterial();
            SetVerticesDirty();
            SetDirty();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            ModifyMaterial();
            SetVerticesDirty();
            if (ptex != null)
            {
                ptex.Unregister(this);
            }
        }

        protected virtual void SetDirty()
        {
            SetVerticesDirty();
        }

        protected override void OnDidApplyAnimationProperties()
        {
            SetDirty();
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            if (!isActiveAndEnabled) return;
            ModifyMaterial();
            SetVerticesDirty();
            SetDirty();
        }
#endif
    }
}
