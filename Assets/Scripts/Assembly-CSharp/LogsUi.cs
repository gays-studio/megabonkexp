using System;
using System.Collections.Generic;
using System.Linq;
using Actors.Enemies;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Menu.Windows;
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
		if (!hasRefreshed)
		{
			hasRefreshed = true;
			Refresh();
		}
	}

	private void OnDisable()
	{
		hasRefreshed = false;
	}

	private void TryInit()
	{
		UiUtility.RebuildUi(base.transform);
		if (logEntries.Count <= 0)
		{
			logEntries.Add(entryPrefab.GetComponent<MyButtonLog>());
			logEntries[0].StopHover();
		}
		entriesPerPage = Mathf.FloorToInt(content.rect.height / entryPrefab.rect.height);
		for (int i = 0; i < entriesPerPage - 1; i++)
		{
			if (i >= logEntries.Count - 1)
			{
				MyButtonLog component = UnityEngine.Object.Instantiate(entryPrefab, content).GetComponent<MyButtonLog>();
				logEntries.Add(component);
			}
		}
		enemies = Enum.GetValues(typeof(EEnemy)).Cast<EEnemy>().ToList();
		maxPages = Mathf.CeilToInt((float)enemies.Count / (float)entriesPerPage);
		t_title.text = $"Monster log [{LogUtility.GetNumUnlockedEntries()}/{LogUtility.GetNumMaxEntries()}]";
	}

	private void Refresh()
	{
		TryInit();
		OpenPage(0, force: true);
		ButtonManager.SetFirstButton(logEntries[0]);
		logDisplay.SetEnemy(logEntries[0].eEnemy);
	}

	private void OpenPage(int page, bool force = false)
	{
		if (this.page != page || force)
		{
			if (page < 0)
			{
				page = maxPages - 1;
			}
			if (page >= maxPages)
			{
				page = 0;
			}
			this.page = page;
			int num = page * entriesPerPage;
			for (int i = 0; i < entriesPerPage; i++)
			{
				int num2 = num + i;
				if (num2 >= enemies.Count)
				{
					logEntries[i].gameObject.SetActive(false);
					continue;
				}
				logEntries[i].gameObject.SetActive(true);
				logEntries[i].SetEnemy(enemies[num2], num2);
			}
			UpdatePageText();
			entryNavigation.Refresh();
		}
	}

	public void FlipPage(int direction)
	{
		OpenPage(page + direction);
	}

	private void UpdatePageText()
	{
		t_pages.text = $"{page + 1}/{maxPages}";
	}

	public LogsUi()
	{
		logEntries = new List<MyButtonLog>();
		page = -1;
		maxPages = 99;
	}
}
