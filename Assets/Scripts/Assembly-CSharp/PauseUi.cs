using Assets.Scripts.Utility;
using Cpp2IlInjected;
using UnityEngine;

public class PauseUi : MonoBehaviour
{
	public GameObject main;

	public GameObject options;

	public GameObject map;

	private GameObject current;

	public Window mainWindow;

	public Window mapWindow;

	public UpgradeInventoryUI inventory;

	private bool wasGamePaused;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23860D4) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2386124) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void Pause()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2386014) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void Resume()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2386393) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public bool CanPause()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23862EF) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void Exit()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2386462) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	public void GoToMain()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23860E4) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public void GoToOptions()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2386604) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public void GoToMap()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2386274) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void GoToWindow(GameObject window)
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x23865A3) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	public void Restart()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23866B6) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	public void Toggle()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23867BB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnDisable()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2386824) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnEnable()
	{
		MyTime.Pause();
	}

	public bool IsPaused()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2386253) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}
