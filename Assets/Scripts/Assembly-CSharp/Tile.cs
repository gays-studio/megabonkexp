using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

public class Tile
{
	public int X
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2350113) is corrupt (Return value is missing) and cannot be created as IL.");
		}
	}

	public int Y
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2350123) is corrupt (Return value is missing) and cannot be created as IL.");
		}
	}

	public bool IsAvailable
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2350133) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		set
		{
		}
	}

	public bool IsVisited
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2350153) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		set
		{
		}
	}

	public List<Tile> Neighbors
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2350174) is corrupt (Return value is missing) and cannot be created as IL.");
		}
	}

	public Tile(int x, int y)
	{
		throw new AnalysisFailedException("An action of type Implicit4ByteFieldReadAction at (0x2350184) is corrupt (Local local3 has been stripped out for being unused, so doesn't have a variable.) and cannot be created as IL.");
	}
}
