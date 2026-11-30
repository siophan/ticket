using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.Utilities.Common
{
	public class UnitySerializedDictionary<TKey, TValue> : Dictionary<TKey, TValue>, ISerializationCallbackReceiver
	{
		[SerializeField]
		[HideInInspector]
		private List<TKey> keyData;

		[SerializeField]
		[HideInInspector]
		private List<TValue> valueData;

		public new void Add(TKey key, TValue value)
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
