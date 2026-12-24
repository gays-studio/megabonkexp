using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

public class GoldFilterUI : MonoBehaviour
{
	public CanvasGroup canvas;

	public RawImage goldenUi;

	public Transform lines1;

	public Transform lines2;

	private float timeLeft;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x236A7F2) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x236A902) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnPickup(Pickup pickup)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x236A9B4) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x236AA6A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
