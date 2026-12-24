using Cpp2IlInjected;
using Rewired.Data;

public class UserDataStore_FileCustom : UserDataStore_File
{
	protected override void SetInitialValues()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C1AEE) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void UpdatePath()
	{
		throw new AnalysisFailedException("No IL was generated.");
	}

	public UserDataStore_FileCustom()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21C1D7E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
