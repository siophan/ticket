using UnityEngine;

namespace GameScripts.Services.ConfigsProvider
{
	public abstract class Config : ScriptableObject, IConfig
	{
		[field: SerializeField]
		public int Id { get; private set; }
	}
}
