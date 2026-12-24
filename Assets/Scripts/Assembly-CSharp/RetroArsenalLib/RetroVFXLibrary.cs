using System.Collections.Generic;
using System.Text;
using Assets.Scripts.Utility;
using UnityEngine;

namespace RetroArsenalLib
{
	public class RetroVFXLibrary : MonoBehaviour
	{
		public static RetroVFXLibrary GlobalAccess;

		public int TotalEffects;

		public int CurrentParticleEffectIndex;

		public int CurrentParticleEffectNum;

		public Vector3[] ParticleEffectSpawnOffsets;

		public float[] ParticleEffectLifetimes;

		public GameObject[] ParticleEffectPrefabs;

		private List<Transform> currentActivePEList;

		private StringBuilder effectNameBuilder;

		private void Awake()
		{
			GlobalAccess = this;
			TotalEffects = ParticleEffectPrefabs.Length;
			if (TotalEffects != ParticleEffectSpawnOffsets.Length)
			{
				MyLogger.LogError("RetroVFXLibrary: Array lengths do not match.");
			}
			UpdateEffectNameString();
		}

		public string GetCurrentPENameString()
		{
			return effectNameBuilder.ToString();
		}

		public void PreviousParticleEffect()
		{
			DestroyLoopingParticleEffects();
			CurrentParticleEffectIndex = (CurrentParticleEffectIndex + TotalEffects - 1) % TotalEffects;
			UpdateEffectNameString();
		}

		public void NextParticleEffect()
		{
			DestroyLoopingParticleEffects();
			CurrentParticleEffectIndex = (CurrentParticleEffectIndex + 1) % TotalEffects;
			UpdateEffectNameString();
		}

		private void DestroyLoopingParticleEffects()
		{
			if (ParticleEffectLifetimes[CurrentParticleEffectIndex] != 0f)
			{
				return;
			}
			foreach (Transform currentActivePE in currentActivePEList)
			{
				if (currentActivePE != null)
				{
					UnityEngine.Object.Destroy(currentActivePE.gameObject);
				}
			}
			currentActivePEList.Clear();
		}

		private void UpdateEffectNameString()
		{
			effectNameBuilder.Clear();
			effectNameBuilder.Append(ParticleEffectPrefabs[CurrentParticleEffectIndex].name);
			effectNameBuilder.Append(" (");
			effectNameBuilder.Append(CurrentParticleEffectIndex + 1);
			effectNameBuilder.Append("/");
			effectNameBuilder.Append(TotalEffects);
			effectNameBuilder.Append(")");
		}

		public void SpawnParticleEffect(Vector3 positionInWorldToSpawn)
		{
			Vector3 position = positionInWorldToSpawn + ParticleEffectSpawnOffsets[CurrentParticleEffectIndex];
			GameObject gameObject = UnityEngine.Object.Instantiate(ParticleEffectPrefabs[CurrentParticleEffectIndex], position, Quaternion.identity);
			gameObject.name = "PE_" + ParticleEffectPrefabs[CurrentParticleEffectIndex].name;
			if (ParticleEffectLifetimes[CurrentParticleEffectIndex] == 0f)
			{
				currentActivePEList.Add(gameObject.transform);
			}
			if (ParticleEffectLifetimes[CurrentParticleEffectIndex] != 0f)
			{
				UnityEngine.Object.Destroy(gameObject, ParticleEffectLifetimes[CurrentParticleEffectIndex]);
			}
		}

		public RetroVFXLibrary()
		{
			currentActivePEList = new List<Transform>();
			effectNameBuilder = new StringBuilder();
		}
	}
}
