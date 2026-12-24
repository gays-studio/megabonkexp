using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

public class UpdatableData : ScriptableObject
{
	[CompilerGenerated]
	private Action m_OnValuesUpdated;

	public bool autoUpdate;

	public event Action OnValuesUpdated
	{
		[CompilerGenerated]
		add
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x234CA9F) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}
		[CompilerGenerated]
		remove
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x234CB2F) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}
	}
}
