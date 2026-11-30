using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Players;
using UnityEngine;

namespace GameScripts.Endings.ThePress;

public class CardsOverEyes : MonoBehaviour
{
	private Transform[] cards;

	private GameObject darkness;

	private float rise = 0.35f;

	private float stagger = 0.35f;

	private Vector3[] places;

	private Sequence slide;

	private Player watcher;

	private bool IsShown__BackingField;

	public bool IsShown
	{
		get
		{
			return IsShown__BackingField;
		}
		private set
		{
			IsShown__BackingField = value;
		}
	}

	private Vector3[] Places
	{
		get
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Expected Obj, but got Unknown
			//IL_0066: Expected Obj, but got I4
			//IL_006f: Expected Obj, but got I4
			//IL_0078: Expected Obj, but got I4
			//IL_00be: Expected Obj, but got I
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Expected Obj, but got Unknown
			//IL_0103: Expected Obj, but got F4
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Expected Obj, but got Unknown
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Expected Obj, but got Unknown
			Vector3[] result = places;
			if (places == null)
			{
				Transform[] array = cards;
				Vector3[] array2 = new Vector3[array.Length];
				Transform[] array3 = cards;
				object obj = array2 + 32;
				object obj2 = 32;
				object obj3 = 0;
				object obj4 = 0;
				while ((nint)obj4 < array3.Length)
				{
					Transform[] array4 = cards;
					if ((nint)obj3 < array4.Length)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ r14_v6+v164 @ rax_v12 (UnityEngine.Transform[])]");
						Vector3 localPosition = ((Transform)0).localPosition;
						if ((nint)obj3 < array2.Length)
						{
							obj3++;
							obj = localPosition.x;
							obj2 += 8;
							_ = localPosition.z;
							obj += 12;
							array3 = cards;
							obj4 = obj3;
							continue;
						}
					}
					return (Vector3[])(object)new IndexOutOfRangeException();
				}
				places = array2;
				result = array2;
			}
			return result;
		}
	}

	private void Awake()
	{
		Vector3[] array = Places;
		if (!IsShown__BackingField)
		{
			GameObject gameObject = base.gameObject;
			gameObject.SetActive(value: false);
		}
	}

	private void LateUpdate()
	{
		FollowEyes();
	}

	private void OnDestroy()
	{
		if (slide != null)
		{
			TweenExtensions.Kill(slide);
		}
	}

	public unsafe void Show(Player player, float coverTime)
	{
		//IL_00a3: Expected Obj, but got I4
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected Obj, but got Unknown
		//IL_00e4: Expected Obj, but got I4
		//IL_00ed: Expected Obj, but got I4
		//IL_00f6: Expected Obj, but got I4
		//IL_00ff: Expected Obj, but got I4
		//IL_0137: Expected VT, but got Ref
		//IL_0137: Expected Obj, but got I
		//IL_0173: Expected VT, but got Ref
		//IL_0173: Expected Obj, but got I
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Expected Obj, but got Unknown
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Expected Obj, but got Unknown
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Expected Obj, but got Unknown
		//IL_0206: Expected Obj, but got I
		watcher = player;
		IsShown__BackingField = true;
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: true);
		darkness.SetActive(value: false);
		FollowEyes();
		if (slide != null)
		{
			TweenExtensions.Kill(slide);
		}
		Sequence sequence = DOTween.Sequence();
		slide = sequence;
		Transform[] array = cards;
		object obj = array.Length - 1;
		Transform[] array2 = cards;
		object obj2 = obj * stagger;
		float num = (float)obj2 + 1f;
		float num2 = coverTime / num;
		object obj3 = 0;
		object obj4 = 32;
		object obj5 = 0;
		object obj6 = 0;
		object obj7 = default;
		object obj8 = default;
		Tween t = default;
		object obj9 = default;
		while ((nint)obj5 < array2.Length)
		{
			Transform[] array3 = cards;
			Vector3[] array4 = Places;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v150 @ rdi_v4+v168 @ rax_v23 (UnityEngine.Transform[])]");
			((Transform)0).localPosition = (Vector3)(&obj7);
			Transform[] array5 = cards;
			Vector3[] array6 = Places;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v150 @ rdi_v4+v170 @ rax_v26 (UnityEngine.Transform[])]");
			TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOLocalMove((Transform)0, (Vector3)(&obj8), num2);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
			float num3 = (float)obj6 * stagger;
			float atPosition = num3 * num2;
			Sequence sequence2 = TweenSettingsExtensions.Insert(slide, atPosition, t);
			array2 = cards;
			obj6++;
			obj4 += 8;
			obj3 += 12;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v145 @ r14_v4+20+v171 @ rax_v27 (UnityEngine.Vector3[])]");
			obj8 = 0;
			obj7 = obj9;
			obj5 = obj6;
		}
		TweenCallback callback = () =>
		{
			darkness.SetActive(value: true);
		};
		Sequence sequence3 = TweenSettingsExtensions.AppendCallback(slide, callback);
	}

	public void Hide()
	{
		IsShown__BackingField = false;
		watcher = null;
		if (slide != null)
		{
			TweenExtensions.Kill(slide);
		}
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: false);
	}

	private unsafe void FollowEyes()
	{
		//IL_0099: Expected VT, but got Ref
		//IL_0099: Expected VT, but got Ref
		if ((bool)watcher)
		{
			Transform transform = base.transform;
			PlayerLook look = watcher.Look;
			Vector3 eyePosition = look.EyePosition;
			PlayerLook look2 = watcher.Look;
			Quaternion eyeRotation = look2.EyeRotation;
			object obj = default;
			object obj2 = default;
			transform.SetPositionAndRotation((Vector3)(&obj), (Quaternion)(&obj2));
		}
	}

	private Vector3[] ReadPlaces()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_003a: Expected Obj, but got I4
		//IL_0043: Expected Obj, but got I4
		//IL_004c: Expected Obj, but got I4
		//IL_0092: Expected Obj, but got I
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected Obj, but got Unknown
		//IL_00d7: Expected Obj, but got F4
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected Obj, but got Unknown
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected Obj, but got Unknown
		Transform[] array = cards;
		Vector3[] array2 = new Vector3[array.Length];
		Transform[] array3 = cards;
		object obj = array2 + 32;
		object obj2 = 32;
		object obj3 = 0;
		object obj4 = 0;
		while (true)
		{
			if ((nint)obj4 < array3.Length)
			{
				Transform[] array4 = cards;
				if ((nint)obj3 >= array4.Length)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ r14_v4+v72 @ rax_v10 (UnityEngine.Transform[])]");
				Vector3 localPosition = ((Transform)0).localPosition;
				if ((nint)obj3 >= array2.Length)
				{
					break;
				}
				obj3++;
				obj = localPosition.x;
				obj2 += 8;
				_ = localPosition.z;
				obj += 12;
				array3 = cards;
				obj4 = obj3;
				continue;
			}
			return array2;
		}
		return (Vector3[])(object)new IndexOutOfRangeException();
	}

	private void _003CShow_003Eb__16_0()
	{
		darkness.SetActive(value: true);
	}
}
