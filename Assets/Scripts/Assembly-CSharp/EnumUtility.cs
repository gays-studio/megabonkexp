using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Menu.Shop;
using Cpp2IlInjected;

public static class EnumUtility
{
	public static string EnumToReadable(string s)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B936A) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (3)) and cannot be created as IL.");
	}

	public static string EnumToReadable(EStat eStat)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B9372) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public static bool HasFlagsAny(this EEnemyFlag value, EEnemyFlag flags)
	{
		throw new AnalysisFailedException("An action of type NotEqualRegisterSetAction at (0x21B9382) is corrupt (Missing a comparison argument) and cannot be created as IL.");
	}

	public static bool HasFlagsAll(this EEnemyFlag value, EEnemyFlag flags)
	{
		throw new AnalysisFailedException("An action of type EqualRegisterSetAction at (0x21B9394) is corrupt (Missing a comparison argument) and cannot be created as IL.");
	}
}
