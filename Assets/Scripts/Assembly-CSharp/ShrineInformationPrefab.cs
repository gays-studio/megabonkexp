using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class ShrineInformationPrefab : MonoBehaviour
{
	public TextMeshProUGUI t_name;

	public TextMeshProUGUI t_values;

	private string debugName;

	private InteractablesStatus.InteractableStatusContainer container;

	public void Set(InteractablesStatus.InteractableStatusContainer container, string name)
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x236494E) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	public void Refresh()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23649AA) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void SetValue(int current, int max)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2364C4D) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (3)) and cannot be created as IL.");
	}

	public bool CanShow()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2364B21) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}
