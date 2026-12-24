using System.Collections;
using UnityEngine;

namespace RetroArsenal
{
	public class RetroLoopScript : MonoBehaviour
	{
		public GameObject chosenEffect;

		public float loopTimeLimit;

		[Header("Spawn options")]
		public bool disableLights;

		public bool disableSound;

		public float spawnScale;

		private void Start()
		{
			PlayEffect();
		}

		public void PlayEffect()
		{
			StartCoroutine("EffectLoop");
		}

		private IEnumerator EffectLoop()
		{
			GameObject effectPlayer = UnityEngine.Object.Instantiate(chosenEffect, base.transform.position, base.transform.rotation);
			effectPlayer.transform.localScale = new Vector3(spawnScale, spawnScale, spawnScale);
			if (disableLights && (bool)effectPlayer.GetComponent<Light>())
			{
				effectPlayer.GetComponent<Light>().enabled = false;
			}
			if (disableSound && (bool)effectPlayer.GetComponent<AudioSource>())
			{
				effectPlayer.GetComponent<AudioSource>().enabled = false;
			}
			yield return new WaitForSeconds(loopTimeLimit);
			UnityEngine.Object.Destroy(effectPlayer);
			PlayEffect();
		}

		public RetroLoopScript()
		{
			loopTimeLimit = 2f;
			disableLights = true;
			disableSound = true;
			spawnScale = 1f;
		}
	}
}
