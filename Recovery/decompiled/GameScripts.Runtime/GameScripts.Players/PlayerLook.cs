using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService;
using GameScripts.Services.SettingsService;
using UnityEngine;

namespace GameScripts.Players;

public class PlayerLook : MonoBehaviour, IInjectable
{
	private Transform head;

	private IInputService inputService;

	private ISettingsService settingsService;

	private PlayerConfig config;

	private float pitch;

	private bool IsLookInputEnabled__BackingField = true;

	public bool IsLookInputEnabled
	{
		get
		{
			return IsLookInputEnabled__BackingField;
		}
		private set
		{
			IsLookInputEnabled__BackingField = value;
		}
	}

	public unsafe Vector3 EyePosition
	{
		get
		{
			//IL_0065: Expected VT, but got Obj
			//IL_003b: Expected native int or pointer, but got VT
			//IL_004d: Expected native int or pointer, but got VT
			if ((object)head != null)
			{
				Vector3 position = head.position;
				Vector3 vector = default;
				((Vector3*)(nint)vector)->x = position.x;
				((Vector3*)(nint)vector)->z = position.z;
				return vector;
			}
			NullReferenceException ex = new NullReferenceException();
			return (Vector3)ex;
		}
	}

	public unsafe Quaternion EyeRotation
	{
		get
		{
			//IL_0053: Expected VT, but got Obj
			//IL_003b: Expected native int or pointer, but got VT
			if ((object)head != null)
			{
				Quaternion quaternion = default;
				((Quaternion*)(nint)quaternion)->x = head.rotation.x;
				return quaternion;
			}
			NullReferenceException ex = new NullReferenceException();
			return (Quaternion)ex;
		}
	}

