using System;
using Cpp2ILInjected;
using GameScripts.Cameras;
using GameScripts.Services.CameraService;
using GameScripts.Utilities.Extensions;
using UnityEngine;

namespace GameScripts.Services.InputService.Recognizers;

public class PointerWorldProjector
{
	private readonly PointerTracker pointer;

	private readonly ICameraService cameraService;

	public PointerWorldProjector(PointerTracker pointer, ICameraService cameraService)
	{
		this.pointer = pointer;
		this.cameraService = cameraService;
	}

	public unsafe Vector3 GetWorldPoint()
	{
		//IL_00a0: Expected VT, but got Obj
		//IL_0065: Expected VT, but got Ref
		//IL_0076: Expected native int or pointer, but got VT
		//IL_0088: Expected native int or pointer, but got VT
		if (cameraService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			CameraAgent cameraAgent = default;
			if ((object)cameraAgent != null)
			{
				Camera camera = cameraAgent.Camera;
				if (pointer != null)
				{
					object obj = default;
					Vector3 groundPlanePoint = CameraExtensions.GetGroundPlanePoint(camera, (Vector3)(&obj));
					Vector3 vector = default;
					((Vector3*)(nint)vector)->x = groundPlanePoint.x;
					((Vector3*)(nint)vector)->z = groundPlanePoint.z;
					return vector;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}

	public unsafe Vector3 GetWorldPoint(Plane plane)
	{
		//IL_00a4: Expected VT, but got Obj
		//IL_0069: Expected VT, but got Ref
		//IL_0069: Expected VT, but got Ref
		//IL_007a: Expected native int or pointer, but got VT
		//IL_008c: Expected native int or pointer, but got VT
		if (cameraService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			CameraAgent cameraAgent = default;
			if ((object)cameraAgent != null)
			{
				Camera camera = cameraAgent.Camera;
				if (pointer != null)
				{
					object obj = default;
					object obj2 = default;
					Vector3 planePoint = CameraExtensions.GetPlanePoint(camera, (Plane)(&obj), (Vector3)(&obj2));
					Vector3 vector = default;
					((Vector3*)(nint)vector)->x = planePoint.x;
					((Vector3*)(nint)vector)->z = planePoint.z;
					return vector;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}
}
