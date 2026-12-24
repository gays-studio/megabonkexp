using System;
using Cpp2IlInjected;

public class DebugCommand : DebugCommandBase
{
	private Action command;

	public DebugCommand(string id, string description, string format, Type commandType, Action command) : base(id, description, format, commandType)
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2362398) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	public void Invoke()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23623C8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
public class DebugCommand<T> : DebugCommandBase
{
	private Action<T> command;

	public DebugCommand(string id, string description, string format, Type commandType, Action<T> command) : base(id, description, format, commandType)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x3028BCD) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (4)) and cannot be created as IL.");
	}

	public void Invoke(T value)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x3028BF8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
