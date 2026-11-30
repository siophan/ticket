using GameScripts.Core.Services;
using GameScripts.Core.States;
using UnityEngine;

namespace GameScripts.Core.Common
{
	public class Bootstrapper : MonoBehaviour
	{
		[SerializeField]
		private GameStateMachine gameStateMachine;

		[SerializeField]
		private ServicesProvider servicesProvider;

		private static Bootstrapper Instance { get; set; }

		private void Awake()
		{
		}

		private void Start()
		{
		}
	}
}
