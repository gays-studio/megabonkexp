using System.Linq;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using UnityEngine;

public class GameOverDamageSourcesUi : MonoBehaviour
{
	public GameObject damageSourcePrefab;

	public Transform damageSourceParent;

	private void Start()
	{
		foreach (DamageSource item in RunStats.damageSources.Values.OrderByDescending((DamageSource ds) => ds.damage).ToList())
		{
			if (!(item.damageSource == "Unknown") && !(item.damageSource == "Unkown") && !string.IsNullOrEmpty(item.damageSource))
			{
				GameObject obj = UnityEngine.Object.Instantiate(damageSourcePrefab, damageSourceParent);
				obj.SetActive(value: true);
				obj.transform.SetParent(damageSourceParent);
				obj.GetComponent<DamageSourceEntry>().Set(item);
			}
		}
	}
}
