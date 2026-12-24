using System;
using Coffee.UIExtensions;
using UnityEngine;

public class MenuParticles : MonoBehaviour
{
	public GameObject coinEffect;

	public GameObject cointEffectParent;

	public UIParticleAttractor coinAttractor;

	public static MenuParticles Instance;

	private void Awake()
	{
		Instance = this;
	}

	public void CoinEffect(Vector3 position)
	{
		GameObject obj = UnityEngine.Object.Instantiate(coinEffect, cointEffectParent.transform);
		obj.transform.position = new Vector3(position.x, position.y, 0f);
		ParticleSystem ps = obj.transform.GetChild(0).GetComponent<ParticleSystem>();
		coinAttractor.AddParticleSystem(ps);
		DestroyObject component = obj.GetComponent<DestroyObject>();
		component.OnDestroy = (Action)Delegate.Combine(component.OnDestroy, (Action)delegate
		{
			coinAttractor.RemoveParticleSystem(ps);
		});
	}

	public void OnCoinCollected()
	{
	}
}
