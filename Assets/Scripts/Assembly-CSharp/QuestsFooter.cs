using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestsFooter : MonoBehaviour
{
	public UnlockContainer achievementContainer;

	public TextMeshProUGUI t_description;

	public TextMeshProUGUI t_unlock;

	public TextMeshProUGUI t_reward;

	public GameObject checkMark;

	public RawImage i_progressBar;

	public TextMeshProUGUI t_progress;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x23B1CC3) is corrupt (FieldRead is null) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23B1EB1) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void SetEmpty()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23B1D9E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnAchievementHover(MyButtonQuest questButton)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23B1FD2) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
