using Cpp2IlInjected;
using UnityEngine;

public class BackEscape : MonoBehaviour
{
	public new bool enabled;

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238E99A) is corrupt (Mismatched instance parameter. Expecting an instance of KeyListener, actually {'this' (function parameter, type BackEscape)}) and cannot be created as IL.");
	}

	public BackEscape()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x238EA40) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
