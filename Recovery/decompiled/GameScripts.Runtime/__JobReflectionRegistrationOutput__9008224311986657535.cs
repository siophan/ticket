using GameScripts.PaperDrape;
using GameScripts.TicketPiles;
using Unity.Jobs;
using UnityEngine.Jobs;

internal class __JobReflectionRegistrationOutput__9008224311986657535
{
	public static void CreateJobReflectionData()
	{
		IJobParallelForTransformExtensions.EarlyJobInit<TicketPileCore.SlideModelsJob>();
		IJobParallelForExtensions.EarlyJobInit<PaperDrapeRaysJob>();
		IJobParallelForExtensions.EarlyJobInit<PaperDrapeSupportsJob>();
		IJobParallelForExtensions.EarlyJobInit<PaperDrapeGapsJob>();
		IJobParallelForExtensions.EarlyJobInit<PaperDrapeOverlapsJob>();
		IJobParallelForExtensions.EarlyJobInit<PaperDrapeSolveJob>();
	}

	public static void EarlyInit()
	{
		CreateJobReflectionData();
	}
}
