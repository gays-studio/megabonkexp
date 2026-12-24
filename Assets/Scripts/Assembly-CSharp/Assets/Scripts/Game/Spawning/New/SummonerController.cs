using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Spawning.New.Summoners;
using Assets.Scripts.Game.Spawning.New.Timelines;
using Cpp2IlInjected;
using UnityEngine;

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

		private int currentTimelineEvent;

		private StageTimeline timeline;

		public static Action A_SwarmStarted;

		public static Action A_FinalSwarmStarted;

		public static Action A_MiniBoss;

		public static Action A_FinalSwarmStopped;

		private float lastAddedNewEnemyTime;

		private bool hadEventThisTick;

		private float swarmOverAtTime;

		private List<EEnemy> minibossPool;

		private bool isFinalSwarmStarted;

		private float bossDeadGracePeriod;

		private bool isFinalBossDead;

		private bool areSummonersDestroyed;

		public int minibossCount
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22BE173) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public SummonerController()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22BB9F6) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public void Tick()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22BC42B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public float GetMaxTimeLength()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22BC84B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void TickTimeline()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22BC56F) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public float GetStageTimeMax()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22BCA32) is corrupt (Mismatched instance parameter. Expecting an instance of GameManager, actually {'this' (function parameter, type Assets.Scripts.Game.Spawning.New.SummonerController)}) and cannot be created as IL.");
		}

		private bool AreEventsDisabled()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22BCCEB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void TryAddNewEnemyCard()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x22BD1AF) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void StartEvent(int eventIndex)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22BCF6E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void EventSwarm(TimelineEvent timelineEvent)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22BD90A) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void EventMiniboss(TimelineEvent timelineEvent)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22BDB54) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool CanAddNewEnemyCard()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x22BD334) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public bool IsFinalSwarm()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22BE193) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		private void StartFinalSwarm()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22BCBAC) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void StopFinalSwarm()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22BE3F7) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		private void AddSummoner(BaseSummoner summoner)
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x22BC349) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}

		private void DestroySummoner(BaseSummoner summoner)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22BCDEC) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public List<Enemy> SpawnStageBoss(Vector3 pos)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22BE4DD) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnBossDied(bool isLastStage)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22BE7AB) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		private void TryStopSummoners()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x22BE229) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22BE8AC) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
