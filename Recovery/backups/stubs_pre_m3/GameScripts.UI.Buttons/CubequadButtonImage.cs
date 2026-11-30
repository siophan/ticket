using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Buttons
{
	public class CubequadButtonImage : BaseButton
	{
		[Header("Settings")]
		[SerializeField]
		protected RectTransform baseRect;

		[SerializeField]
		private Vector2 scale;

		[SerializeField]
		private Image baseImage;

		[SerializeField]
		private Sprite pressedImage;

		[SerializeField]
		private Sprite inactiveImage;

		[SerializeField]
		private bool animateTextColor;

		private Vector3 initialScale;

		private Sprite initialImage;

		[field: SerializeField]
		public TextMeshProUGUI Text { get; private set; }

		protected override void OnInitialize()
		{
		}

		protected override void OnDestroy()
		{
		}

		protected override void Down()
		{
		}

		protected override void Up()
		{
		}

		protected override void FailedUp()
		{
		}

		protected override void ToInteractive()
		{
		}

		protected override void ToNonInteractive()
		{
		}

		public void ScaleReset()
		{
		}

		[ContextMenu("Activate")]
		public virtual void Activate()
		{
		}

		[ContextMenu("Deactivate")]
		public virtual void Deactivate()
		{
		}
	}
}
