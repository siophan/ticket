using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

namespace GameScripts.Utilities.Extensions
{
	public static class SerializationExtensions
	{
		// [recovered]
		public static byte[] ObjectToByteArray(object obj)
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			using (MemoryStream memoryStream = new MemoryStream())
			{
				binaryFormatter.Serialize(memoryStream, obj);
				return memoryStream.ToArray();
			}
		}

		// [recovered]
		public static object ByteArrayToObject(byte[] arrBytes)
		{
			using (MemoryStream memoryStream = new MemoryStream(arrBytes))
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				return binaryFormatter.Deserialize(memoryStream);
			}
		}

		// [recovered]
		public static string ToJson(this object obj)
		{
			return JsonUtility.ToJson(obj);
		}

		// [recovered]
		public static T FromJson<T>(this string json)
		{
			return JsonUtility.FromJson<T>(json);
		}

		// [recovered:inferred] empty json or null result falls back to defaultObj
		public static T FromJson<T>(this string json, T defaultObj)
		{
			if (string.IsNullOrEmpty(json))
			{
				return defaultObj;
			}
			T result = JsonUtility.FromJson<T>(json);
			if (result == null)
			{
				return defaultObj;
			}
			return result;
		}
	}
}
