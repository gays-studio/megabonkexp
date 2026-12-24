using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CommandSuggestion : MonoBehaviour
{
	public TextMeshProUGUI textMesh;

	public RawImage selected;

	public void SetCommand(DebugCommandBase command)
	{
		string text = FindSettingValue(command);
		textMesh.text = command.commandId + " " + text;
		selected.gameObject.SetActive(false);
	}

	public void Select(bool t)
	{
		selected.gameObject.SetActive(t);
	}

	private string FindSettingValue(DebugCommandBase command)
	{
		return "";
	}
}
