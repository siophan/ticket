using System;
using Cpp2ILInjected;
using GameScripts.Services.ConfigsProvider;
using UnityEngine.Localization;

namespace GameScripts.Services.SettingsService;

public class SettingsConfig : ConfigsContainerDictionary<SettingsConfig.SettingConfig, SettingId>
{
	[Serializable]
	public class SettingConfig
	{
		public enum Kinds
		{
			Toggle,
			Slider,
			Choice,
			Number
		}

		public enum ValueFormats
		{
			Percent,
			TwoDecimals,
			WholeNumber
		}

		private Kinds Kind__BackingField;

		private bool defaultOn;

		private float defaultValue;

		private int defaultChoice;

		private float MinValue__BackingField;

		private float MaxValue__BackingField = 1f;

		private float Step__BackingField;

		private bool IsGeometric__BackingField;

		private LocalizedString[] ChoiceLabels__BackingField;

		private float[] ChoiceValues__BackingField;

		private ChoiceSettings[] SettingsPerChoice__BackingField;

		public Kinds Kind
		{
			get
			{
				return Kind__BackingField;
			}
			private set
			{
				Kind__BackingField = value;
			}
		}

		public bool IsPerComputer
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public float MinValue
		{
			get
			{
				return MinValue__BackingField;
			}
			private set
			{
				MinValue__BackingField = value;
			}
		}

		public float MaxValue
		{
			get
			{
				return MaxValue__BackingField;
			}
			private set
			{
				MaxValue__BackingField = value;
			}
		}

		public float Step
		{
			get
			{
				return Step__BackingField;
			}
			private set
			{
				Step__BackingField = value;
			}
		}

		public bool IsGeometric
		{
			get
			{
				return IsGeometric__BackingField;
			}
			private set
			{
				IsGeometric__BackingField = value;
			}
		}

		public ValueFormats Format
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public LocalizedString MinValueLabel
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public LocalizedString[] ChoiceLabels
		{
			get
			{
				return ChoiceLabels__BackingField;
			}
			private set
			{
				ChoiceLabels__BackingField = value;
			}
		}

		public float[] ChoiceValues
		{
			get
			{
				return ChoiceValues__BackingField;
			}
			private set
			{
				ChoiceValues__BackingField = value;
			}
		}

		public ChoiceSettings[] SettingsPerChoice
		{
			get
			{
				return SettingsPerChoice__BackingField;
			}
			private set
			{
				SettingsPerChoice__BackingField = value;
			}
		}

		public LocalizedString CustomChoiceLabel
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public SettingValue UnavailableWhile
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public bool RequiresHdrDisplay
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public bool KeepOnReset
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public float DefaultValue
		{
			get
			{
				//IL_0077: Expected F4, but got I4
				//IL_004e: Expected F4, but got I4
				if (Kind__BackingField == Kinds.Toggle)
				{
					if ((defaultOn ? Kinds.Slider : Kinds.Toggle) != Kind__BackingField)
					{
						return 1f;
					}
					return 0f;
				}
				if (Kind__BackingField == Kinds.Choice)
				{
					return defaultChoice;
				}
				return defaultValue;
			}
		}

		private bool IsToggle => Kind__BackingField == Kinds.Toggle;

		private bool IsSlider
		{
			get
			{
				//IL_0010: Expected Obj, but got I4
				object obj = Kind__BackingField - 1;
				return obj == null;
			}
		}

		private bool IsChoice
		{
			get
			{
				//IL_0010: Expected Obj, but got I4
				object obj = Kind__BackingField - 2;
				return obj == null;
			}
		}

		private bool HasDefaultValue
		{
			get
			{
				if (Kind__BackingField != Kinds.Slider && Kind__BackingField != Kinds.Number)
				{
					return false;
				}
				return true;
			}
		}

		private bool HasChoices
		{
			get
			{
				if (Kind__BackingField != Kinds.Toggle && Kind__BackingField != Kinds.Choice)
				{
					return false;
				}
				return true;
			}
		}

