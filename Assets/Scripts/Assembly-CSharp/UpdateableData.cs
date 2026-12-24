using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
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
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x234CBBF) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}
		[CompilerGenerated]
		remove
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x234CC4F) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}
	}
}
