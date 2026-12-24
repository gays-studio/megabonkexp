using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

public class LowHpUi : MonoBehaviour
{
	public RawImage vignette;

	private Color vignetteColor;

	private float maxOpacity;

	private void Awake()
	{
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x236F8B1) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public LowHpUi()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x236F900) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
