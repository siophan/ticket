using Cpp2ILInjected;
using GameScripts.Currency.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Currency.AdaptivePriceView;

public class AdaptivePriceViewItem : MonoBehaviour
{
	private Image icon;

	private TMP_Text text;

	private FitToTextSize fitToTextSize;

	private FitToChildrenSize fitToChildrenSize;

	private bool isInitialized;

	private void Awake()
	{
		Initialize();
	}

	private void Initialize()
	{
		if (!isInitialized)
		{
			isInitialized = true;
			FitToTextSize componentInChildren = GetComponentInChildren<FitToTextSize>();
			fitToTextSize = componentInChildren;
			FitToChildrenSize component = GetComponent<FitToChildrenSize>();
			fitToChildrenSize = component;
		}
	}

	public void SetData(Sprite icon, string text)
	{
		//IL_002b: Expected I, but got Obj
		Initialize();
		this.icon.sprite = icon;
		TMP_Text tMP_Text = this.text;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v107 @ r8_v3 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		if ((bool)fitToTextSize)
		{
			fitToTextSize.UpdateSize();
		}
		if ((bool)fitToChildrenSize)
		{
			fitToChildrenSize.UpdateSize();
		}
	}

	public void SetData(CurrencyId currencyId, string text)
	{
		//IL_0054: Expected I4, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929194]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		int textSpriteIndex = CurrenciesConfig.GetTextSpriteIndex(currencyId);
		object obj = default;
		object arg = (int)obj;
		string data = $"<sprite={arg}>{text}";
		SetData(data);
	}

	public void SetData(string text)
	{
		//IL_000d: Expected I, but got Obj
		Initialize();
		TMP_Text tMP_Text = this.text;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v43 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		if ((bool)fitToTextSize)
		{
			fitToTextSize.UpdateSize();
		}
		if ((bool)fitToChildrenSize)
		{
			fitToChildrenSize.UpdateSize();
		}
	}

	public void SetTextColor(Color color)
	{
		//IL_0017: Expected I, but got Obj
		TMP_Text tMP_Text = text;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v12 @ r8_v1 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
	}
}
