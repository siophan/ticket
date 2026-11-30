using System;

namespace GameScripts.Core.Common
{
	[AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = false)]
	public class InjectAttribute : Attribute
	{
	}
}
