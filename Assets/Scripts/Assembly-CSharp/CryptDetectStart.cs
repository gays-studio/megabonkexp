using Cpp2IlInjected;
using UnityEngine;

public class CryptDetectStart : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2343CCF) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
