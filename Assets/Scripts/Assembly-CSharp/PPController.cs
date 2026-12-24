using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class PPController : MonoBehaviour
{
	private UnityEngine.Rendering.PostProcessing.Bloom bloom;

	private MotionBlur motionBlur;

	private AmbientOcclusion ao;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x218529D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2185493) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void Start()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2185576) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnSettingUpdated(string name, object oldValue, object newValue)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2185A31) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	public void SetBloom(int value)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2185904) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SetMotionBlur(int on)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2185988) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SetAO(int on)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21859B8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
