using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class GameTimer : MonoBehaviour
{
	public TextMeshProUGUI t_timerRun;

	public TextMeshProUGUI t_timerStage;

	public TextMeshProUGUI t_timerSpeedrun;

	private float fontSizeDefault;

	private bool isRed;

	private ChallengeModifierSpeedrun speedrunModifier;

	private int lastRunMinutes;

	private int lastRunSeconds;

	private int lastStageMinutes;

	private int lastStageSeconds;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2369F48) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		UpdateTimers();
	}

	private void UpdateTimers()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2369FEC) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (6)) and cannot be created as IL.");
	}

	private float GetForcedTime()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x236A64C) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void UpdateTimer(float time, TextMeshProUGUI textMesh, bool useClock, ref int lastMinutes, ref int lastSeconds, bool useSpeedrunModifier)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x236A3FA) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}
