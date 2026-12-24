using System.Collections.Generic;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using UnityEngine;
using Utility;

namespace Assets.Scripts.Game.MapGeneration.MapEvents
{
	public class MapEventsDesert : MapEvents
	{
		public bool ENABLE_SANDSTORM;

		private int numStorms;

		private List<float> stormTimes;

		private float minDuration;

		private float maxDuration;

		private static bool isActiveStorm;

		private float nextStormTime;

		private float stormOverAtTime;

		private int stormIndex;

		public static float currentStormStartedAtTime;

		private float tumbleweedSpawnInterval;

		private float lastSpawnedTumbleweedTime;

		private float minGapBetweenStorms => maxDuration + 5f;

		public override void Init()
		{
			isActiveStorm = false;
			if (MapController.IsFinalBossStage())
			{
				return;
			}
			EffectManager.Instance.SpawnTornadoes(25);
			numStorms = MyRandom.random.Next(1, 4);
			float num = 30f;
			float num2 = MapController.currentStage.stageTimeline.GetStageTime() - 90f;
			float num3 = num2 - num - (float)numStorms * minGapBetweenStorms;
			if (!(num3 < 0f))
			{
				float[] array = new float[numStorms + 1];
				float num4 = 0f;
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = 0f - Mathf.Log(UnityEngine.Random.value);
					num4 += array[i];
				}
				float[] array2 = new float[array.Length];
				for (int j = 0; j < array2.Length; j++)
				{
					array2[j] = array[j] / num4 * num3;
				}
				float num5 = array2[0];
				for (int k = 0; k < numStorms; k++)
				{
					stormTimes.Add(num + num5);
					num5 += minGapBetweenStorms + array2[k + 1];
				}
				stormTimes.Sort();
				nextStormTime = stormTimes[0];
			}
		}

		public override void Cleanup()
		{
			isActiveStorm = false;
		}

		public static bool IsActiveStorm()
		{
			return isActiveStorm;
		}

		public override void Tick()
		{
			if (!MapController.IsFinalBossStage())
			{
				TickStorms();
				SpawnTumbleWeeds();
			}
		}

		private void TickStorms()
		{
			if (!isActiveStorm && MyTime.stageTimer > nextStormTime)
			{
				StartStorm();
			}
			else if (isActiveStorm && MyTime.stageTimer > stormOverAtTime)
			{
				StopStorm();
			}
		}

		private void SpawnTumbleWeeds()
		{
			if (!(MyTime.time < lastSpawnedTumbleweedTime + tumbleweedSpawnInterval))
			{
				lastSpawnedTumbleweedTime = MyTime.time;
				EffectManager.Instance.SpawnTumbleWeeds(1);
			}
		}

		private void StartStorm()
		{
			isActiveStorm = true;
			float num = UnityEngine.Random.Range(minDuration, maxDuration);
			stormOverAtTime = MyTime.stageTimer + num;
			currentStormStartedAtTime = MyTime.stageTimer;
			EffectManager.Instance.GetDesertStorm().FadeIn();
		}

		private void StopStorm()
		{
			isActiveStorm = false;
			stormIndex++;
			if (stormIndex < stormTimes.Count)
			{
				nextStormTime = stormTimes[stormIndex];
			}
			else
			{
				nextStormTime = float.MaxValue;
			}
			EffectManager.Instance.GetDesertStorm().FadeOut();
		}

		public MapEventsDesert()
		{
			ENABLE_SANDSTORM = true;
			stormTimes = new List<float>();
			minDuration = 8f;
			maxDuration = 18f;
			tumbleweedSpawnInterval = 2.2f;
		}
	}
}
