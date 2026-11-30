using System;
using System.Collections.Generic;
using Cpp2ILInjected;

namespace GameScripts.Effects;

public class ParticlesEffectPool
{
	private readonly Queue<ParticlesEffect> pool;

	public unsafe bool TryGet(out ParticlesEffect effect)
	{
		//IL_00a7: Expected I, but got Obj
		//IL_00b0: Expected Obj, but got I4
		//IL_0109: Expected I, but got Obj
		//IL_0112: Expected Obj, but got I4
		//IL_0164: Expected I, but got Obj
		//IL_017a: Expected I, but got Obj
		//IL_0183: Expected Obj, but got I4
		//IL_0188: Expected I, but got Obj
		//IL_0133: Expected I, but got Obj
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Expected Obj, but got Unknown
		Queue<System.__Canon> queue = (Queue<System.__Canon>)(object)pool;
		if (pool != null)
		{
			if (queue._size <= 0)
			{
				ref ParticlesEffect reference = ref *(ParticlesEffect*)null;
				return false;
			}
			if (pool != null)
			{
				System.__Canon _Canon = ((Queue<System.__Canon>)(object)pool).Dequeue();
				ref ParticlesEffect reference = ref *(ParticlesEffect*)_Canon;
				Action<ParticlesEffect> action = AddBack;
				bool flag = (object)effect == null;
				nint num = (nint)action;
				object obj = 0;
				nint num2 = 0;
				if (!flag)
				{
					effect.OnParticleSystemStoppedEvent -= action;
					ParticlesEffect particlesEffect = effect;
					Action<ParticlesEffect> action2 = AddBack;
					bool flag2 = (object)effect == null;
					num = (nint)action;
					obj = 0;
					num2 = 0;
					if (!flag2)
					{
						Delegate obj2 = particlesEffect.OnParticleSystemStoppedEvent;
						Action<ParticlesEffect> action3 = default;
						while (true)
						{
							Delegate obj3 = Delegate.Combine(obj2, action2);
							Action<ParticlesEffect> onParticleSystemStoppedEvent;
							if ((object)obj3 == null)
							{
								nint num3 = (nint)action2;
								onParticleSystemStoppedEvent = null;
							}
							else
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
								bool flag3 = action3 == null;
								nint num3 = (nint)typeof(Action<ParticlesEffect>);
								onParticleSystemStoppedEvent = action3;
								num = (nint)typeof(Action<ParticlesEffect>);
								obj = 0;
								num2 = unchecked((nint)null);
								ParticlesEffectPool particlesEffectPool = (ParticlesEffectPool)(object)obj3;
								if (flag3)
								{
									break;
								}
							}
							bool flag4 = (object)obj2 == particlesEffect.OnParticleSystemStoppedEvent;
							Delegate obj4;
							if ((object)obj2 == particlesEffect.OnParticleSystemStoppedEvent)
							{
								particlesEffect.OnParticleSystemStoppedEvent = onParticleSystemStoppedEvent;
								obj4 = obj2;
							}
							else
							{
								obj4 = particlesEffect.OnParticleSystemStoppedEvent;
							}
							object obj5 = effect + 48;
							if (!flag4)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
								obj2 = obj4;
								continue;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
							return true;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
						bool result = default;
						return result;
					}
				}
			}
		}
		throw new NullReferenceException();
	}

	public bool Add(ParticlesEffect effect)
	{
		//IL_006e: Expected I4, but got Obj
		if (pool != null)
		{
			if (((Queue<System.__Canon>)(object)pool).Contains((System.__Canon)(object)effect))
			{
				return false;
			}
			if (pool != null)
			{
				((Queue<System.__Canon>)(object)pool).Enqueue((System.__Canon)(object)effect);
				return true;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private void AddBack(ParticlesEffect effect)
	{
		((Queue<System.__Canon>)(object)pool).Enqueue((System.__Canon)(object)effect);
		Action<ParticlesEffect> value = AddBack;
		effect.OnParticleSystemStoppedEvent -= value;
	}

	public ParticlesEffectPool()
	{
		Queue<ParticlesEffect> queue = new Queue<ParticlesEffect>();
		pool = queue;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}
}
