using UnityEngine;

namespace EpicToonFX;

public class ETFXLightFade : MonoBehaviour
{
	public enum OnLifeEnd
	{
		DoNothing,
		Disable,
		Destroy
	}

	public float life = 0.2f;

	public OnLifeEnd onLifeEnd = OnLifeEnd.Destroy;

	private Light li;

	private float initIntensity;

	private void Start()
	{
		Light component = GetComponent<Light>();
		li = component;
		if (li != null)
		{
			float intensity = li.intensity;
			initIntensity = intensity;
		}
	}

	private void Update()
	{
		//IL_00a8: Invalid comparison between I4 and F4
		//IL_00eb: Expected Obj, but got I4
		if (!(li != null))
		{
			return;
		}
		float intensity = li.intensity;
		float deltaTime = Time.deltaTime;
		float num = deltaTime / life;
		float num2 = num * initIntensity;
		float intensity2 = intensity - num2;
		li.intensity = intensity2;
		float intensity3 = li.intensity;
		if (0f < intensity3)
		{
			return;
		}
		bool flag = onLifeEnd == OnLifeEnd.DoNothing;
		if (flag)
		{
			return;
		}
		object obj = onLifeEnd - 1;
		if (!flag)
		{
			if ((nint)obj == 1)
			{
				Object.Destroy(li);
			}
		}
		else
		{
			li.enabled = false;
		}
	}
}
