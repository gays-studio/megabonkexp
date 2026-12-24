using System.Collections;
using UnityEngine;

namespace RetroArsenal
{
	public class RetroTarget : MonoBehaviour
	{
		public TargetEffects effects;

		[Header("General Settings")]
		public int hitsToDestroy;

		public float respawnTime;

		[Header("Squash & Stretch")]
		public bool enableSquashAndStretch;

		public float duration;

		public Vector3 squashScale;

		public Vector3 stretchScale;

		private Renderer targetRenderer;

		private Collider targetCollider;

		private AudioSource audioSource;

		private int currentHits;

		private Vector3 originalScale;

		private void Start()
		{
			targetRenderer = GetComponent<Renderer>();
			targetCollider = GetComponent<Collider>();
			audioSource = GetComponent<AudioSource>();
			originalScale = base.transform.localScale;
		}

		private void SpawnTarget()
		{
			targetRenderer.enabled = true;
			targetCollider.enabled = true;
			if ((bool)effects.respawnParticle)
			{
				UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(effects.respawnParticle, base.transform.position, base.transform.rotation), 3.5f);
			}
			if ((bool)effects.respawnSound && (bool)audioSource)
			{
				audioSource.PlayOneShot(effects.respawnSound);
			}
			currentHits = 0;
		}

		private IEnumerator Respawn()
		{
			yield return new WaitForSeconds(respawnTime);
			SpawnTarget();
		}

		public void OnHit()
		{
			currentHits++;
			if (currentHits >= hitsToDestroy)
			{
				DestroyTarget();
				return;
			}
			if ((bool)effects.hitParticle)
			{
				UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(effects.hitParticle, base.transform.position, base.transform.rotation), 2f);
			}
			if (enableSquashAndStretch)
			{
				StartCoroutine(SquashAndStretch());
			}
		}

		private IEnumerator SquashAndStretch()
		{
			float timeElapsed = 0f;
			Vector3 startScale = base.transform.localScale;
			Vector3 endScale = squashScale;
			while (timeElapsed < duration)
			{
				base.transform.localScale = Vector3.Lerp(startScale, endScale, timeElapsed / duration);
				timeElapsed += Time.deltaTime;
				yield return null;
			}
			timeElapsed = 0f;
			startScale = endScale;
			endScale = stretchScale;
			while (timeElapsed < duration)
			{
				base.transform.localScale = Vector3.Lerp(startScale, endScale, timeElapsed / duration);
				timeElapsed += Time.deltaTime;
				yield return null;
			}
			timeElapsed = 0f;
			startScale = endScale;
			endScale = originalScale;
			while (timeElapsed < duration)
			{
				base.transform.localScale = Vector3.Lerp(startScale, endScale, timeElapsed / duration);
				timeElapsed += Time.deltaTime;
				yield return null;
			}
		}

		private void DestroyTarget()
		{
			if (effects.deathParticles.Count > 0)
			{
				GameObject original = ((effects.deathParticles.Count == 1) ? effects.deathParticles[0] : effects.deathParticles[UnityEngine.Random.Range(0, effects.deathParticles.Count)]);
				UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(original, base.transform.position, base.transform.rotation), 2f);
			}
			targetRenderer.enabled = false;
			targetCollider.enabled = false;
			if ((bool)effects.destroySound && (bool)audioSource)
			{
				audioSource.PlayOneShot(effects.destroySound);
			}
			StartCoroutine(Respawn());
		}

		public RetroTarget()
		{
			hitsToDestroy = 5;
			respawnTime = 3f;
			enableSquashAndStretch = true;
			duration = 0.07f;
			squashScale = new Vector3(0.8f, 1.2f, 1f);
			stretchScale = new Vector3(1.2f, 0.8f, 1f);
		}
	}
}
