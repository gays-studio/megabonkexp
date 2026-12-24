using System;
using System.Collections.Generic;
using Cpp2IlInjected;

public static class WindowManager
{
	public static List<Window> openWindows;

	public static Window activeWindow;

	public static Action<Window> A_WindowOpened;

	public static void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B3712) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	public static void CloseAll()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B38CF) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	public static void WindowOpened(Window newWindow)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B3C11) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public static void WindowClosed(Window closedWindow)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21B3D51) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public static void RefreshCursor()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B3B3A) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	public static bool HasOpenWindow()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21B3F9B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public static int GetNumOpenWindows()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21B402B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public static void OnGUI()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B4130) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	static WindowManager()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21B42EF) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
