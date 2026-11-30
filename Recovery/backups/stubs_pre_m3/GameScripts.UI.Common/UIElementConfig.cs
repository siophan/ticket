using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace GameScripts.UI.Common
{
	[Serializable]
	public class UIElementConfig
	{
		[SerializeField]
		[HideInInspector]
		private string script;

		[field: SerializeField]
		public UIElementId Id { get; private set; }

		[field: SerializeField]
		public UIElementParent Parent { get; private set; }

		[field: SerializeField]
		public AssetReferenceGameObject Prefab { get; private set; }

		[field: SerializeField]
		public int Order { get; private set; }

		[field: SerializeField]
		public bool Prewarm { get; private set; }

		[field: SerializeField]
		public bool PauseTimeOnOpen { get; private set; }

		[field: SerializeField]
		public bool IsFullGameOnly { get; private set; }

		private Type ScriptType
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Type Script => null;
	}
}
