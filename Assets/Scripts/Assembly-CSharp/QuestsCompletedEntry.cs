using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Animation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestsCompletedEntry : MonoBehaviour
{
	public RawImage icon;

	public TextMeshProUGUI t_name;

	public TextMeshProUGUI t_description;

	public TextMeshProUGUI t_unlock;

	public UiAnimation uiAnimation;

	public MyButton myButton;

	public void Set(MyAchievement achievement)
	{
		icon.texture = achievement.GetIcon();
		t_name.text = achievement.GetDisplayName();
		t_description.text = achievement.GetUnlockRequirement();
		t_unlock.text = achievement.GetUnlockedString();
		base.transform.localScale = Vector3.zero;
		uiAnimation.Scale(1f, 0.2f, EEasing.InOutCirc);
		myButton.gameObject.SetActive(true);
	}
}
