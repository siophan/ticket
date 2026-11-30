using GameScripts.Core.Common;
using GameScripts.Core.Services;
using Unity.Collections;

namespace GameScripts.Services.PaperDrapeService
{
	public interface IPaperDrapeService : IService, IInjectable
	{
		NativeArray<float> Nodes { get; }

		int ReserveSlots(int count);

		void ReleaseSlots(int firstSlot, int count);

		void WriteSlot(int slot, NativeArray<float> source, int sourceStart);

		void WriteSlot(int slot, float[] source, int sourceStart);

		void ReadSlot(int slot, float[] destination, int destinationStart);

		uint UserValueOf(int slot);
	}
}
