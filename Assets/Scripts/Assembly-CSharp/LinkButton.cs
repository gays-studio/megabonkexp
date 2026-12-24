using Cpp2IlInjected;
using UnityEngine;

public class LinkButton : MonoBehaviour
{
	public void Discord()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B32B7) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public void Youtube()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B3338) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}
}
