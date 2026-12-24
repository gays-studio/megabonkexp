using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class ScoreUiPrefab : MonoBehaviour
{
	public TextMeshProUGUI t_score;

	public TextMeshProUGUI t_desc;

	private float desiredScale;

	private float startFadeTime;

	private float fadeTime;

	public float bounceSpeed;

	public float scaleSpeed;

	private float scaleMultiplier;

	private bool moveDesc;

	private bool isActive;

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2373461) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void SetScore(string description, string header, float sizeMultiplier)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23736D3) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void StartFade()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2373991) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void ShowDesc()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23739A1) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void DisableObject()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23739E6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public ScoreUiPrefab()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2373A1B) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
