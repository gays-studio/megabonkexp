using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

public class DebugCommandBase
{
	public Type commandType;

	public string commandId
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2362264) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2362274) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}
	}

	public string commandDescription
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2362284) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2362294) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}
	}

	public string commandFormat
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x23622A4) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x23622B4) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}
	}

	public DebugCommandBase(string id, string description, string format, Type commandType)
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2362313) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}
}
