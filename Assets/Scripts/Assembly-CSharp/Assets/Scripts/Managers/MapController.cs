using System;
using System.Runtime.CompilerServices;
using Assets.Scripts.Game.Other;
using Cpp2IlInjected;

namespace Assets.Scripts.Managers
{
	public class MapController
	{
		private static PlayerInventory inventory;

		public static int index;

		private static bool isFinalBossStage;

		private const string finalBossMapName = "FinalBossMap";

		private static bool reseting;

		public static Action A_NewRunStarted;

		public static RunConfig runConfig;

		private static string mainMenuSceneName;

		public static MapData currentMap
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2256FFB) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2257099) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		public static StageData currentStage
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22570CB) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2257169) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		public static void RestartRun()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22571BF) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public static void StartNewMap(RunConfig newRunConfig)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22571F6) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void TryCleanupInventory()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22573FB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void LoadNextStage()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22574A3) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void LoadFinalStage()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2257793) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static bool IsFirstStage()
		{
			throw new AnalysisFailedException("An action of type EqualRegisterSetAction at (0x22579C3) is corrupt (Missing a comparison argument) and cannot be created as IL.");
		}

		public static int GetStageIndex()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22579EB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static bool IsLastStage()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2257A5D) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static bool IsFinalBossStage()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2257B5B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void TestFinalBoss()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2257BEF) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public static bool IsTierFinalStage()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2257C1B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static PlayerInventory GetPlayerInventory(CharacterData data)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2257CE2) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static bool HasPlayerInventory()
		{
			throw new AnalysisFailedException("An action of type NotEqualRegisterSetAction at (0x2257E03) is corrupt (Missing a comparison argument) and cannot be created as IL.");
		}

		public static void TestMap(MapData mapData, StageData stageData)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2257E40) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void TestMap(RunConfig testConfig)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2258118) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static bool IsMainMenu()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22582DD) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		static MapController()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x225837A) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
