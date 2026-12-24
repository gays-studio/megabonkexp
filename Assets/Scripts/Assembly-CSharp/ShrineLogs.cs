using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.UI;
using Assets.Scripts.Utility;
using UnityEngine;

public class ShrineLogs : MonoBehaviour
{
	public GameObject prefab;

	private static List<StatModifier> backLog;

	private static List<StatModifier> shownLog;

	private bool isInitialized;

	private void Start()
	{
		isInitialized = true;
		foreach (StatModifier item in shownLog)
		{
			AddLog(item, isNew: false);
		}
	}

	public static void Reset()
	{
		backLog = new List<StatModifier>();
		shownLog = new List<StatModifier>();
	}

	public void AddLog(StatModifier statModifier, bool isNew = true)
	{
		if (!isInitialized)
		{
			shownLog.Add(statModifier);
			return;
		}
		if (isNew)
		{
			shownLog.Add(statModifier);
		}
		string text = MyColorUtility.requirementCompletedColor;
		if (statModifier.modifyType == EStatModifyType.Multiplication)
		{
			if (statModifier.modification < 1f)
			{
				text = MyColorUtility.requirementMissingColor;
			}
		}
		else if (statModifier.modification < 0f)
		{
			text = MyColorUtility.requirementMissingColor;
		}
		string s = "<color=" + text + ">" + StatUtility.GetModificationString(statModifier, addOneToMultiplication: false) + "</color> " + EnumUtility.EnumToReadable(statModifier.stat);
		GameObject gameObject = UnityEngine.Object.Instantiate(prefab, prefab.transform.parent);
		gameObject.gameObject.SetActive(true);
		gameObject.GetComponent<ShrineLogEntry>().Set(s);
		UiUtility.RebuildUi(transform);
	}

	static ShrineLogs()
	{
		backLog = new List<StatModifier>();
		shownLog = new List<StatModifier>();
	}
}
