using System;
using System.Collections.Generic;
using System.Linq;
using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Spawning.New.Summoners;
using Assets.Scripts.Game.Spawning.New.Timelines;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using UnityEngine;
using Utility;

namespace Assets.Scripts.Game.Spawning.New
{
	public class SummonerController
	{
		public StageSummoner stageSummoner;

		private SpecialSkeletonSummoner specialSkeletonSummoner;

		private BaseSummoner swarmSummoner;

		private BaseSummoner finalSwarmSummoner;

		private List<BaseSummoner> summoners;

		private int id;

		private int currentTimelineEvent = -1;

		private StageTimeline timeline;

		public static Action A_SwarmStarted;

		public static Action A_FinalSwarmStarted;

		public static Action A_MiniBoss;

		public static Action A_FinalSwarmStopped;

		private float lastAddedNewEnemyTime;

		private bool hadEventThisTick;

		private float swarmOverAtTime;

		private List<EEnemy> minibossPool = new List<EEnemy>();

		private bool isFinalSwarmStarted;

		private float bossDeadGracePeriod = 10f;

		private bool isFinalBossDead;

		private bool areSummonersDestroyed;

		public int minibossCount { get; private set; }

		public SummonerController()
		{
			summoners = new List<BaseSummoner>();
			timeline = MapController.currentStage.stageTimeline;
			if (!MapController.IsFinalBossStage())
			{
				stageSummoner = new StageSummoner(id++, timeline.startEnemies);
				specialSkeletonSummoner = new SpecialSkeletonSummoner(id++, new List<EEnemy>());
				AddSummoner(stageSummoner);
				AddSummoner(specialSkeletonSummoner);
			}
			InteractableBossSpawner.A_BossDefeated += OnBossDied;
		}

		public void Tick()
		{
			if (!GameManager.Instance.IsPlaying())
			{
				return;
			}
			TickTimeline();
			foreach (BaseSummoner summoner in summoners)
			{
				summoner.Tick();
			}
		}

		public float GetMaxTimeLength()
		{
			return timeline.GetStageTime();
		}

		private void TickTimeline()
		{
			hadEventThisTick = false;
			if (MyTime.stageTimer >= GetStageTimeMax() && !isFinalSwarmStarted)
			{
				StartFinalSwarm();
			}
			if (AreEventsDisabled() || MapController.IsFinalBossStage() || isFinalSwarmStarted || isFinalBossDead)
			{
				return;
			}
			if (swarmSummoner != null && MyTime.stageTimer >= swarmOverAtTime)
			{
				DestroySummoner(swarmSummoner);
				swarmSummoner = null;
			}
			int num = currentTimelineEvent + 1;
			if (num < timeline.events.Count && MyTime.stageTimer >= timeline.events[num].GetTimeSeconds())
			{
				StartEvent(num);
				hadEventThisTick = true;
			}
			if (MyTime.stageTimer >= lastAddedNewEnemyTime + timeline.checkNewEnemyInterval)
			{
				TryAddNewEnemyCard();
			}
		}

		public float GetStageTimeMax()
		{
			if (GameManager.Instance.HasEnteredBossRoom())
			{
				return 600f;
			}
			return timeline.GetStageTime();
		}

		private bool AreEventsDisabled()
		{
			if (MapController.IsFinalBossStage())
			{
				return true;
			}
			return GameManager.Instance.HasEnteredBossRoom();
		}

		private void TryAddNewEnemyCard()
		{
			lastAddedNewEnemyTime = Mathf.RoundToInt(MyTime.stageTimer);
			if (CanAddNewEnemyCard() && stageSummoner.AddEnemyToPoolAndPickNewCard(null, out var selectedEnemy))
			{
				stageSummoner.SetWaveMode(new List<EEnemy> { selectedEnemy }, timeline.checkNewEnemyInterval * 0.5f);
			}
		}

		public void StartEvent(int eventIndex)
		{
			currentTimelineEvent = eventIndex;
			TimelineEvent timelineEvent = timeline.events[eventIndex];
			switch (timelineEvent.eTimelineEvent)
			{
				case ETimelineEvent.EAddEnemyCard:
					throw new Exception("Not added yet");
				case ETimelineEvent.EMiniBoss:
					EventMiniboss(timelineEvent);
					break;
				case ETimelineEvent.ESwarm:
					EventSwarm(timelineEvent);
					break;
			}
		}

