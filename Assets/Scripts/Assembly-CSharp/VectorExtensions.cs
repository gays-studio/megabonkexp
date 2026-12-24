using System.Numerics;
using Cpp2IlInjected;
using UnityEngine;

public class VectorExtensions : MonoBehaviour
{
	public static UnityEngine.Vector3 XZVector(UnityEngine.Vector3 v)
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x217205E) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public static UnityEngine.Vector2 XZVector2(UnityEngine.Vector3 v)
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x216B89B) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public static System.Numerics.Vector3 UnityToNet(UnityEngine.Vector3 vec)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2173226) is corrupt (Mismatched instance parameter. Expecting an instance of System.Numerics.Vector3, actually {'vec' (function parameter, type UnityEngine.Vector3)}) and cannot be created as IL.");
	}

	public static UnityEngine.Vector3 NetToUnity(System.Numerics.Vector3 vec)
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2173240) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public static UnityEngine.Vector3 ClampVector(UnityEngine.Vector3 vec, float min, float max)
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2173299) is corrupt (Return value is missing) and cannot be created as IL.");
	}
}
