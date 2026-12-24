using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;

public class CharacterSpin : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	private float totalSpin;

	private Vector2 lastPosition;

	private bool mouseSpinning;

	public Transform playerRenderer;

	private float maxSpin;

	private float controllerSpin;

	private void OnEnable()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2396160) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x239619A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23963E1) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2396400) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void AddSpin(float spin)
	{
	}
}
