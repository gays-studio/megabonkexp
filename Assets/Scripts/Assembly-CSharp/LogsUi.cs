using System.Collections.Generic;
using Actors.Enemies;
using Assets.Scripts.UI.Menu.Windows;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class LogsUi : MonoBehaviour
{
	public RectTransform content;

	public RectTransform entryPrefab;

	private List<MyButtonLog> logEntries;

	private int page;

	private int maxPages;

	private int entriesPerPage;

	private List<EEnemy> enemies;

	public TextMeshProUGUI t_pages;

	public TextMeshProUGUI t_title;

	public TabsExplicitNavigation entryNavigation;

	private bool hasRefreshed;

	public LogsDisplayEnemy logDisplay;

	private void LateUpdate()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A3734) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnDisable()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23A3800) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void TryInit()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23A38CA) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Refresh()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23A3782) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void OpenPage(int page, bool force = false)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x23A3D2A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void FlipPage(int direction)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23A40A5) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void UpdatePageText()
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x23A401E) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	public LogsUi()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23A40E9) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
