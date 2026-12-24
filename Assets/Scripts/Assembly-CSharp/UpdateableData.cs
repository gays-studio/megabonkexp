using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

public class UpdateableData : ScriptableObject
{
	[CompilerGenerated]
	private Action m_OnValuesUpdate;

	public bool autoUpdate;

	public event Action OnValuesUpdate
	{
		[CompilerGenerated]
		add
		{
			Action action = m_OnValuesUpdate;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref m_OnValuesUpdate, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = m_OnValuesUpdate;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref m_OnValuesUpdate, value2, action2);
			}
			while ((object)action != action2);
		}
	}
}
