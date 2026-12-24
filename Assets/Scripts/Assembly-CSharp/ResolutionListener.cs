using System;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class ResolutionListener : MonoBehaviour
{
	private float timeout;

	public TextMeshProUGUI timerText;

	private Action<int> revertAction;

	private Action<int> acceptAction;

	private int oldValue;

	private int newValue;

	public GameObject content;

	public static ResolutionListener Instance;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x219B4E7) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void NewResolution(int newResolution, int oldResolution, Action<int> revert, Action<int> accept)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2197D52) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x219B5A2) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type ResolutionListener)}) and cannot be created as IL.");
	}

	public void Response(bool r)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x219B6D7) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private bool IsActive()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x219B558) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
