using System.Collections.Generic;
using Actors.Enemies;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LogsDisplayEnemy : MonoBehaviour
{
	public TextMeshProUGUI t_enemyName;

	public TextMeshProUGUI t_enemyDescription;

	public TextMeshProUGUI t_enemyStats;

	public TextMeshProUGUI t_enemyMaps;

	public TextMeshProUGUI t_killsCounter;

	public TextMeshProUGUI t_challengeCounter;

	public TextMeshProUGUI t_reward;

	public RawImage enemyRenderer;

	public RawImage barProgress;

	public RawImage i_rewardCoin;

	public List<RawImage> challengeProgress;

	public Color dotColorIncomplete;

	public Color dotColorComplete;

	public Material rainbow;

	public Texture unknownTexture;

	public Texture renderTexture;

	private EEnemy eEnemy;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23A2D0A) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23A2EBA) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnClaimedReward()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23A2FF6) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public void SetEnemy(EEnemy eEnemy)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23A3108) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}
}
