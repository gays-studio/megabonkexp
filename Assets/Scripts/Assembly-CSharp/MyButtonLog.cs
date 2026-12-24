using System;
using Actors.Enemies;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MyButtonLog : MyButton
{
	public TextMeshProUGUI t_enemyName;

	public EEnemy eEnemy;

	public static Action<EEnemy> A_EnemySelected;

	public static Action A_ClaimedReward;

	public GameObject claimAlert;

	public GameObject greenLoggedIcon;

	public MaskableGraphic background;

	public Color defaultColor;

	public Color hoverColor;

	public override void StartHover()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23A41B0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public override void StopHover()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A41CB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SetEnemy(EEnemy enemy, int enemyIndex)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23A3EFC) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public void Claim()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23A4274) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	protected override void OnClick()
	{
		Claim();
	}
}
