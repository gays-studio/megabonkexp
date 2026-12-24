using Assets.Scripts.Menu.Shop;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatEntry : MonoBehaviour
{
	public RawImage icon;

	public TextMeshProUGUI t_stat;

	public TextMeshProUGUI t_value;

	private EStat stat;

	public ToolTipObject toolTipObject;

	private void OnEnable()
	{
	}

	private void RefreshValues()
	{
	}

	public void Set(EStat stat)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238B874) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}
}
