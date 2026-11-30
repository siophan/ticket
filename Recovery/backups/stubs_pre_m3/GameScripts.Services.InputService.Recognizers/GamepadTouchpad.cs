using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.Utilities;

namespace GameScripts.Services.InputService.Recognizers
{
	public class GamepadTouchpad : IDisposable
	{
		private class ReportControls
		{
			public readonly IntegerControl SampleCount;

			public readonly IntegerControl[] Contacts;

			public readonly IntegerControl[] Across;

			public readonly IntegerControl[] Down;

			public ReportControls(InputDevice reader, string report)
			{
			}
		}

		private const string ReportLayout = "DualShock4TouchReport";

		private const uint UsbSampleCountOffset = 33u;

		private const uint BluetoothSampleCountOffset = 35u;

		private const uint BluetoothOnlyOffset = 77u;

		private const uint BytesFromSampleCountToFinger = 2u;

		private const uint BytesPerFinger = 4u;

		private const uint BitsPerAxis = 12u;

		private const int MaxSampleCount = 4;

		private const int FingerCount = 2;

		private const int LiftedBit = 128;

		private const float TouchpadWidth = 1920f;

		private static readonly FourCC ReportFormat;

		private readonly ReportControls usbReport;

		private readonly ReportControls bluetoothReport;

		private readonly IntegerControl bluetoothOnlyByte;

		private InputDevice touchedPad;

		private Vector2 fingerPosition;

		private Vector2 movement;

		private int fingerId;

		private bool isFingerDown;

		private bool hasTouchStarted;

		public bool IsTouched { get; private set; }

		public bool WasTouchedThisFrame { get; private set; }

		public Vector2 Delta { get; private set; }

		public void Dispose()
		{
		}

		public void Update()
		{
		}

		private static InputControlLayout BuildReportLayout()
		{
			return null;
		}

		private static void AddReportControls(InputControlLayout.Builder builder, string report, uint sampleCountOffset)
		{
		}

		private static void AddByte(InputControlLayout.Builder builder, string name, uint byteOffset)
		{
		}

		private static void AddAxis(InputControlLayout.Builder builder, string name, uint byteOffset, uint bitOffset)
		{
		}

		private void ReadReport(InputEventPtr eventPtr, InputDevice pad)
		{
		}

		private static bool TryFindFinger(InputEventPtr eventPtr, ReportControls report, int id, out Vector2 position)
		{
			position = default;
			return false;
		}

		private static bool TryFindAnyFinger(InputEventPtr eventPtr, ReportControls report, out int id, out Vector2 position)
		{
			id = default;
			position = default;
			return false;
		}

		private static bool TryReadFinger(InputEventPtr eventPtr, ReportControls report, int finger, out int id, out Vector2 position)
		{
			id = default;
			position = default;
			return false;
		}

		private void ForgetFingerOfLostPad(InputDevice device, InputDeviceChange change)
		{
		}
	}
}
