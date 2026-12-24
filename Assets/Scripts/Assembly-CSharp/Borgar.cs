using Cpp2IlInjected;
using UnityEngine;

public class Borgar : MonoBehaviour
{
	private int flatHeal;

	private float ratioHeal;

	private float timeoutAtTime;

	private float timeoutTime;

	public void Set(int flatHeal, float ratioHeal)
	{
	}

	private void FixedUpdate()
	{
	}

	private void OnCollisionEnter(Collision collision)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22CED6E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22CF031) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void DestroyBorgar()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22CEF64) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public Borgar()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22CF0A0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
