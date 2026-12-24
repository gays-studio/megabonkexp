using Cpp2IlInjected;
using UnityEngine;

public class FlipAnimationFox : MonoBehaviour
{
	public Animator animator;

	private bool isJumping;

	public Transform flipTransform;

	private float lastAnimationTime;

	private int jumpCount;

	public GameObject[] defaultHandhelds;

	public GameObject[] flippedHandhelds;

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2188452) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnJumpAnimationStart()
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21885CB) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	private void OnJumpAnimationFinishOrInterrupted()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x218868A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void FlipHandhelds(bool flip)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21886DF) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
