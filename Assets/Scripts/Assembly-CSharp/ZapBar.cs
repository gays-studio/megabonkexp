using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using UnityEngine;

public class ZapBar : MonoBehaviour
{
	public GameObject zapIcon;

	public GameObject zapBar;

	public Transform barFill;

	private PassiveAbilityZooma zapAbility;

	private void Start()
	{
		if (MyPlayer.Instance.inventory.HasPassive(EPassive.Zap))
		{
			zapIcon.SetActive(true);
			zapBar.SetActive(true);
		}
	}

	private void FixedUpdate()
	{
		if (zapAbility == null)
		{
			zapAbility = MyPlayer.Instance.inventory.passiveAbility as PassiveAbilityZooma;
		}
		else
		{
			barFill.transform.localScale = new Vector3(zapAbility.GetProgress(), 1f, 1f);
		}
	}
}
