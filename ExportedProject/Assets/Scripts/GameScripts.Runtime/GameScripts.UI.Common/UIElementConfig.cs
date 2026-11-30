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

		// [recovered:inferred] the field holds an assembly-qualified type name; the binary's calls are unresolved, most likely Type.GetType / AssemblyQualifiedName.
		private Type ScriptType
		{
			get
			{
				return Script;
			}
			set
			{
				script = value?.AssemblyQualifiedName;
			}
		}

		// [recovered:inferred]
		public Type Script => string.IsNullOrEmpty(script) ? null : Type.GetType(script);
	}
}
