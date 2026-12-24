using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatContainer : MonoBehaviour
{
	public TextMeshProUGUI t_stat;

	public RawImage bar;

	private float value;

	public void SetStat(EStatCategory statCategory, float value)
	{
		t_stat.text = EnumUtility.EnumToReadable(statCategory.ToString());
		this.value = value;
		bar.color = MyColorUtility.GetStatCategoryColor(statCategory);
	}

	private void Update()
	{
		bar.transform.localScale = Vector3.Lerp(bar.transform.localScale, new Vector3(value, 1f, 1f), Time.deltaTime * 8f);
	}
}
