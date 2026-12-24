using System.Collections.Generic;
using System.Text;
using Cpp2IlInjected;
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
			throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x22F3E36) is corrupt (FieldRead is null) and cannot be created as IL.");
		}

		public string GetCurrentPENameString()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22F35D8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void PreviousParticleEffect()
		{
			DestroyLoopingParticleEffects();
			UpdateEffectNameString();
		}

		public void NextParticleEffect()
		{
			DestroyLoopingParticleEffects();
			UpdateEffectNameString();
		}

		private void DestroyLoopingParticleEffects()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22F402F) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void UpdateEffectNameString()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F3EDA) is corrupt (Mismatched instance parameter. Expecting an instance of System.Text.StringBuilder, actually {'this' (function parameter, type RetroArsenalLib.RetroVFXLibrary)}) and cannot be created as IL.");
		}

		public void SpawnParticleEffect(Vector3 positionInWorldToSpawn)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22F3AFB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public RetroVFXLibrary()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22F4255) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
