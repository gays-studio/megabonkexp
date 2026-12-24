using System;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class CircleWarning : MonoBehaviour
{
	public float warningTime;

	public Transform filler;

	private float defaultProjectorSize;

	private float timer;

	private Action finishAction;

	private Vector3 desiredScale;

	public void Set(float radius, float warningTime, Action finishAction)
	{
		this.finishAction = finishAction;
		desiredScale = Vector3.one * (radius * 2f);
		filler.transform.localScale = Vector3.zero;
		this.warningTime = warningTime;
		timer = 0f;
	}

	private void Update()
	{
		if (timer < 1f && !MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.TimeFreeze))
		{
			timer = Mathf.Clamp01(timer + MyTime.deltaTime / warningTime);
			filler.transform.localScale = desiredScale * Easing.OutQuad(timer);
			if (timer >= 1f)
			{
				finishAction?.Invoke();
				ReleaseToPool();
			}
		}
	}

	public void ReleaseToPool()
	{
		PoolManager.Instance.warningSpherePool.Release(gameObject);
		gameObject.SetActive(false);
	}

	public CircleWarning()
	{
		warningTime = 2f;
		defaultProjectorSize = 0.52f;
	}
}
