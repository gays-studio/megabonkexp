using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;
using UnityEngine;

public class DamagePlayerTrigger : MonoBehaviour
{
	private Enemy enemy;

	public float activeTime;

	private float stopTime;

	private bool done;

	private void Awake()
	{
	}

	public void Set(Enemy enemy)
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x22C65B4) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	private void OnTriggerEnter(Collider other)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22C65ED) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public DamagePlayerTrigger()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22C6B30) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
