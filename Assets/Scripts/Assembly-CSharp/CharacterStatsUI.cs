using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

public class CharacterStatsUI : MonoBehaviour
{
	public List<StatContainer> statContainers;

	public void SetCharacter(CharacterData data)
	{
	}

	private void OnValidate()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2396491) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
