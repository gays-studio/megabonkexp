using System;
using Cpp2IlInjected;

namespace Utility
{
	public class MyRandom
	{
		public static Random random;

		static MyRandom()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2203293) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
