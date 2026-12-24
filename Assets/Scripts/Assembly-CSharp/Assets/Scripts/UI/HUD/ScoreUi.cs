using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Utility;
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
			ScoreContainer item = new ScoreContainer(header, description, isPositive, useSfx, sizeMultiplier);
			scoreQueue.Enqueue(item);
			if (MyTime.time >= readyTime)
			{
				readyTime = MyTime.time + Time.deltaTime;
			}
		}

		public void AddScore(StatModifier statModifier, bool isPositive, bool useSfx = true, float sizeMultiplier = 1f)
		{
			string description = StatUtility.EncapsulateNumber(StatUtility.GetModificationString(statModifier), MyColorUtility.GetStatTextColor(isPositive)) ?? "";
			string text = EnumUtility.EnumToReadable(statModifier.stat) ?? "";
			if (!isPositive)
			{
				text = "<color=#" + MyColorUtility.ColorToHex(new Color(1f, 0.9f, 0.9f, 1f)) + ">" + text;
			}
			AddScore(description, text, isPositive, useSfx, sizeMultiplier);
		}

		private void Update()
		{
			if (!(MyTime.time < readyTime) && scoreQueue.Count > 0)
			{
				SetScore();
			}
		}

		private void SetScore()
		{
			readyTime = MyTime.time + 0.5f;
			ScoreContainer scoreContainer = scoreQueue.Dequeue();
			if (scoreContainer.useSfx)
			{
				if (scoreContainer.isPositive)
				{
					scoreSound.Play();
				}
				else
				{
					negativeSound.Play();
				}
			}
			ScoreUiPrefab scoreUiPrefab = null;
			foreach (ScoreUiPrefab prefab in prefabs)
			{
				if (!prefab.gameObject.activeInHierarchy)
				{
					scoreUiPrefab = prefab;
					break;
				}
			}
			if (scoreUiPrefab == null)
			{
				scoreUiPrefab = Instantiate(this.prefab, this.prefab.transform.parent).GetComponent<ScoreUiPrefab>();
				prefabs.Add(scoreUiPrefab);
			}
			scoreUiPrefab.SetScore(scoreContainer.description, scoreContainer.header, scoreContainer.sizeMultiplier);
		}

		public int GetQueueCount()
		{
			return scoreQueue.Count;
		}

		public ScoreUi()
		{
			scoreQueue = new Queue<ScoreContainer>();
			prefabs = new List<ScoreUiPrefab>();
		}
	}
}
