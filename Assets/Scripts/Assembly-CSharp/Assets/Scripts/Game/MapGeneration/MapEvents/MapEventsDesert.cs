using System.Collections.Generic;
using Cpp2IlInjected;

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

		private float minGapBetweenStorms
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22C16CD) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		public override void Init()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22C17DF) is corrupt (Mismatched instance parameter. Expecting an instance of EffectManager, actually {'this' (function parameter, type Assets.Scripts.Game.MapGeneration.MapEvents.MapEventsDesert)}) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
		}

		public static bool IsActiveStorm()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22C1CE1) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.Il2CppString) and cannot be created as IL.");
		}

		public override void Tick()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22C1D11) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void TickStorms()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22C1E04) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SpawnTumbleWeeds()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22C1F7F) is corrupt (Mismatched instance parameter. Expecting an instance of EffectManager, actually {'this' (function parameter, type Assets.Scripts.Game.MapGeneration.MapEvents.MapEventsDesert)}) and cannot be created as IL.");
		}

		private void StartStorm()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22C1FF0) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		private void StopStorm()
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x22C20EB) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}

		public MapEventsDesert()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22C219F) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
