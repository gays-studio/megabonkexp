using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Assets.Scripts.Utility
{
	public static class MyTime
	{
		public static bool paused;

		public static float time;

		public static float deltaTime;

		public static float fixedDeltaTime;

		public static int tick;

		public static int unpauseTick;

		public static float stageTimer;

		public static float runTimer;

		public static float finalSwarmTimer;

		public static float difficultyTimer;

		public static float cryptTimer;

		public static Action<bool> A_Pause;

		public static Action A_Tick;

		public static Action A_TimeScaleChange;

		private static float timescaleTimeRemaining;

		public static float timeScale
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x220DF8B) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public static void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x220E0B8) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public static void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x220E218) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private static void OnNewRunStarted()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x220E354) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		private static void OnNewStageStarted()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x220E4C6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static void Update()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x220E667) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void FixedUpdate()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x220EC7F) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void SetTimeScale(float newTimeScale, float duration)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x220EDBB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void ResetTimeScale()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x220EBBB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void Pause()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x220EEED) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public static void Unpause()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x220E42A) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public static void StartCryptBoss()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x220EF3B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		static MyTime()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x220EFBE) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
