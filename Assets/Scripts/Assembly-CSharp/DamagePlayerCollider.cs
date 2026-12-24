using Cpp2IlInjected;
using UnityEngine;

public class DamagePlayerCollider : MonoBehaviour
{
	public float knockbackForce;

	public float damage;

	public float refreshTime;

	private float readyAtTime;

	private void OnCollisionEnter(Collision collision)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22C6201) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public DamagePlayerCollider()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22C653E) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