		private bool HasSettingsPerChoice
		{
			get
			{
				//IL_00a6: Expected I4, but got Obj
				if (Kind__BackingField != Kinds.Choice)
				{
					return false;
				}
				ChoiceSettings[] array = SettingsPerChoice__BackingField;
				if (SettingsPerChoice__BackingField != null)
				{
					bool flag = array.Length < 0;
					bool flag2 = array.Length == 0;
					bool flag3 = !flag;
					bool flag4 = !flag2;
					return flag4 & flag3;
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
		}

		public float Constrain(float value)
		{
			//IL_01f3: Expected F4, but got I4
			//IL_002f: Expected Obj, but got I4
			//IL_011d: Invalid comparison between F4 and I4
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Expected Obj, but got Unknown
			//IL_00bc: Invalid comparison between F4 and I4
			//IL_0201: Invalid comparison between F4 and I4
			//IL_0210: Expected F4, but got I4
			//IL_00d9: Expected F4, but got I4
			bool flag = Kind__BackingField == Kinds.Toggle;
			float result2;
			if (!flag)
			{
				object obj = Kind__BackingField - 1;
				if (!flag)
				{
					obj--;
					if (flag)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804E3920");
						LocalizedString[] array = ChoiceLabels__BackingField;
						float num = (float)array.Length - 1f;
						if (!(num > 0f))
						{
							num = 0f;
						}
						float num2 = default;
						bool flag2 = num2 < 0f;
						float result = 0f;
						if (!flag2)
						{
							bool flag3 = !(num2 > num);
							result = num2;
							if (!flag3)
							{
								result = num;
							}
						}
						return result;
					}
					if ((nint)obj == 1)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800020E0");
						return value;
					}
				}
				bool flag4 = !(Step__BackingField > 0f);
				float num3 = value;
				if (!flag4)
				{
					float num4 = value - MinValue__BackingField;
					float num5 = num4 / Step__BackingField;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800020E0");
					float num6 = num5 * Step__BackingField;
					num3 = num6 + MinValue__BackingField;
				}
				result2 = MinValue__BackingField;
				if (!(MinValue__BackingField > num3))
				{
					float result3 = MaxValue__BackingField;
					if (MaxValue__BackingField > num3)
					{
						result3 = num3;
					}
					return result3;
				}
			}
			else
			{
				if (!(value < 0.5f))
				{
					return 1f;
				}
				result2 = 0f;
			}
			return result2;
		}

		public float GetSliderPosition(float value)
		{
			//IL_0136: Invalid comparison between I4 and F4
			//IL_0145: Expected F4, but got I4
			//IL_00fa: Expected F4, but got I4
			//IL_0074: Invalid comparison between I4 and F4
			//IL_0083: Expected F4, but got I4
			if (IsGeometric__BackingField)
			{
				float num = value / MinValue__BackingField;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C3820");
				float num2 = MaxValue__BackingField / MinValue__BackingField;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C3820");
				float num3 = num / num2;
				bool flag = 0f > num3;
				float result = 0f;
				if (!flag)
				{
					bool flag2 = !(1f > num3);
					result = 1f;
					if (!flag2)
					{
						result = num3;
					}
				}
				return result;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 0000000180681A50h\"");
			if (MinValue__BackingField == MaxValue__BackingField)
			{
				return 0f;
			}
			float num4 = MaxValue__BackingField - MinValue__BackingField;
			float num5 = value - MinValue__BackingField;
			float num6 = num5 / num4;
			bool flag3 = 0f > num6;
			float result2 = 0f;
			if (!flag3)
			{
				bool flag4 = !(1f > num6);
				result2 = 1f;
				if (!flag4)
				{
					result2 = num6;
				}
			}
			return result2;
		}

		public float GetValueAtSliderPosition(float position)
		{
			//IL_005b: Invalid comparison between I4 and F4
			//IL_006a: Expected F4, but got I4
			if (IsGeometric__BackingField)
			{
				float num = MaxValue__BackingField / MinValue__BackingField;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
				return num * MinValue__BackingField;
			}
			bool flag = 0f > position;
			float num2 = 0f;
			if (!flag)
			{
				bool flag2 = !(1f > position);
				num2 = 1f;
				if (!flag2)
				{
					num2 = position;
				}
			}
			float num3 = MaxValue__BackingField - MinValue__BackingField;
			float num4 = num3 * num2;
			return num4 + MinValue__BackingField;
		}

		public float GetChoiceValue(int choice)
		{
			//IL_0043: Expected F4, but got I4
			float[] array = ChoiceValues__BackingField;
			if (choice < array.Length)
			{
				return array[choice];
			}
			return choice;
		}

