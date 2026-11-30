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

		public FoilPanel Foil => null;

		public Transform EyesEnd => null;

		public bool IsOpen => false;

		public void Show()
		{
		}
	}
}
