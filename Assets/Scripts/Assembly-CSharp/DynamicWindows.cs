using System;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DynamicWindows : MonoBehaviour
{
	public Transform contentParent;

	public Transform overlay;

	public GameObject dynamicWindowPrefab;

	public GameObject dynamicWindowPromptPrefab;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23667A5) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2366835) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x236688D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public bool HasWindows()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2366938) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnNewSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2366985) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Transform, actually {'this' (function parameter, type DynamicWindows)}) and cannot be created as IL.");
	}

	public void NewWindow(string header, string content)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2366A91) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	public void NewWindowPrompt(string header, string content, Action A_Accept)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x235F689) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}
}
