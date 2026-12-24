using UnityEngine;

namespace RetroArsenal
{
	public class RetroPitchRandomizer : MonoBehaviour
	{
		public float randomPercent;

		private void Start()
		{
			AudioSource component = base.transform.GetComponent<AudioSource>();
			component.pitch *= 1f + UnityEngine.Random.Range(randomPercent / -100f, randomPercent / 100f);
		}

		public RetroPitchRandomizer()
		{
			randomPercent = 10f;
		}
	}
}
