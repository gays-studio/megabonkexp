using Cpp2IlInjected;

public class MyButtonSettingLanguage : MyButton
{
	public override void StartHover()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2391AE0) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public override void StopHover()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2391B20) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	protected override void OnClick()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2391B60) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public MyButtonSettingLanguage()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2391B90) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
