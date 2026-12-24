using System;
using Cpp2IlInjected;

public class ConsistentRandom : Random
{
	private const int MBIG = 2147483647;

	private const int MSEED = 161803398;

	private const int MZ = 0;

	private int inext;

	private int inextp;

	private int[] SeedArray;

	public ConsistentRandom()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x234B9D6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public ConsistentRandom(int seed)
	{
		throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x23472C0) is corrupt (Missing created local or type of array) and cannot be created as IL.");
	}

	protected override double Sample()
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x234B9F7) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	private int InternalSample()
	{
		throw new AnalysisFailedException("An action of type ConditionalMoveAction at (0x234BA8B) is corrupt (Local il2cppMethodInfo is a function parameter but is missing its parameter definition) and cannot be created as IL.");
	}

	public override int Next()
	{
		throw new AnalysisFailedException("An action of type ConditionalMoveAction at (0x234BB0B) is corrupt (Local il2cppMethodInfo is a function parameter but is missing its parameter definition) and cannot be created as IL.");
	}

	private double GetSampleForLargeRange()
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x234BB77) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	public override int Next(int minValue, int maxValue)
	{
		throw new AnalysisFailedException("An action of type SubtractRegFromRegAction at (0x234BC7F) is corrupt (Missing an argument) and cannot be created as IL.");
	}

	public override void NextBytes(byte[] buffer)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x234BD17) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
