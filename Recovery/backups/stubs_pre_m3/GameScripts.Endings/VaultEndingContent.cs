using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.Players;
using UnityEngine;

namespace GameScripts.Endings
{
	public abstract class VaultEndingContent : MonoBehaviour
	{
		[SerializeField]
		private Transform bodyPose;

		public Transform BodyPose => null;

		public abstract UniTask PlayAsync(Player player, CancellationToken cancellationToken);
	}
}
