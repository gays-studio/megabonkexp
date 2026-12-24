using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.UI.InGame.Rewards;
using UnityEngine;
using UnityEngine.Localization;

public class InteractableShrineGreed : BaseInteractable
{
	public LocalizedString localizationName;

	public GameObject minimapIcon;

	public GameObject alertIcon;

	private bool done;

	public GameObject fx;

	public GameObject fxLoop;

	public EffectStat statEffect;

	public static string debugName = "Greed Shrines";

	public override bool Interact()
	{
		if (done)
		{
			return false;
		}
		done = true;
		fx.SetActive(value: true);
		fxLoop.SetActive(value: true);
		statEffect.ApplyEffect();
		string effectName = statEffect.GetEffectName();
		string effectNumber = statEffect.GetEffectNumber();
		if (!string.IsNullOrEmpty(effectNumber) && !string.IsNullOrEmpty(effectName))
		{
			UiManager.Instance.scoreUi.AddScore(effectName, effectNumber);
		}
		int amount = Mathf.Max(25, (int)((float)MoneyUtility.GetChestPrice() * 0.1f));
		MoneyUtility.SpawnMoney(amount, base.transform.position);
		UnityEngine.Object.Destroy(minimapIcon);
		UnityEngine.Object.Destroy(alertIcon);
		base.OnDestroy();
		return true;
	}

	public override bool CanInteract()
	{
		return !done;
	}

	public override string GetInteractString()
	{
		return localizationName.GetLocalizedString();
	}

	public override bool ShowInDebug()
	{
		return true;
	}

	public override string GetDebugName()
	{
		return debugName;
	}
}
