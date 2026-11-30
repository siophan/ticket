using GameScripts.Tickets;
using UnityEngine;

namespace GameScripts.Endings.WallsAreATicket
{
	[RequireComponent(typeof(FoilPanel))]
	public class WallHole : MonoBehaviour
	{
		[SerializeField]
		private Transform eyesEnd;

		private FoilPanel foil;

		// [recovered]
		public FoilPanel Foil => (bool)foil ? foil : (foil = GetComponent<FoilPanel>());

		// [recovered]
		public Transform EyesEnd => eyesEnd;

		// [recovered]
		public bool IsOpen => Foil.IsScratchedOpen;

		// [recovered]
		public void Show()
		{
			gameObject.SetActive(true);
		}
	}
}
