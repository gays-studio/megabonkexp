using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DamageSourceEntry : MonoBehaviour
{
	public RawImage icon;

	public TextMeshProUGUI t_sourceName;

	public TextMeshProUGUI t_lvl;

	public TextMeshProUGUI t_dmg;

	public TextMeshProUGUI t_dps;

	public void Set(DamageSource dmgSource)
	{
		icon.texture = dmgSource.GetIcon();
		t_sourceName.text = LocalizationUtility.GetLocalizedDamageSource(dmgSource.damageSource);
		t_dmg.text = FormatNumberWithSpaces(dmgSource.damage);
		if (t_lvl != null)
		{
			t_lvl.text = $"{dmgSource.GetLevel()}";
		}
		float num = MyTime.time - dmgSource.addedAtTime;
		float num2 = ((num > 0f) ? (dmgSource.damage / num) : 0f);
		t_dps.text = FormatNumberWithSpaces(num2);
	}

	private string FormatNumberWithSpaces(float num)
	{
		return DamageNumbers.FormatDamageNumber(num, "0.0");
	}
}
