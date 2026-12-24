using System;
using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;
using UnityEngine;

public class EnemyDissolve : MonoBehaviour
{
	public Material dissolveMaterial;

	private float dissolveDuration;

	private float dissolveAmount;

	private float displaceAmount;

	private float displaceTarget;

	private bool isDissolving;

	public Renderer enemyRenderer;

	private MaterialPropertyBlock mpb;

	public Enemy enemy;

	public Action A_DissolveFinished;

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21651FF) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void StartDissolve()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2165354) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void Reset()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x216540C) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public EnemyDissolve()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21654E0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
