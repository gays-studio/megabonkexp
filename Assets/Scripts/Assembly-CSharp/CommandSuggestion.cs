using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CommandSuggestion : MonoBehaviour
{
	public TextMeshProUGUI textMesh;

	public RawImage selected;

	public void SetCommand(DebugCommandBase command)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2362140) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void Select(bool t)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2362228) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private string FindSettingValue(DebugCommandBase command)
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2362218) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.Il2CppString) and cannot be created as IL.");
	}
}
