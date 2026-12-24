using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class StonksText : MonoBehaviour
{
	private int amount;

	public TextMeshProUGUI t_gold;

	private bool active;

	private float rotationSpeed;

	private float maxRotationAngle;

	private float timeCounter;

	private float lerp;

	private float lerp2;

	private float scaleOffset;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2373ACD) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public void Reset()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2373D43) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void OnStatusEffectAdded(EStatusEffect eStatusEffect, bool isNewEffect)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2373DC7) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnStatusEffectRemoved(EStatusEffect eStatusEffect)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2373E73) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnEnemyDied(Enemy e, DamageContainer deathSource)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2373EA9) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2373F9D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x237436F) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
