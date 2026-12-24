using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace RetroArsenal
{
	public class RetroEffectCycler : MonoBehaviour
	{
		public List<GameObject> listOfEffects;

		private int effectIndex;

		[Header("Spawn Settings")]
		[SerializeField]
		[Space(10f)]
		public float loopLength;

		public float startDelay;

		public bool disableLights;

		public bool disableSound;

		public bool autoMode;

		[Header("UI Elements")]
		public Text effectNameText;

		private GameObject currentEffect;

		private void Start()
		{
			if (effectNameText == null)
			{
				MyLogger.LogError("EffectNameText component not assigned in the Inspector.");
			}
			else
			{
				PlayEffect();
			}
		}

		public void PlayEffect()
		{
			StartCoroutine(EffectLoop());
			UpdateEffectUI();
		}

		public void NextEffect()
		{
			if (effectIndex < listOfEffects.Count - 1)
			{
				effectIndex++;
			}
			else
			{
				effectIndex = 0;
			}
			RestartEffect();
		}

		public void PreviousEffect()
		{
			if (effectIndex > 0)
			{
				effectIndex--;
			}
			else
			{
				effectIndex = listOfEffects.Count - 1;
			}
			RestartEffect();
		}

		public void ToggleAutoMode()
		{
			autoMode = !autoMode;
			UpdateEffectUI();
		}

		private void RestartEffect()
		{
			StopAllCoroutines();
			if (currentEffect != null)
			{
				UnityEngine.Object.Destroy(currentEffect);
			}
			PlayEffect();
		}

		private IEnumerator EffectLoop()
		{
			currentEffect = UnityEngine.Object.Instantiate(listOfEffects[effectIndex], base.transform.position, base.transform.rotation);
			if (disableLights && (bool)currentEffect.GetComponent<Light>())
			{
				currentEffect.GetComponent<Light>().enabled = false;
			}
			if (disableSound && (bool)currentEffect.GetComponent<AudioSource>())
			{
				currentEffect.GetComponent<AudioSource>().enabled = false;
			}
			ParticleSystem[] componentsInChildren = currentEffect.GetComponentsInChildren<ParticleSystem>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].Play();
			}
			yield return new WaitForSeconds(loopLength);
			UnityEngine.Object.Destroy(currentEffect);
			if (autoMode)
			{
				NextEffect();
			}
			else
			{
				PlayEffect();
			}
		}

		private void UpdateEffectUI()
		{
			if (effectNameText != null)
			{
				effectNameText.text = $"{listOfEffects[effectIndex].name} ({effectIndex + 1} of {listOfEffects.Count})";
			}
		}

		private void Update()
		{
		}

		public RetroEffectCycler()
		{
			loopLength = 1f;
			startDelay = 1f;
			disableLights = true;
			disableSound = true;
			autoMode = true;
		}
	}
}
