using System;
using System.Collections;
using Assets.Scripts.Managers;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class PhotosensWarning : MonoBehaviour
{
	public GameObject window;

	public CanvasGroup cg;

	public MyButton btn;

	private void Start()
	{
		if (SaveManager.loaded)
		{
			OnSavesLoaded();
		}
		SaveManager.A_SavesLoaded = (Action)Delegate.Combine(SaveManager.A_SavesLoaded, new Action(OnSavesLoaded));
	}

	private void OnDestroy()
	{
		SaveManager.A_SavesLoaded = (Action)Delegate.Remove(SaveManager.A_SavesLoaded, new Action(OnSavesLoaded));
	}

	private void OnSavesLoaded()
	{
		if (!(SaveManager.Instance == null) && SaveManager.Instance.config != null && !SaveManager.Instance.config.otherSettings.hasAcceptedPhotoSensitivity)
		{
			StartCoroutine(ShowWarning());
		}
	}

	private IEnumerator ShowWarning()
	{
		yield return new WaitForSeconds(0.5f);
		ButtonManager.SetNull();
		AlwaysUi.Instance.selectionArrow.Hide();
		window.SetActive(true);
		cg.alpha = 0f;
		float t = 0f;
		float fadeOverTime = 0.55f;
		while (t < fadeOverTime)
		{
			t += Time.unscaledDeltaTime;
			cg.alpha = Mathf.Lerp(0f, 1f, Easing.InOutQuad(Mathf.Clamp01(t / fadeOverTime)));
			yield return null;
		}
		yield return new WaitForSeconds(0.8f);
		btn.gameObject.SetActive(true);
		ButtonManager.ForceHoverButton(btn);
	}

	public void Confirm()
	{
		SaveManager.Instance.config.otherSettings.hasAcceptedPhotoSensitivity = true;
		window.SetActive(false);
	}
}
