using System;
using Cpp2ILInjected;
using GameScripts.Players;
using GameScripts.Vaults;
using UnityEngine;

namespace GameScripts.Endings.EndlessVaults;

public class EndlessVault : MonoBehaviour
{
	private VaultDoor door;

	private float doorwayDepth = 1.2f;

	private bool isDoorInUse;

	private Light[] lights;

	private float[] lightIntensities;

	private ReflectionProbe[] reflectionProbes;

	private float lightStrength = -1f;

	private void Awake()
	{
		//IL_003b: Expected Obj, but got I4
		//IL_0044: Expected Obj, but got I4
		//IL_004d: Expected Obj, but got I4
		//IL_0056: Expected Obj, but got I4
		//IL_0085: Expected Obj, but got I
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected Obj, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected Obj, but got Unknown
		Light[] componentsInChildren = GetComponentsInChildren<Light>();
		lights = componentsInChildren;
		Light[] array = lights;
		float[] array2 = new float[array.Length];
		lightIntensities = array2;
		Light[] array3 = lights;
		object obj = 32;
		object obj2 = 32;
		object obj3 = 0;
		object obj4 = 0;
		while ((nint)obj4 < array3.Length)
		{
			Light[] array4 = lights;
			float[] array5 = lightIntensities;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ r14_v4+v80 @ rax_v14 (UnityEngine.Light[])]");
			float intensity = ((Light)0).intensity;
			obj3++;
			array3 = lights;
			obj2 += 4;
			obj += 8;
			obj4 = obj3;
		}
		ReflectionProbe[] componentsInChildren2 = GetComponentsInChildren<ReflectionProbe>();
		reflectionProbes = componentsInChildren2;
	}

	public unsafe float GetDepth(Vector3 point)
	{
		//IL_001c: Expected VT, but got Ref
		Transform transform = base.transform;
		object obj = default;
		return transform.InverseTransformPoint((Vector3)(&obj)).z;
	}

	public unsafe bool IsEntered(Vector3 point)
	{
		//IL_00a8: Expected I4, but got Obj
		//IL_0034: Expected VT, but got Ref
		//IL_006c: Invalid comparison between F4 and I4
		Transform transform = base.transform;
		if ((object)transform != null)
		{
			object obj = default;
			Vector3 vector = transform.InverseTransformPoint((Vector3)(&obj));
			bool flag = vector.z < doorwayDepth;
			float num = vector.z - doorwayDepth;
			bool flag2 = num == 0f;
			bool flag3 = !flag;
			bool flag4 = !flag2;
			return flag4 & flag3;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public void ShowDoorShut()
	{
		isDoorInUse = false;
		door.ShowClosed();
	}

	public void ShowDoorOpen()
	{
		isDoorInUse = true;
		door.ShowOpen();
	}

	public void OpenDoor()
	{
		isDoorInUse = true;
		door.Open();
	}

	public unsafe void KeepDoorBehind(Player player, float shutDistance)
	{
		//IL_009e: Expected VT, but got Ref
		//IL_00b0: Expected I, but got Obj
		//IL_00c0: Expected Obj, but got I
		//IL_016e: Invalid comparison between F4 and I4
		//IL_0197: Expected Obj, but got I4
		//IL_01f7: Expected VT, but got Ref
		//IL_01d6: Expected VT, but got Ref
		if (isDoorInUse)
		{
			Transform transform = player.transform;
			Vector3 position = transform.position;
			PlayerMovement movement = player.Movement;
			float radius = movement.Radius;
			float num = default;
			Vector3 pushOut = door.GetPushOut((Vector3)(&num), radius);
			nint num2 = (nint)typeof(Vector3);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v312 @ rcx_v8 (Il2CppClass<UnityEngine.Vector3>)+98]");
			object obj = 0;
			float num3 = pushOut.z;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v315 @ rdx_v8+8]");
			float num4 = num3 - 0f;
			float num5 = pushOut.x - (float)obj;
			object obj3 = default;
			object obj2 = obj3 - obj3;
			float num6 = num4 * num4;
			float num7 = num5 * num5;
			object obj4 = obj2 * obj2;
			float num8 = num7 + (float)obj4;
			float num9 = num8 + num6;
			bool flag = 9.9999994E-11f < num9;
			float num10 = 9.9999994E-11f - num9;
			bool flag2 = num10 == 0f;
			bool flag3 = !flag;
			bool flag4 = !flag2;
			object obj5 = flag4 & flag3;
			if (obj5 == null)
			{
				PlayerMovement movement2 = player.Movement;
				movement2.Shove((Vector3)(&num));
			}
			Transform transform2 = base.transform;
			Vector3 vector = transform2.InverseTransformPoint((Vector3)(&num));
			VaultDoor vaultDoor = door;
			if (vaultDoor.IsOpen__BackingField && vector.z > shutDistance)
			{
				vaultDoor.Close();
			}
			else if (vaultDoor.IsShutting__BackingField && doorwayDepth > vector.z)
			{
				vaultDoor.Open();
			}
		}
	}

	public void SetLightStrength(float strength)
	{
		//IL_004a: Expected Obj, but got I4
		//IL_0053: Expected Obj, but got I4
		//IL_005c: Expected Obj, but got I4
		//IL_0065: Expected Obj, but got I4
		//IL_0172: Expected Obj, but got I4
		//IL_017b: Expected Obj, but got I4
		//IL_0184: Expected Obj, but got I4
		//IL_00b4: Expected Obj, but got I
		//IL_01a1: Invalid comparison between F4 and I4
		//IL_01b0: Invalid comparison between F4 and I4
		//IL_01ee: Expected Obj, but got I
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Expected Obj, but got Unknown
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Expected Obj, but got Unknown
		//IL_00cc: Invalid comparison between F4 and I4
		//IL_00db: Invalid comparison between F4 and I4
		//IL_0119: Expected Obj, but got I
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Expected Obj, but got Unknown
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected Obj, but got Unknown
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Expected Obj, but got Unknown
		bool flag = strength == lightStrength;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805DA2DDh\"");
		if (flag)
		{
			return;
		}
		Light[] array = lights;
		lightStrength = strength;
		object obj = 32;
		object obj2 = 32;
		object obj3 = 0;
		object obj4 = 0;
		while ((nint)obj3 < array.Length)
		{
			Light[] array2 = lights;
			float[] array3 = lightIntensities;
			float num = strength;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v119 @ rdx_v8 (System.Single[])+v131 @ rbp_v5]");
			float intensity = num * 0f;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v134 @ r15_v5+v155 @ rax_v13 (UnityEngine.Light[])]");
			((Light)0).intensity = intensity;
			Light[] array4 = lights;
			bool flag2 = strength < 0f;
			bool flag3 = strength == 0f;
			bool flag4 = !flag2;
			bool flag5 = !flag3;
			bool flag6 = flag5 & flag4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v134 @ r15_v5+v156 @ rax_v15 (UnityEngine.Light[])]");
			((Behaviour)0).enabled = flag6;
			array = lights;
			obj4++;
			obj += 4;
			obj2 += 8;
			obj3 = obj4;
		}
		ReflectionProbe[] array5 = reflectionProbes;
		object obj5 = 32;
		object obj6 = 0;
		object obj7 = 0;
		while ((nint)obj6 < array5.Length)
		{
			ReflectionProbe[] array6 = reflectionProbes;
			bool flag7 = strength < 0f;
			bool flag8 = strength == 0f;
			bool flag9 = !flag7;
			bool flag10 = !flag8;
			bool flag11 = flag10 & flag9;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v138 @ r14_v5+v159 @ rax_v10 (UnityEngine.ReflectionProbe[])]");
			((Behaviour)0).enabled = flag11;
			array5 = reflectionProbes;
			obj7++;
			obj5 += 8;
			bool flag12 = reflectionProbes != null;
			obj6 = obj7;
			if (!flag12)
			{
				throw new NullReferenceException();
			}
		}
	}
}
