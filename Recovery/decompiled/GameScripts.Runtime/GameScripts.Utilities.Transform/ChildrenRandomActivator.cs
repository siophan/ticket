using System;
using UnityEngine;

namespace GameScripts.Utilities.Transform;

public class ChildrenRandomActivator : MonoBehaviour
{
	public UnityEngine.Transform ActivateRandom()
	{
		//IL_013c: Expected Obj, but got I4
		UnityEngine.Transform transform = base.transform;
		if ((object)transform != null)
		{
			int childCount = transform.childCount;
			int num = UnityEngine.Random.Range(0, childCount);
			UnityEngine.Transform transform2 = base.transform;
			bool flag = (object)transform2 == null;
			int num2 = 0;
			int num3 = 0;
			if (!flag)
			{
				while (true)
				{
					int childCount2 = transform2.childCount;
					if (num2 < childCount2)
					{
						UnityEngine.Transform transform3 = base.transform;
						if ((object)transform3 == null)
						{
							break;
						}
						UnityEngine.Transform child = transform3.GetChild(num3);
						if ((object)child == null)
						{
							break;
						}
						GameObject gameObject = child.gameObject;
						if ((object)gameObject == null)
						{
							break;
						}
						object obj = num3 - num;
						bool active = obj == null;
						gameObject.SetActive(active);
						num3++;
						transform2 = base.transform;
						if ((object)transform2 == null)
						{
							break;
						}
						num2 = num3;
						continue;
					}
					UnityEngine.Transform transform4 = base.transform;
					if ((object)transform4 == null)
					{
						break;
					}
					return transform4.GetChild(num);
				}
			}
		}
		return (UnityEngine.Transform)(object)new NullReferenceException();
	}
}
