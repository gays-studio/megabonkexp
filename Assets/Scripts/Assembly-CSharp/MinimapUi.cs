using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

public class MinimapUi : MonoBehaviour
{
	public Transform border;

	public Transform[] directionLetters;

	public RawImage jammer;

	private Color jammerColor;

	private Color jammerColorClear;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x237123F) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2371776) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2371947) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private bool IsJammed()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2371D54) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void OnRotationUpdated(float y)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2371D74) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void UpdateScale(float scale)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x237167B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnSettingUpdated(string settingName, object oldValue, object newValue)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2371E3D) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}
}
