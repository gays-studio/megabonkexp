using System;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Utility;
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
		if (!isDissolving || MyTime.paused)
		{
			return;
		}
		dissolveAmount += MyTime.deltaTime / dissolveDuration;
		mpb.SetFloat("_DissolveAmount", dissolveAmount);
		mpb.SetFloat("_DisplacementStrength", dissolveAmount * displaceTarget);
		enemyRenderer.SetPropertyBlock(mpb, 0);
		if (dissolveAmount >= 1f)
		{
			isDissolving = false;
			dissolveAmount = 1f;
			A_DissolveFinished?.Invoke();
		}
	}

	public void StartDissolve()
	{
		if (!isDissolving)
		{
			isDissolving = true;
			dissolveAmount = 0f;
			if (enemyRenderer.sharedMaterial != dissolveMaterial)
			{
				enemyRenderer.sharedMaterial = dissolveMaterial;
			}
			mpb.SetFloat("_DissolveAmount", dissolveAmount);
		}
	}

	public void Reset()
	{
		if (mpb == null)
		{
			mpb = new MaterialPropertyBlock();
		}
		isDissolving = false;
		dissolveAmount = 0f;
		displaceAmount = 0f;
		mpb.SetFloat("_DissolveAmount", 0f);
		mpb.SetFloat("_DisplacementStrength", dissolveAmount * displaceTarget);
	}

	public EnemyDissolve()
	{
		dissolveDuration = 0.3f;
		displaceTarget = 0.15f;
	}
}
