using System.Diagnostics;
using System.IO;
using UnityEngine;

public class ExplorerUtility : MonoBehaviour
{
	public static void OpenInFileExplorer(string filePath)
	{
		if (!string.IsNullOrEmpty(filePath))
		{
			OpenFileInExplorerNew(NormalizeFilePath(filePath));
		}
	}

	private static string NormalizeFilePath(string filePath)
	{
		if (string.IsNullOrWhiteSpace(filePath))
		{
			return filePath;
		}
		return filePath.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
	}

	public static void OpenFileInExplorerNew(string filePath)
	{
		string fileName = "explorer.exe";
		string arguments = "/select,\"" + filePath + "\"";
		Process process = new Process();
		process.StartInfo = new ProcessStartInfo
		{
			FileName = fileName,
			Arguments = arguments,
			UseShellExecute = true
		};
		process.EnableRaisingEvents = true;
		process.Exited += delegate
		{
			UnityEngine.Debug.Log("Explorer closed");
		};
		process.Start();
	}

	public static bool IsWindows()
	{
		return false;
	}

	public static bool IsOSX()
	{
		return false;
	}

	public static bool IsLinux()
	{
		return true;
	}
}
