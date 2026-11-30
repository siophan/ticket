using System;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Effects;

namespace GameScripts.Services.EffectsFactory
{
	public interface IEffectsFactory : IService, IInjectable
	{
		bool IsReady { get; }

		UniTask Initialize();

		void GetEffect(EffectId id, Action<ParticlesEffect> onComplete);
	}
}
