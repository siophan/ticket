using System;
using UnityEngine;

namespace GameScripts.Croupiers
{
	[Serializable]
	public class CroupierData
	{
		[field: SerializeField]
		public int Number { get; private set; }

		[field: SerializeField]
		public Vector3 Position { get; private set; }

		[field: SerializeField]
		public float Yaw { get; private set; }

		// [recovered]
		public CroupierData(int number, Vector3 position, float yaw)
		{
			Position = position;
			Yaw = yaw;
			Number = number;
		}
	}
}
