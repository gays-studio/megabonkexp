using Cpp2IlInjected;
using UnityEngine;

public class ExplorerUtility : MonoBehaviour
{
	public static void OpenInFileExplorer(string filePath)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B93A6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private static string NormalizeFilePath(string filePath)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B94C8) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public static void OpenFileInExplorerNew(string filePath)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B95EE) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (3)) and cannot be created as IL.");
	}

	public static bool IsWindows()
	{
		return 0 != 0;
	}

	public static bool IsOSX()
	{
		return 0 != 0;
	}

	public static bool IsLinux()
	{
		return true;
	}
}
