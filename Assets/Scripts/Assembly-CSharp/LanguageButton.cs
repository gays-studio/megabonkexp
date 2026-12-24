using UnityEngine;
using UnityEngine.UI;

public class LanguageButton : MonoBehaviour
{
	private void Awake()
	{
		GetComponent<Button>().onClick.AddListener(OpenLanguages);
	}

	public void OpenLanguages()
	{
		AlwaysUi.Instance.OpenLanguageWindow();
	}
}
