using UnityEngine;

namespace GameScripts.UI.Common
{
	public class SafeArea : MonoBehaviour
	{
		public enum SimDevice
		{
			None,
			iPhoneX,
			iPhoneXsMax,
			Pixel3XL_LSL,
			Pixel3XL_LSR
		}

		public static SimDevice Sim;

		private Rect[] NSA_iPhoneX = new Rect[2]
		{
			new Rect(0f, 102f / 2436f, 1f, 2202f / 2436f),
			new Rect(132f / 2436f, 63f / 1125f, 2172f / 2436f, 1062f / 1125f)
		};

		private Rect[] NSA_iPhoneXsMax = new Rect[2]
		{
			new Rect(0f, 102f / 2688f, 1f, 2454f / 2688f),
			new Rect(132f / 2688f, 63f / 1242f, 2424f / 2688f, 1179f / 1242f)
		};

		private Rect[] NSA_Pixel3XL_LSL = new Rect[2]
		{
			new Rect(0f, 0f, 1f, 2789f / 2960f),
			new Rect(0f, 0f, 2789f / 2960f, 1f)
		};

		private Rect[] NSA_Pixel3XL_LSR = new Rect[2]
		{
			new Rect(0f, 0f, 1f, 2789f / 2960f),
			new Rect(171f / 2960f, 0f, 2789f / 2960f, 1f)
		};

		private RectTransform Panel;

		private Rect LastSafeArea = new Rect(0f, 0f, 0f, 0f);

		private Vector2Int LastScreenSize = new Vector2Int(0, 0);

		private ScreenOrientation LastOrientation = ScreenOrientation.AutoRotation;

		[SerializeField]
		private bool ConformX = true;

		[SerializeField]
		private bool ConformY = true;

		[SerializeField]
		private bool Logging;

		private void Awake() // [recovered]
		{
			Panel = GetComponent<RectTransform>();
			if (Panel == null)
			{
				Debug.LogError("Cannot apply safe area - no RectTransform found on " + name);
				Destroy(gameObject);
			}
			Refresh();
		}

		private void Update() // [recovered]
		{
			Refresh();
		}

		private void Refresh() // [recovered]
		{
			Rect safeArea = GetSafeArea();
			if (safeArea != LastSafeArea || Screen.width != LastScreenSize.x || Screen.height != LastScreenSize.y || Screen.orientation != LastOrientation)
			{
				LastScreenSize.x = Screen.width;
				LastScreenSize.y = Screen.height;
				LastOrientation = Screen.orientation;
				ApplySafeArea(safeArea);
			}
		}

		private Rect GetSafeArea() // [recovered] (Crystal SafeArea; constants verified from binary)
		{
			Rect safeArea = Screen.safeArea;
			if (Application.isEditor && Sim != SimDevice.None)
			{
				Rect nsa = new Rect(0f, 0f, Screen.width, Screen.height);
				switch (Sim)
				{
					case SimDevice.iPhoneX:
						nsa = Screen.height > Screen.width ? NSA_iPhoneX[0] : NSA_iPhoneX[1];
						break;
					case SimDevice.iPhoneXsMax:
						nsa = Screen.height > Screen.width ? NSA_iPhoneXsMax[0] : NSA_iPhoneXsMax[1];
						break;
					case SimDevice.Pixel3XL_LSL:
						nsa = Screen.height > Screen.width ? NSA_Pixel3XL_LSL[0] : NSA_Pixel3XL_LSL[1];
						break;
					case SimDevice.Pixel3XL_LSR:
						nsa = Screen.height > Screen.width ? NSA_Pixel3XL_LSR[0] : NSA_Pixel3XL_LSR[1];
						break;
				}
				safeArea = new Rect(Screen.width * nsa.x, Screen.height * nsa.y, Screen.width * nsa.width, Screen.height * nsa.height);
			}
			return safeArea;
		}

		private void ApplySafeArea(Rect r) // [recovered]
		{
			LastSafeArea = r;
			if (!ConformX)
			{
				r.x = 0f;
				r.width = Screen.width;
			}
			if (!ConformY)
			{
				r.y = 0f;
				r.height = Screen.height;
			}
			if (Screen.width > 0 && Screen.height > 0)
			{
				Vector2 anchorMin = r.position;
				Vector2 anchorMax = r.position + r.size;
				anchorMin.x /= Screen.width;
				anchorMin.y /= Screen.height;
				anchorMax.x /= Screen.width;
				anchorMax.y /= Screen.height;
				if (anchorMin.x >= 0f && anchorMin.y >= 0f && anchorMax.x >= 0f && anchorMax.y >= 0f)
				{
					Panel.anchorMin = anchorMin;
					Panel.anchorMax = anchorMax;
				}
			}
			if (Logging)
			{
				Debug.LogFormat("New safe area applied to {0}: x={1}, y={2}, w={3}, h={4} on full extents w={5}, h={6}", name, r.x, r.y, r.width, r.height, Screen.width, Screen.height);
			}
		}
	}
}
