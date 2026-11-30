using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.Tickets
{
	public class TicketTierLettering : MonoBehaviour
	{
		[SerializeField]
		private TMP_Text label;

		[SerializeField]
		private SpriteRenderer ornament;

		[SerializeField]
		private bool uppercase = true;

		[SerializeField]
		private float archHeight;

		// [recovered]
		private void OnEnable()
		{
			ConnectTextRendering();
		}

		// [recovered]
		private void OnDisable()
		{
			label.OnPreRenderText -= CurveLettering;
		}

		// [recovered]
		private void OnDestroy()
		{
			label.OnPreRenderText -= CurveLettering;
		}

		// [recovered]
		public void Fill(string text, Locale language)
		{
			ConnectTextRendering();
			CultureInfo cultureInfo = null;
			if (language != null)
			{
				cultureInfo = language.Identifier.CultureInfo;
			}
			if (cultureInfo == null)
			{
				cultureInfo = CultureInfo.InvariantCulture;
			}
			label.text = uppercase ? text.ToUpper(cultureInfo) : text;
			label.ForceMeshUpdate();
		}

		// [recovered]
		public void SetOpacity(float opacity)
		{
			label.alpha = opacity;
			Color color = ornament.color;
			color.a = opacity;
			ornament.color = color;
		}

		// [recovered]
		private void ConnectTextRendering()
		{
			label.OnPreRenderText -= CurveLettering;
			label.OnPreRenderText += CurveLettering;
		}

		// [recovered:inferred] vertex loop garbled: bends each glyph onto a parabola y = archHeight * (1 - t^2), t = x / halfWidth, rotated to the tangent
		private void CurveLettering(TMP_TextInfo textInfo)
		{
			if (archHeight == 0f || textInfo.characterCount == 0)
			{
				return;
			}
			float halfWidth = label.rectTransform.rect.width * 0.5f;
			for (int i = 0; i < textInfo.characterCount; i++)
			{
				TMP_CharacterInfo characterInfo = textInfo.characterInfo[i];
				if (!characterInfo.isVisible)
				{
					continue;
				}
				int materialReferenceIndex = characterInfo.materialReferenceIndex;
				int vertexIndex = characterInfo.vertexIndex;
				Vector3[] vertices = textInfo.meshInfo[materialReferenceIndex].vertices;
				float centerX = (vertices[vertexIndex].x + vertices[vertexIndex + 2].x) * 0.5f;
				float t = centerX / halfWidth;
				float lift = (1f - t * t) * archHeight;
				float slope = archHeight * -2f * t / halfWidth;
				Quaternion rotation = Quaternion.Euler(0f, 0f, Mathf.Atan(slope) * Mathf.Rad2Deg);
				Vector3 pivot = new Vector3(centerX, 0f, 0f);
				for (int j = 0; j < 4; j++)
				{
					Vector3 offset = vertices[vertexIndex + j] - pivot;
					vertices[vertexIndex + j] = pivot + rotation * offset + new Vector3(0f, lift, 0f);
				}
			}
		}
	}
}
