using Cpp2IlInjected;
using UnityEngine;

public class TestDeleteLater : MonoBehaviour
{
	public class Hoverboard
	{
		public void Do()
		{
		}
	}

	private Rigidbody[] rbs;

	public GameObject ragdoll;

	public GameObject torso;

	private void MakeRagdoll()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BF341) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type TestDeleteLater)}) and cannot be created as IL.");
	}

	private void LateUpdate()
	{
	}

	public void HoverboardFlying()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21BF6D7) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
