using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.UI.HUD
{
	public class ScoreUi : MonoBehaviour
	{
		public RandomSfx scoreSound;

		public RandomSfx negativeSound;

		private bool moveDesc;

		private Queue<ScoreContainer> scoreQueue;

		private List<ScoreUiPrefab> prefabs;

		public GameObject prefab;

		private bool isActive;

		private float readyTime;

		public void AddScore(string description, string header, bool isPositive = true, bool useSfx = true, float sizeMultiplier = 1f)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2215A94) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public void AddScore(StatModifier statModifier, bool isPositive, bool useSfx = true, float sizeMultiplier = 1f)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22181FD) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		private void Update()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2218311) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SetScore()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2218494) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public int GetQueueCount()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2218797) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public ScoreUi()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2218801) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
