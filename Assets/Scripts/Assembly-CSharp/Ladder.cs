using Cpp2IlInjected;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Ladder : MonoBehaviour
{
	private void OnTriggerStay(Collider other)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2168E79) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
