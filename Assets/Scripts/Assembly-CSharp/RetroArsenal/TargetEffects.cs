using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace RetroArsenal
{
	[Serializable]
	public class TargetEffects
	{
		public GameObject hitParticle;

		public GameObject respawnParticle;

		public List<GameObject> deathParticles;

		public AudioClip destroySound;

		public AudioClip respawnSound;

		public TargetEffects()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22F8E49) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
