using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Pool;

public class ItemProjectile : MonoBehaviour
{
	public bool ignoreGroundCollision;

	public float projectileSpeed;

	public float projectileRadius;

	private float damage;

	protected float spawnedAtTime;

	private float finalProjectileSpeed;

	private float upTime;

	protected float expirationTime;

	private string damageSource;

	protected int projectileIndex;

	protected int projectilesCount;

	private float range;

	private Vector3 startDirection;

	private Vector3 lastDirection;

	private Enemy targetEnemy;

	private Vector3 currentDir;

	private float nextFindTime;

	protected static readonly RaycastHit[] raycastBuffer;

	private float procCoefficient;

	private DamageContainer reuseDc;

	public ObjectPool<GameObject> projectilePool;

	public GameObject projectileHitEffect;

	public void Set(Vector3 pos, float damage, float procCoefficient, string damageSource, ObjectPool<GameObject> projectilePool, int projectileIndex, int totalProjectiles, float duration, float range)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2311C1F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void AddDamage(float damage)
	{
	}

	protected virtual void Init()
	{
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2311F31) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected virtual void Step()
	{
		throw new AnalysisFailedException("No IL was generated.");
	}

	protected virtual Vector3 GetMovementDirection()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23120C7) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void FindTarget()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23125EC) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected virtual void StepAttackMovement()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231299B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected virtual void CheckSpawnCollision()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2312DF4) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected virtual bool CheckCollision(Collider collider, Vector3 normal)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2312F16) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private bool HitEnemy(Collider collider, Vector3 normal)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231309E) is corrupt (Mismatched instance parameter. Expecting an instance of Assets.Scripts.Managers.EnemyManager, actually {'local5' (type System.Int32)}) and cannot be created as IL.");
	}

	private void HitOther(Collider collider, Vector3 normal)
	{
		throw new AnalysisFailedException("No IL was generated.");
	}

	private void CheckTimeout()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2311FC8) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected virtual void ProjectileDone()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231320E) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public ItemProjectile()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x231330D) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	static ItemProjectile()
	{
		throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x23133A8) is corrupt (Missing created local or type of array) and cannot be created as IL.");
	}
}
