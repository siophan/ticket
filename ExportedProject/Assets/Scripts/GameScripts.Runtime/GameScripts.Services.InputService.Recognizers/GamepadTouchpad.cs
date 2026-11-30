using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.DualShock;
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

			public readonly IntegerControl[] Contacts = new IntegerControl[FingerCount];

			public readonly IntegerControl[] Across = new IntegerControl[FingerCount];

			public readonly IntegerControl[] Down = new IntegerControl[FingerCount];

			// [recovered]
			public ReportControls(InputDevice reader, string report)
			{
				SampleCount = (IntegerControl)reader[report + "SampleCount"];
				for (int i = 0; i < FingerCount; i++)
				{
					Contacts[i] = (IntegerControl)reader[report + "Contacts" + i.ToString()];
					Across[i] = (IntegerControl)reader[report + "Across" + i.ToString()];
					Down[i] = (IntegerControl)reader[report + "Down" + i.ToString()];
				}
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

		// [recovered] 4th char not shown by Cpp2IL; 'D4VS' = DualShock4HIDInputReport.Format (DualShock4 Virtual State).
		private static readonly FourCC ReportFormat = new FourCC('D', '4', 'V', 'S');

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

		// [recovered] registers a reader layout over the DualShock4 virtual state, makes a throw-away device
		// from it to resolve the controls, then listens to raw events.
		public GamepadTouchpad()
		{
			InputSystem.RegisterLayoutBuilder(BuildReportLayout, ReportLayout);
			InputDevice reader = InputSystem.AddDevice(ReportLayout);
			InputSystem.RemoveDevice(reader);
			usbReport = new ReportControls(reader, "usbReport");
			bluetoothReport = new ReportControls(reader, "bluetoothReport");
			bluetoothOnlyByte = (IntegerControl)reader["bluetoothOnlyByte"];
			InputSystem.onEvent += ReadReport;
			InputSystem.onDeviceChange += ForgetFingerOfLostPad;
		}

		// [recovered]
		public void Dispose()
		{
			InputSystem.onEvent -= ReadReport;
			InputSystem.onDeviceChange -= ForgetFingerOfLostPad;
			InputSystem.RemoveLayout(ReportLayout);
		}

		// [recovered]
		public void Update()
		{
			IsTouched = isFingerDown;
			WasTouchedThisFrame = hasTouchStarted;
			Delta = movement;
			hasTouchStarted = false;
			movement = Vector2.zero;
		}

		// [recovered]
		private static InputControlLayout BuildReportLayout()
		{
			InputControlLayout.Builder builder = new InputControlLayout.Builder().WithName(ReportLayout).WithFormat(ReportFormat);
			AddReportControls(builder, "usbReport", UsbSampleCountOffset);
			AddReportControls(builder, "bluetoothReport", BluetoothSampleCountOffset);
			AddByte(builder, "bluetoothOnlyByte", BluetoothOnlyOffset);
			return builder.Build();
		}

		// [recovered]
		private static void AddReportControls(InputControlLayout.Builder builder, string report, uint sampleCountOffset)
		{
			AddByte(builder, report + "SampleCount", sampleCountOffset);
			for (uint i = 0u; i < FingerCount; i++)
			{
				uint fingerOffset = sampleCountOffset + i * BytesPerFinger;
				AddByte(builder, report + "Contacts" + i.ToString(), fingerOffset + BytesFromSampleCountToFinger);
				AddAxis(builder, report + "Across" + i.ToString(), fingerOffset + BytesFromSampleCountToFinger + 1u, 0u);
				AddAxis(builder, report + "Down" + i.ToString(), fingerOffset + BytesFromSampleCountToFinger + 2u, 4u);
			}
		}

		// [recovered]
		private static void AddByte(InputControlLayout.Builder builder, string name, uint byteOffset)
		{
			builder.AddControl(name).WithLayout("Integer").WithFormat(InputStateBlock.FormatByte).WithByteOffset(byteOffset);
		}

		// [recovered]
		private static void AddAxis(InputControlLayout.Builder builder, string name, uint byteOffset, uint bitOffset)
		{
			builder.AddControl(name).WithLayout("Integer").WithFormat(InputStateBlock.FormatBit).WithByteOffset(byteOffset)
				.WithBitOffset(bitOffset)
				.WithSizeInBits(BitsPerAxis);
		}

		// [recovered]
		private void ReadReport(InputEventPtr eventPtr, InputDevice pad)
		{
			if (!(pad is DualShockGamepad) || !pad.enabled || !eventPtr.IsA<StateEvent>() || (isFingerDown && pad != touchedPad))
			{
				return;
			}
			ReportControls report = bluetoothOnlyByte.ReadValueFromEvent(eventPtr, out int _) ? bluetoothReport : usbReport;
			if (!report.SampleCount.ReadValueFromEvent(eventPtr, out int sampleCount))
			{
				return;
			}
			if (isFingerDown && TryFindFinger(eventPtr, report, fingerId, out Vector2 position))
			{
				movement += (position - fingerPosition) / TouchpadWidth;
				fingerPosition = position;
				return;
			}
			bool found = sampleCount >= 1 && sampleCount <= MaxSampleCount && TryFindAnyFinger(eventPtr, report, out fingerId, out fingerPosition);
			isFingerDown = found;
			if (found)
			{
				touchedPad = pad;
				hasTouchStarted = true;
			}
		}

		// [recovered]
		private static bool TryFindFinger(InputEventPtr eventPtr, ReportControls report, int id, out Vector2 position)
		{
			for (int i = 0; i < FingerCount; i++)
			{
				if (TryReadFinger(eventPtr, report, i, out int fingerId, out position) && fingerId == id)
				{
					return true;
				}
			}
			position = default;
			return false;
		}

		// [recovered]
		private static bool TryFindAnyFinger(InputEventPtr eventPtr, ReportControls report, out int id, out Vector2 position)
		{
			for (int i = 0; i < FingerCount; i++)
			{
				if (TryReadFinger(eventPtr, report, i, out id, out position))
				{
					return true;
				}
			}
			id = 0;
			position = default;
			return false;
		}

		// [recovered]
		private static bool TryReadFinger(InputEventPtr eventPtr, ReportControls report, int finger, out int id, out Vector2 position)
		{
			id = 0;
			position = default;
			if (!report.Contacts[finger].ReadValueFromEvent(eventPtr, out int contact) || (contact & LiftedBit) != 0)
			{
				return false;
			}
			if (!report.Across[finger].ReadValueFromEvent(eventPtr, out int across))
			{
				return false;
			}
			if (!report.Down[finger].ReadValueFromEvent(eventPtr, out int down))
			{
				return false;
			}
			id = contact & ~LiftedBit;
			position = new Vector2(across, down);
			return true;
		}

		// [recovered:inferred] switch is an unresolved jump table over Removed..HardReset; cases chosen as the
		// ones that lose the pad / its state.
		private void ForgetFingerOfLostPad(InputDevice device, InputDeviceChange change)
		{
			if (device != touchedPad)
			{
				return;
			}
			switch (change)
			{
			case InputDeviceChange.Removed:
			case InputDeviceChange.Disconnected:
			case InputDeviceChange.Disabled:
			case InputDeviceChange.SoftReset:
			case InputDeviceChange.HardReset:
				isFingerDown = false;
				touchedPad = null;
				break;
			}
		}
	}
}
