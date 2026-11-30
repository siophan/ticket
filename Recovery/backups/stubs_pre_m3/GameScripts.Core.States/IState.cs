using GameScripts.Core.Common;

namespace GameScripts.Core.States
{
	public interface IState : IInjectable
	{
		void Enter();

		void Exit();
	}
}
