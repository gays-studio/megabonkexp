using Cpp2IlInjected;
using UnityEngine;

public class Tornado : MonoBehaviour
{
	public float force;

	public Rigidbody rb;

	private Vector3 desiredVelocity;

	private float speed;

	private float actualSpeed;

	private Vector3 lastPos;

	public AudioSource audio;

	private float defaultVolume;

	private float startTime;

	private float stopTime;

	private Vector3 defaultScale;

	private float scaleMultiplier;

	private float fadeTime;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22DED27) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Rigidbody, actually {'this' (function parameter, type Tornado)}) and cannot be created as IL.");
	}

	private void Spawn()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22DEE86) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void FindNewDir()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22DF11A) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22DF306) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22DF5EE) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Rigidbody, actually {'this' (function parameter, type Tornado)}) and cannot be created as IL.");
	}

	private void OnDrawGizmosSelected()
	{
	}

	public Tornado()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22DFBA0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
