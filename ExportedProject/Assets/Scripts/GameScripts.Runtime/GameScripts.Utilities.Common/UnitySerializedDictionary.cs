using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.Utilities.Common
{
	public class UnitySerializedDictionary<TKey, TValue> : Dictionary<TKey, TValue>, ISerializationCallbackReceiver
	{
		[SerializeField]
		[HideInInspector]
		private List<TKey> keyData = new List<TKey>();

		[SerializeField]
		[HideInInspector]
		private List<TValue> valueData = new List<TValue>();

		// [recovered:inferred] single 2-arg call in Cpp2IL; indexer set so duplicates overwrite
		public new void Add(TKey key, TValue value)
		{
			this[key] = value;
		}

		// [recovered]
		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
			Clear();
			for (int i = 0; i < keyData.Count && i < valueData.Count; i++)
			{
				this[keyData[i]] = valueData[i];
			}
		}

		// [recovered]
		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
			keyData.Clear();
			valueData.Clear();
			foreach (KeyValuePair<TKey, TValue> item in this)
			{
				keyData.Add(item.Key);
				valueData.Add(item.Value);
			}
		}
	}
}
