using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Vaults;
using UnityEngine;

namespace GameScripts.Owners;

public class OwnerPortrait : MonoBehaviour, IInjectable
{
	private OwnerId owner;

	private NumeralPlate plate;

	private IPlayerProgressService playerProgressService;

	public Transform Eyes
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

	public OwnerId Owner => owner;

	private void Construct(IPlayerProgressService playerProgressService)
	{
		this.playerProgressService = playerProgressService;
	}

	private void Start()
	{
		//IL_002b: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rax_v4+48]");
		int numeral = ((VaultData)0).GetNumeral(owner);
		plate.Engrave(numeral);
	}
}
