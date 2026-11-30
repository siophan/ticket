using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Currency.Common
{
	public class CurrencyView : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CTextAnimation_003Ed__24 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public CurrencyView _003C_003E4__this;

			public float duration;

			public ulong value;

			public Action onComplete;

			private ulong _003CstartingValue_003E5__2;

			private float _003CcurrentTime_003E5__3;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CTextAnimation_003Ed__24(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[SerializeField]
		protected TextMeshProUGUI textField;

		[SerializeField]
		protected Image icon;

		[SerializeField]
		protected ParticleSystem effect;

		[SerializeField]
		private float iconCatchScale;

		[SerializeField]
		[Unit(Units.Second)]
		private float iconCatchDuration;

		private Coroutine textAnimation;

		private ulong currentAmount;

		private Tween popupAnimation;

		[field: SerializeField]
		public float AnimationTime { get; private set; }

		public Image Icon => null;

		public void SetIcon(Sprite icon)
		{
		}

		public void ShowIcon()
		{
		}

		public void HideIcon()
		{
		}

		public void SetText(string text)
		{
		}

		public void SetText(ulong amount)
		{
		}

		public void SetTextAnimated(ulong amount)
		{
		}

		public void SetText(ulong value, float duration, Action onComplete = null)
		{
		}

		public void PlayPopupAnimation()
		{
		}

		public void PlayIconCatchAnimation()
		{
		}

		private void StopTextAnimation()
		{
		}

		[IteratorStateMachine(typeof(_003CTextAnimation_003Ed__24))]
		private IEnumerator TextAnimation(ulong value, float duration, Action onComplete = null)
		{
			return null;
		}
	}
}
