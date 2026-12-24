using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RunConfigUi : MonoBehaviour
{
	public TextMeshProUGUI t_mapName;

	public TextMeshProUGUI t_mapTier;

	public TextMeshProUGUI t_silverMultiplier;

	public TextMeshProUGUI t_challengeName;

	public TextMeshProUGUI t_challengeDescription;

	public Image mapOutline;

	public GameObject challenge;

	public GameObject challengeFailedOverlay;

	private void OnEnable()
	{
	}

	private void Start()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2386AED) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Refresh()
	{
	}
}