		private void EventSwarm(TimelineEvent timelineEvent)
		{
			swarmSummoner = new SwarmSummoner(id++, timelineEvent.enemies);
			AddSummoner(swarmSummoner);
			stageSummoner.SetSlowmode(0f, timelineEvent.duration);
			swarmOverAtTime = timelineEvent.GetTimeSeconds() + timelineEvent.duration - 1f;
			A_SwarmStarted?.Invoke();
		}

		public void EventMiniboss(TimelineEvent timelineEvent)
		{
			if (minibossPool.Count <= 0)
			{
				foreach (EEnemy miniboss in timeline.minibosses)
				{
					minibossPool.Add(miniboss);
				}
			}
			int index = MyRandom.random.Next(0, minibossPool.Count);
			EEnemy enemy = minibossPool[index];
			minibossPool.RemoveAt(index);
			EnemyData enemyData = DataManager.Instance.GetEnemyData(enemy);
			int num = 1 + GameManager.Instance.bossCurses;
			for (int i = 0; i < num; i++)
			{
				Vector3 vector = SpawnPositions.GetEnemySpawnPosition(null, 50, useDirectionBias: true, 15f);
				if (vector == SpawnPositions.INVALID_POS)
				{
					vector = MyPlayer.Instance.transform.position;
				}
				if (EnemyManager.Instance.SpawnBoss(enemyData.enemyName, id, EEnemyFlag.SummonerMiniboss, vector) == null)
				{
					Debug.LogError("Boss is null, failed to spawn mini boss, NOT GOOD UH OHH FUCKkkk");
				}
			}
			stageSummoner.SetSlowmode(0.25f, 20f);
			minibossCount++;
			A_MiniBoss?.Invoke();
		}

		private bool CanAddNewEnemyCard()
		{
			if (!hadEventThisTick && !isFinalSwarmStarted)
			{
				return swarmSummoner == null;
			}
			return false;
		}

		public bool IsFinalSwarm()
		{
			return isFinalSwarmStarted;
		}

		private void StartFinalSwarm()
		{
			if (!isFinalSwarmStarted)
			{
				isFinalSwarmStarted = true;
				TryStopSummoners();
				finalSwarmSummoner = new SwarmSummoner(id++, new List<EEnemy> { EEnemy.Ghost });
				AddSummoner(finalSwarmSummoner);
				A_FinalSwarmStarted?.Invoke();
			}
		}

		public void StopFinalSwarm()
		{
			isFinalSwarmStarted = false;
			areSummonersDestroyed = false;
			TryStopSummoners();
			stageSummoner = new StageSummoner(id++, timeline.startEnemies);
			AddSummoner(stageSummoner);
			areSummonersDestroyed = false;
		}

		private void AddSummoner(BaseSummoner summoner)
		{
			summoners.Add(summoner);
		}

		private void DestroySummoner(BaseSummoner summoner)
		{
			summoners.Remove(summoner);
			summoner.Cleanup();
		}

		public List<Enemy> SpawnStageBoss(Vector3 pos)
		{
			if (stageSummoner != null)
			{
				stageSummoner.SetSlowmode(0.5f, 30f);
			}
			List<Enemy> list = new List<Enemy>();
			int num = 1 + GameManager.Instance.bossCurses;
			for (int i = 0; i < num; i++)
			{
				pos += VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere) * 7f;
				Enemy item = EnemyManager.Instance.SpawnBoss(timeline.boss.enemyName, -1, EEnemyFlag.StageBoss, pos);
				list.Add(item);
			}
			return list;
		}

		private void OnBossDied(bool isLastStage)
		{
			TryStopSummoners();
			isFinalBossDead = true;
			if (MyTime.stageTimer < GetStageTimeMax() - bossDeadGracePeriod)
			{
				MyTime.stageTimer = GetStageTimeMax() - bossDeadGracePeriod;
			}
		}

		private void TryStopSummoners()
		{
			if (areSummonersDestroyed)
			{
				return;
			}
			areSummonersDestroyed = true;
			foreach (BaseSummoner item in summoners.ToList())
			{
				DestroySummoner(item);
			}
			summoners = new List<BaseSummoner>();
		}

		public void Cleanup()
		{
			InteractableBossSpawner.A_BossDefeated -= OnBossDied;
			BaseSummoner[] array = summoners.ToArray();
			foreach (BaseSummoner summoner in array)
			{
				DestroySummoner(summoner);
			}
		}
	}
}
