using Cpp2IlInjected;
using UnityEngine;

public class MenuCamera : MonoBehaviour
{
	public Transform defaultTransform;

	public Transform characterSelectionTransform;

	private Transform currentTransform;

	public Camera camera;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x218285B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void GoToCharacters()
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2182888) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	public void GoToMain()
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21828A8) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21828CC) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}
