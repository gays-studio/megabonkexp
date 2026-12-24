using Assets.Scripts.MapGeneration;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts._Data.Progression.Achievements.Challenges.ChallengeModifiers
{
	[CreateAssetMenu(menuName = "Me/Progression/Challenge/ChallengeModifiers/Lava", order = 1)]
	public class ChallengeModifierLava : ChallengeModifier
	{
		private GameObject lavaObject;

		private Vector3 topPosition;

		private Vector3 lowPosition;

		private float riseTime;

		private float stayTop;

		private float lowerTime;

		private float stayBottom;

		private float cycleDuration;

		private float startDelay;

		private float startTime;

		public override void Init(ChallengeData challengeData)
		{
			MapGenerationController.A_GenerationComplete += OnGenerationComplete;
		}

		public override void Cleanup()
		{
			MapGenerationController.A_GenerationComplete -= OnGenerationComplete;
		}

		private void OnGenerationComplete()
		{
			lavaObject = UnityEngine.Object.Instantiate(EffectManager.Instance.floorIsLava, MapInfo.mapCenter + Vector3.down * MapInfo.mapSize.y, EffectManager.Instance.floorIsLava.transform.rotation);
			lavaObject.GetComponent<Water>().SetFloorIsLava();
			MapGenerationController mapGenerationController = UnityEngine.Object.FindAnyObjectByType<MapGenerationController>();
			float y = mapGenerationController.proceduralMapMeshGenerator.display.meshCollider.bounds.size.y;
			Vector3 center = mapGenerationController.proceduralMapMeshGenerator.display.meshCollider.bounds.center;
			lowPosition = center + Vector3.down * (y * 0.5f + 5f);
			topPosition = center + Vector3.up * (y * 0.375f);
			cycleDuration = riseTime + stayTop + lowerTime + stayBottom;
			startTime = Time.time + startDelay;
		}

		public override void Tick()
		{
			if (lavaObject == null)
			{
				return;
			}
			if (Time.time < startTime)
			{
				lavaObject.transform.position = lowPosition;
				return;
			}
			float num = Mathf.Max(MyTime.stageTimer - 5f, 0f) % cycleDuration;
			float t;
			if (num < riseTime)
			{
				t = Mathf.SmoothStep(0f, 1f, num / riseTime);
			}
			else if (num < riseTime + stayTop)
			{
				t = 1f;
			}
			else if (num < riseTime + stayTop + lowerTime)
			{
				t = Mathf.SmoothStep(1f, 0f, (num - (riseTime + stayTop)) / lowerTime);
			}
			else
			{
				t = 0f;
			}
			lavaObject.transform.position = Vector3.Lerp(lowPosition, topPosition, t);
		}

		public ChallengeModifierLava()
		{
			riseTime = 30f;
			stayTop = 15f;
			lowerTime = 15f;
			stayBottom = 20f;
			startDelay = 10f;
		}
	}
}