		public SettingValue[] GetChoiceSettings(int choice)
		{
			//IL_0087: Expected Obj, but got I
			ChoiceSettings[] array = SettingsPerChoice__BackingField;
			if (choice < array.Length)
			{
				if (choice < array.Length)
				{
					ChoiceSettings choiceSettings = array[choice];
					return choiceSettings.Values__BackingField;
				}
				return (SettingValue[])(object)new IndexOutOfRangeException();
			}
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v126 @ rcx_v4 (Il2CppClass<System.EmptyArray`1<GameScripts.Services.SettingsService.SettingValue>>)+98]");
			return (SettingValue[])0;
		}

		public bool SetsOtherSettings(SettingId id)
		{
			//IL_0018: Expected Obj, but got I4
			//IL_0021: Expected Obj, but got I4
			//IL_002a: Expected Obj, but got I4
			//IL_0038: Expected Obj, but got I4
			//IL_0041: Expected Obj, but got I4
			//IL_015b: Expected I4, but got Obj
			//IL_0056: Expected Obj, but got I
			//IL_006b: Expected Obj, but got I
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Expected Obj, but got Unknown
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Expected Obj, but got Unknown
			//IL_00ce: Expected Obj, but got I
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Expected Obj, but got Unknown
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Expected Obj, but got Unknown
			ChoiceSettings[] array = SettingsPerChoice__BackingField;
			object obj = 32;
			object obj2 = 0;
			object obj3 = 0;
			while ((nint)obj2 < array.Length)
			{
				object obj4 = 32;
				object obj5 = 0;
				while (true)
				{
					if ((nint)obj3 < array.Length)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ r10_v4+v114 @ rax_v6 (ChoiceSettings[])]");
						object obj6 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v28 @ rcx_v5+10]");
						object obj7 = 0;
						object obj8 = obj5;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v26 @ rdx_v5+18]");
						if ((nint)obj8 >= 0)
						{
							break;
						}
						object obj9 = obj5;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v26 @ rdx_v5+18]");
						if ((nint)obj9 < 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ r8_v6+v26 @ rdx_v5]");
							object obj10 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ rcx_v6+10]");
							if ((nint)0 != (nint)id)
							{
								obj5++;
								obj4 += 8;
								continue;
							}
							return true;
						}
					}
					IndexOutOfRangeException ex = new IndexOutOfRangeException();
					return (byte)(int)ex != 0;
				}
				obj3++;
				obj += 8;
				obj2 = obj3;
			}
			return false;
		}

		private float Snap(float value)
		{
			//IL_000b: Invalid comparison between F4 and I4
			if (Step__BackingField > 0f)
			{
				float num = value - MinValue__BackingField;
				float num2 = num / Step__BackingField;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800020E0");
				float num3 = num2 * Step__BackingField;
				return num3 + MinValue__BackingField;
			}
			return value;
		}

		public SettingConfig()
		{
			//IL_0025: Expected Obj, but got I
			//IL_004f: Expected Obj, but got I
			//IL_0079: Expected Obj, but got I
			LocalizedString localizedString = new LocalizedString();
			MinValueLabel__BackingField = localizedString;
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rcx_v7 (Il2CppClass<System.EmptyArray`1<UnityEngine.Localization.LocalizedString>>)+98]");
			object obj = 0;
			ChoiceLabels__BackingField = (LocalizedString[])obj;
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ rcx_v11 (Il2CppClass<System.EmptyArray`1<System.Single>>)+98]");
			object obj2 = 0;
			ChoiceValues__BackingField = (float[])obj2;
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v151 @ rcx_v15 (Il2CppClass<System.EmptyArray`1<GameScripts.Services.SettingsService.SettingsConfig+ChoiceSettings>>)+98]");
			object obj3 = 0;
			SettingsPerChoice__BackingField = (ChoiceSettings[])obj3;
			LocalizedString localizedString2 = new LocalizedString();
			CustomChoiceLabel__BackingField = localizedString2;
			float value = default;
			UnavailableWhile__BackingField = new SettingValue(SettingId.None, value)
			{
				Id__BackingField = SettingId.None
			};
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		}
	}

	[Serializable]
	public class ChoiceSettings
	{
		private SettingValue[] Values__BackingField;

		public SettingValue[] Values
		{
			get
			{
				return Values__BackingField;
			}
			private set
			{
				Values__BackingField = value;
			}
		}

		public ChoiceSettings()
		{
			//IL_0020: Expected Obj, but got I
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rcx_v4 (Il2CppClass<System.EmptyArray`1<GameScripts.Services.SettingsService.SettingValue>>)+98]");
			object obj = 0;
			Values__BackingField = (SettingValue[])obj;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		}
	}

	public SettingsConfig()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804DBFB0");
	}
}
