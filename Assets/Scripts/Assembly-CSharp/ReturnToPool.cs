using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Pool;

public class ReturnToPool : MonoBehaviour
{
	private float timeout;

	private float returnTime;

	public ObjectPool<GameObject> pool;

	public void SetTime(float timeout, ObjectPool<GameObject> pool)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x235654C) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnEnable()
	{
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2356631) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
