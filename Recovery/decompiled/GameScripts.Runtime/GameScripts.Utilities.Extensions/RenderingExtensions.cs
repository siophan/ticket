using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Utilities.Extensions;

public static class RenderingExtensions
{
	public static int hashMainTex;

	public static void CustomGraphicsBlit(RenderTexture source, RenderTexture dest, Material fxMaterial, int passNr)
	{
		//IL_0130: Expected I, but got Obj
		//IL_0015: Expected Obj, but got I
		//IL_0026: Expected I4, but got Obj
		RenderTexture.SetActive(dest);
		nint num = (nint)typeof(RenderingExtensions);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rdx_v3 (Il2CppClass<GameScripts.Utilities.Extensions.RenderingExtensions>)+98]");
		object obj = 0;
		fxMaterial.SetTextureImpl((int)obj, (Texture)source);
		GL.PushMatrix();
		GL.LoadOrtho();
		bool flag = fxMaterial.SetPass(passNr);
		GL.Begin(7);
		GL.MultiTexCoord2(0, 0f, 0f);
		GL.Vertex3(0f, 0f, 0f);
		GL.MultiTexCoord2(0, 1f, 0f);
		GL.Vertex3(1f, 0f, 0f);
		GL.MultiTexCoord2(0, 1f, 1f);
		GL.Vertex3(1f, 1f, 0f);
		GL.MultiTexCoord2(0, 0f, 1f);
		GL.Vertex3(0f, 1f, 0f);
		GL.End();
		GL.PopMatrix();
	}

	public unsafe static void ChangeAlpha(SpriteRenderer spriteRenderer, float targetAlpha)
	{
		//IL_001a: Expected VT, but got Ref
		Color color = spriteRenderer.color;
		object obj = default;
		spriteRenderer.color = (Color)(&obj);
	}

	public unsafe static void ChangeAlpha(SpriteRenderer spriteRenderer, float targetAlpha, float t)
	{
		//IL_0016: Invalid comparison between I4 and F4
		//IL_004f: Expected VT, but got Ref
		Color color = spriteRenderer.color;
		if (0f > t || !(t > 1f))
		{
		}
		object obj = default;
		spriteRenderer.color = (Color)(&obj);
	}

	public static void ChangeAlpha(Graphic image, float targetAlpha)
	{
		//IL_0008: Expected I, but got Obj
		//IL_001a: Expected I, but got Obj
		nint num = (nint)image;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v18 @ r8_v1 (Il2CppClass<UnityEngine.UI.Graphic>)+290] (should have been resolved before IL gen)");
		nint num2 = (nint)image;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v29 @ r8_v3 (Il2CppClass<UnityEngine.UI.Graphic>)+2A0] (should have been resolved before IL gen)");
	}

	public static void ChangeAlpha(Graphic image, float targetAlpha, float t)
	{
		//IL_0008: Expected I, but got Obj
		//IL_001b: Invalid comparison between I4 and F4
		//IL_004f: Expected I, but got Obj
		nint num = (nint)image;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v22 @ r8_v1 (Il2CppClass<UnityEngine.UI.Graphic>)+290] (should have been resolved before IL gen)");
		if (0f > t || !(t > 1f))
		{
		}
		nint num2 = (nint)image;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v77 @ r8_v3 (Il2CppClass<UnityEngine.UI.Graphic>)+2A0] (should have been resolved before IL gen)");
	}

	public unsafe static void ParticleSystemSetupAndPlay(ref ParticleSystem particleSystem, Vector3 position, (short, short) emission = default((short, short)), (float, float) size = default((float, float)), (float, float) speed = default((float, float)))
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected VT, but got Unknown
		//IL_0092: Invalid comparison between VT and I4
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected VT, but got Unknown
		//IL_0127: Expected I4, but got VT
		//IL_0122: Expected native int or pointer, but got VT
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected VT, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected VT, but got Unknown
		//IL_018e: Expected Ref, but got VT
		//IL_00b7: Expected Obj, but got VT
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Expected VT, but got Unknown
		//IL_022f: Expected F4, but got I
		//IL_022f: Expected F4, but got I
		//IL_022a: Expected native int or pointer, but got VT
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Expected VT, but got Unknown
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Expected VT, but got Unknown
		//IL_0272: Expected Ref, but got VT
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Expected VT, but got Unknown
		//IL_0313: Expected F4, but got I
		//IL_0313: Expected F4, but got I
		//IL_030e: Expected native int or pointer, but got VT
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Expected VT, but got Unknown
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Expected VT, but got Unknown
		//IL_0356: Expected Ref, but got VT
		object obj2 = default;
		object obj = obj2 - 79;
		_ = 0;
		_ = 0;
		UnityEngine.Transform transform = particleSystem.transform;
		Vector3 position2 = (Vector3)(obj + 23);
		_ = position.z;
		_ = position.x;
		transform.position = position2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1806A94B0");
		if (emission == ((short, short))(object)0)
		{
			object obj3 = emission >> 16;
			if (obj3 == null)
			{
				goto IL_0193;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1806A94B0");
		ParticleSystem.Burst burst = (ParticleSystem.Burst)(obj - 41);
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+69]");
		*(ParticleSystem.Burst*)(nint)burst = new ParticleSystem.Burst(0f, (short)(int)emission, 0);
		ParticleSystem.Burst burst2 = (ParticleSystem.Burst)(obj - 105);
		ParticleSystem.EmissionModule emissionModule = (ParticleSystem.EmissionModule)(obj - 121);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-29]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-19]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-9]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+7]");
		_ = 0;
		((ParticleSystem.EmissionModule*)emissionModule)->SetBurst(0, burst2);
		goto IL_0193;
		IL_0277:
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805AD00Eh\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+77]");
		if ((nint)0 == 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+7B]");
			bool flag = (nint)0 == 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805AD00Eh\"");
			if (flag)
			{
				goto IL_035b;
			}
		}
		ParticleSystem.MinMaxCurve minMaxCurve = (ParticleSystem.MinMaxCurve)(obj - 105);
		_ = 0;
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+77]");
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+7B]");
		System.Runtime.CompilerServices.Unsafe.Write((void*)(nint)minMaxCurve, new ParticleSystem.MinMaxCurve(num, 0f));
		ParticleSystem.MinMaxCurve startSpeed = (ParticleSystem.MinMaxCurve)(obj - 41);
		ParticleSystem.MainModule mainModule = (ParticleSystem.MainModule)(obj + 87);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-69]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-59]");
		_ = 0;
		((ParticleSystem.MainModule*)mainModule)->startSpeed = startSpeed;
		goto IL_035b;
		IL_035b:
		particleSystem.Play();
		return;
		IL_0193:
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805ACFBFh\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-71]");
		if ((nint)0 == 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-6D]");
			bool flag2 = (nint)0 == 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805ACFBFh\"");
			if (flag2)
			{
				goto IL_0277;
			}
		}
		ParticleSystem.MinMaxCurve minMaxCurve2 = (ParticleSystem.MinMaxCurve)(obj - 105);
		_ = 0;
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-71]");
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-6D]");
		System.Runtime.CompilerServices.Unsafe.Write((void*)(nint)minMaxCurve2, new ParticleSystem.MinMaxCurve(num2, 0f));
		ParticleSystem.MinMaxCurve startSize = (ParticleSystem.MinMaxCurve)(obj - 41);
		ParticleSystem.MainModule mainModule2 = (ParticleSystem.MainModule)(obj + 87);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-69]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1-59]");
		_ = 0;
		((ParticleSystem.MainModule*)mainModule2)->startSize = startSize;
		goto IL_0277;
	}

	public unsafe static void ParticleSystemSetupAndPlayWithColor(ref ParticleSystem particleSystem, Vector3 position, (Color, Color) color = default((Color, Color)), (short, short) emission = default((short, short)), (float, float) size = default((float, float)), (float, float) speed = default((float, float)))
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		//IL_0343: Expected Obj, but got VT
		//IL_038d: Invalid comparison between F4 and Obj
		//IL_03ac: Invalid comparison between F4 and I4
		//IL_03d5: Expected Obj, but got I4
		//IL_0085: Expected Obj, but got I
		//IL_00c2: Invalid comparison between F4 and Obj
		//IL_00e1: Invalid comparison between F4 and I4
		//IL_010a: Expected Obj, but got I4
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Expected VT, but got Unknown
		//IL_0196: Expected VT, but got Ref
		//IL_0191: Expected native int or pointer, but got VT
		//IL_02dc: Expected VT, but got I
		//IL_02dc: Expected VT, but got Ref
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected VT, but got Unknown
		//IL_01e1: Expected VT, but got Ref
		//IL_01dc: Expected native int or pointer, but got VT
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Expected Obj, but got Unknown
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Expected VT, but got Unknown
		//IL_0284: Expected native int or pointer, but got VT
		//IL_02a1: Expected VT, but got Ref
		//IL_02b1: Expected Obj, but got I
		object obj2 = default;
		object obj = obj2 - 72;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [color @ r8 (System.ValueTuple`2<UnityEngine.Color, UnityEngine.Color>)+10]");
		_ = 0;
		object obj4 = default;
		object obj3 = obj4 - obj4;
		object obj5 = obj4 - obj4;
		object obj6 = obj4 - obj4;
		object obj7 = obj3 * obj3;
		object obj8 = color * color;
		object obj9 = obj5 * obj5;
		object obj10 = obj8 + obj7;
		object obj11 = obj6 * obj6;
		object obj12 = obj10 + obj9;
		object obj13 = obj12 + obj11;
		bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)9.9999994E-11f) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13);
		float num = 9.9999994E-11f - (float)obj13;
		bool flag2 = num == 0f;
		bool flag3 = !flag;
		bool flag4 = !flag2;
		object obj14 = flag4 & flag3;
		if (obj14 != null)
		{
			object obj15 = obj4 - obj4;
			object obj16 = obj4 - obj4;
			obj7 = obj15 * obj15;
			object obj17 = obj4 - obj4;
			obj9 = obj16 * obj16;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [color @ r8 (System.ValueTuple`2<UnityEngine.Color, UnityEngine.Color>)+10]");
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [color @ r8 (System.ValueTuple`2<UnityEngine.Color, UnityEngine.Color>)+10]");
			object obj18 = num2 * 0;
			obj11 = obj17 * obj17;
			object obj19 = obj18 + obj7;
			object obj20 = obj19 + obj9;
			obj13 = obj20 + obj11;
			bool flag5 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)9.9999994E-11f) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13);
			float num3 = 9.9999994E-11f - (float)obj13;
			bool flag6 = num3 == 0f;
			bool flag7 = !flag5;
			bool flag8 = !flag6;
			object obj21 = flag8 & flag7;
			if (obj21 != null)
			{
				goto IL_02bb;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1806A94B0");
		Gradient gradient = new Gradient();
		gradient.mode = GradientMode.Fixed;
		GradientColorKey[] colorKeys = new GradientColorKey[2];
		GradientColorKey gradientColorKey = (GradientColorKey)(obj - 128);
		_ = 0;
		_ = 0;
		object obj22 = default;
		*(GradientColorKey*)(nint)gradientColorKey = new GradientColorKey((Color)(&obj22), 0.5f);
		GradientColorKey gradientColorKey2 = (GradientColorKey)(obj - 104);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rbp_v1-80]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rbp_v1-70]");
		_ = 0;
		_ = 0;
		_ = 0;
		*(GradientColorKey*)(nint)gradientColorKey2 = new GradientColorKey((Color)(&obj22), 1f);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rbp_v1-68]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rbp_v1-58]");
		_ = 0;
		GradientAlphaKey[] alphaKeys = new GradientAlphaKey[2];
		object obj23 = obj + 96;
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1812E67B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rbp_v1+60]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1812E67B0");
		_ = 0;
		gradient.SetKeys(colorKeys, alphaKeys);
		ParticleSystem.MinMaxGradient minMaxGradient = (ParticleSystem.MinMaxGradient)(obj - 72);
		System.Runtime.CompilerServices.Unsafe.Write((void*)(nint)minMaxGradient, new ParticleSystem.MinMaxGradient(gradient));
		_ = 4;
		ParticleSystem.MainModule mainModule = default;
		mainModule.startColor = (ParticleSystem.MinMaxGradient)(&obj22);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rbp_v1-48]");
		obj22 = 0;
		goto IL_02bb;
		IL_02bb:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rbp_v1+70]");
		(float, float) speed2 = default;
		ParticleSystemSetupAndPlay(ref particleSystem, (Vector3)(&obj22), emission, ((float, float))0, speed2);
	}

	static RenderingExtensions()
	{
		//IL_0021: Expected I, but got Obj
		//IL_0031: Expected Obj, but got I
		//IL_0039: Expected Obj, but got I4
		int num = Shader.PropertyToID("_MainTex");
		nint num2 = (nint)typeof(RenderingExtensions);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ rcx_v3 (Il2CppClass<GameScripts.Utilities.Extensions.RenderingExtensions>)+98]");
		object obj = 0;
		obj = num;
	}
}