	public Vector2 LookDelta
	{
		get
		{
			//IL_00c8: Expected VT, but got Obj
			if (inputService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				if ((object)config != null && settingsService != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
					if (settingsService != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
						object obj = default;
						if (obj != null || settingsService != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
							object obj2 = default;
							if (obj2 == null)
							{
								Vector2 stickLookDelta = GetStickLookDelta();
								Vector2 result = default;
								return result;
							}
						}
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (Vector2)ex;
		}
	}

	private void Construct(IInputService inputService, IConfigsProvider configsProvider, ISettingsService settingsService)
	{
		this.inputService = inputService;
		this.settingsService = settingsService;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		PlayerConfig playerConfig = default;
		config = playerConfig;
	}

	private void Update()
	{
		if (IsLookInputEnabled__BackingField)
		{
			RotateByLookInput();
		}
	}

	public void EnableLookInput()
	{
		IsLookInputEnabled__BackingField = true;
	}

	public void DisableLookInput()
	{
		IsLookInputEnabled__BackingField = false;
	}

	public unsafe void LookStraightAhead()
	{
		//IL_001f: Expected VT, but got Ref
		pitch = 0f;
		object obj = default;
		head.localRotation = (Quaternion)(&obj);
	}

	public unsafe void TurnToward(Vector3 direction, float share)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_0060: Expected I, but got Obj
		//IL_007a: Expected Obj, but got I
		//IL_0088: Expected I, but got Obj
		//IL_00a5: Expected Obj, but got I
		//IL_00d1: Expected Obj, but got I
		//IL_0116: Invalid comparison between Obj and F4
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Expected Ref, but got Unknown
		//IL_0420: Expected Obj, but got I
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Expected Ref, but got Unknown
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Expected Ref, but got Unknown
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Expected Ref, but got Unknown
		//IL_015e: Expected Obj, but got I
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Expected VT, but got Unknown
		//IL_02c5: Expected I, but got Obj
		//IL_02d5: Expected Obj, but got I
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Expected F4, but got Unknown
		//IL_0335: Expected Obj, but got I
		//IL_04c0: Invalid comparison between I4 and F4
		//IL_04cf: Expected F4, but got I4
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0502: Expected Ref, but got Unknown
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Expected VT, but got Unknown
		object obj2 = default;
		object obj = obj2 - 95;
		Transform transform = base.transform;
		Transform transform2 = base.transform;
		Quaternion rotation = transform2.rotation;
		nint num = (nint)typeof(Vector3);
		_ = direction.x;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v173 @ rdx_v5 (Il2CppClass<UnityEngine.Vector3>)+98]");
		object obj3 = 0;
		nint num2 = (nint)typeof(Mathf);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v175 @ rax_v7+18]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v179 @ rax_v8 (Il2CppClass<UnityEngine.Mathf>)+98]");
		object obj4 = 0;
		float num4 = default;
		float num3 = num4 * num4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ rbp_v1-29]");
		nint num5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ rbp_v1-29]");
		object obj5 = num5 * 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v175 @ rax_v7+20]");
		float num6 = 0f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v175 @ rax_v7+20]");
		float num7 = num6 * 0f;
		float num8 = num3 + (float)obj5;
		float num9 = num8 + num7;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num9))
		{
			float num10 = num4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ rbp_v1-35]");
			float num11 = num10 * 0f;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ rbp_v1-29]");
			nint num12 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ rbp_v1-39]");
			object obj6 = num12 * 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v175 @ rax_v7+20]");
			float num13 = 0f * direction.z;
			float num14 = num11 + (float)obj6;
			float num15 = num14 + num13;
			float num16 = num15 / num9;
			num7 = num16 * num4;
			float num17 = num16;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v175 @ rax_v7+20]");
			float num18 = num17 * 0f;
			float num19 = direction.z - num18;
			float num20 = num4;
			float num21 = num19;
		}
		else
		{
			float num20 = direction.x;
			float num21 = direction.z;
		}
		ref Vector3 upwards = ref *(Vector3*)(obj - 57);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v173 @ rdx_v5 (Il2CppClass<UnityEngine.Vector3>)+98]");
		object obj7 = 0;
		ref Vector3 forward = ref *(Vector3*)(obj - 41);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v301 @ rax_v10+18]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v301 @ rax_v10+20]");
		_ = 0;
		Quaternion quaternion = Quaternion.Internal_LookRotation(ref forward, ref upwards);
		ref Quaternion b = ref *(Quaternion*)(obj - 41);
		ref Quaternion a = ref *(Quaternion*)(obj - 57);
		_ = rotation.x;
		_ = quaternion.x;
		Quaternion quaternion2 = Quaternion.Internal_Slerp(ref a, ref b, share);
		Quaternion rotation2 = (Quaternion)(obj - 41);
		_ = quaternion2.x;
		transform.rotation = rotation2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
		if (quaternion2.x > 1E-05f)
		{
			num7 = direction.y / quaternion2.x;
			float num20 = direction.z / quaternion2.x;
			float num22 = num4;
		}
		else
		{
			nint num23 = (nint)typeof(Vector3);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v339 @ rax_v21 (Il2CppClass<UnityEngine.Vector3>)+98]");
			object obj8 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v340 @ rax_v22+8]");
			_ = 0;
			float num22 = share;
		}
		PlayerConfig playerConfig = config;
		float num24 = playerConfig.PitchLimit__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
		float num25 = num24 ^ 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C3440");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ rbp_v1-35]");
		nint num26 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
		object obj9 = num26 ^ 0;
		float num27 = (float)obj9 * 57.29578f;
		if (!(num25 > num27))
		{
			num25 = playerConfig.PitchLimit__BackingField;
			if (playerConfig.PitchLimit__BackingField > num27)
			{
				num25 = num27;
			}
		}
		bool flag = 0f > share;
		float num28 = 0f;
		if (!flag)
		{
			bool flag2 = !(1f > share);
			num28 = 1f;
			if (!flag2)
			{
				num28 = share;
			}
		}
		float num29 = num25 - pitch;
		_ = 0;
		ref Vector3 euler = ref *(Vector3*)(obj - 57);
		float num30 = num29 * num28;
		float num31 = (pitch = num30 + pitch) * ((float)Math.PI / 180f);
		Quaternion quaternion3 = Quaternion.Internal_FromEulerRad(ref euler);
		Quaternion localRotation = (Quaternion)(obj - 41);
		_ = quaternion3.x;
		head.localRotation = localRotation;
	}

	private unsafe void RotateByLookInput()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected F4, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected F4, but got Unknown
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected F4, but got Unknown
		//IL_019b: Expected VT, but got Ref
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		PlayerConfig playerConfig = config;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
		object obj = default;
		float num = (float)obj * playerConfig.LookSensitivity__BackingField;
		object obj2 = default;
		float num2 = num * (float)obj2;
		object obj3 = default;
		float num3 = num * (float)obj3;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj4 = default;
		if (obj4 != null)
		{
			float num4 = num3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
			num3 = num4 ^ 0;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj5 = default;
		if (obj5 != null)
		{
			float num5 = num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
			num2 = num5 ^ 0;
		}
		Vector2 stickLookDelta = GetStickLookDelta();
		float num6 = num2 + (float)obj2;
		float yAngle = (float)stickLookDelta + num3;
		Transform transform = base.transform;
		transform.Rotate(0f, yAngle, 0f);
		PlayerConfig playerConfig2 = config;
		float num7 = pitch - num6;
		float num8 = playerConfig2.PitchLimit__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
		float num9 = num8 ^ 0;
		if (!(num9 > num7))
		{
			num9 = playerConfig2.PitchLimit__BackingField;
			if (playerConfig2.PitchLimit__BackingField > num7)
			{
				num9 = num7;
			}
		}
		pitch = num9;
		Vector3 euler = default;
		Quaternion quaternion = Quaternion.Internal_FromEulerRad(ref euler);
		float num10 = default;
		head.localRotation = (Quaternion)(&num10);
	}

	private Vector2 GetMouseLookDelta()
	{
		//IL_00c8: Expected VT, but got Obj
		if (inputService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			if ((object)config != null && settingsService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
				if (settingsService != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
					object obj = default;
					if (obj != null || settingsService != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
						object obj2 = default;
						if (obj2 == null)
						{
							Vector2 result = default;
							return result;
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector2)ex;
	}

	private Vector2 GetStickLookDelta()
	{
		//IL_0171: Expected VT, but got Obj
		//IL_001d: Expected I, but got Obj
		//IL_002d: Expected Obj, but got I
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		//IL_007f: Invalid comparison between F4 and Obj
		Vector2 result = default;
		if (inputService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			nint num = (nint)typeof(Vector2);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rcx_v4 (Il2CppClass<UnityEngine.Vector2>)+98]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rax_v5+4]");
			object obj3 = default;
			object obj2 = obj3 - 0;
			object obj5 = default;
			object obj4 = obj5 - obj;
			object obj6 = obj2 * obj2;
			object obj7 = obj4 * obj4;
			object obj8 = obj7 + obj6;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)9.9999994E-11f) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8))
			{
				goto IL_0156;
			}
			if (settingsService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
				if (settingsService != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
					float deltaTime = Time.deltaTime;
					if (settingsService != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
						object obj9 = default;
						if (obj9 != null || settingsService != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
							object obj10 = default;
							if (obj10 == null)
							{
								return result;
							}
							goto IL_0156;
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector2)ex;
		IL_0156:
		return result;
	}
}
