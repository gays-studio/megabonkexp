using System.Collections.Generic;
using Assets.Scripts.Game.Other;
using Assets.Scripts._Data.MapsAndStages;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MapStatsInfoUi : MonoBehaviour
{
	public TextMeshProUGUI t_mapName;

	public TextMeshProUGUI t_mapRuns;

	public TextMeshProUGUI t_tier;

	public TextMeshProUGUI t_highscore;

	public TextMeshProUGUI t_fastestTime;

	public RawImage characterIconPrefab;

	public RawImage mapIcon;

	private List<RawImage> characterIcons;

	private EMap currentMap;

	private int currentTier;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23AF292) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23AF3A2) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnRunConfigChanged(RunConfig runConfig)
	{
		SetConfig(runConfig);
	}

	public void SetConfig(RunConfig runConfig)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23AF5B0) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
