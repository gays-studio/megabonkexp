using Actors.Enemies;
using Cpp2IlInjected;
using UnityEngine;

public class EnemyDisplay : MonoBehaviour
{
	public AnimatedMesh animatedMesh;

	public MeshRenderer meshRenderer;

	public Camera camera;

	public LayerMask layerMask;

	private float cameraDistance;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x239D7B2) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x239D8C2) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public void SetEnemy(EEnemy eEnemy)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x239D9D0) is corrupt (Mismatched instance parameter. Expecting an instance of DataManager, actually {'this' (function parameter, type EnemyDisplay)}) and cannot be created as IL.");
	}

	private void EncapsulateEnemyRenderer()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x239DADD) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public EnemyDisplay()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x239DD40) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
