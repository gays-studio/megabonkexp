using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChestItem : MonoBehaviour
{
	public RawImage icon;

	public TextMeshProUGUI t_amountText;

	public AudioClip clipPositive;

	public AudioClip clipNegative;

	public AudioSource audioSource;

	public void Set(ItemData itemData, int amount)
	{
		icon.texture = itemData.icon;
		t_amountText.color = Color.white;
		if (amount < 0)
		{
			t_amountText.color = Color.red;
		}
		t_amountText.text = amount.ToString();
		if (amount > 0)
		{
			audioSource.clip = clipPositive;
		}
		else
		{
			audioSource.clip = clipNegative;
		}
	}
}
