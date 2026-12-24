using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace MilkShake
{
	[Serializable]
	public class ShakeInstance
	{
		public ShakeParameters ShakeParameters;

		public float StrengthScale;

		public float RoughnessScale;

		public bool RemoveWhenStopped;

		private int baseSeed;

		private float seed1;

		private float seed2;

		private float seed3;

		private float noiseTimer;

		private float fadeTimer;

		private float fadeInTime;

		private float fadeOutTime;

		private float pauseTimer;

		private float pauseFadeTime;

		private int lastUpdatedFrame;

		public ShakeState State
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2201793) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public bool IsPaused
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22017B3) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public bool IsFinished
		{
			get
			{
				throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x22017D4) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		public float CurrentStrength
		{
			get
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22017F8) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		public float CurrentRoughness
		{
			get
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2201818) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		public ShakeInstance(int? seed = null)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x220187F) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public ShakeInstance(IShakeParameters shakeData, int? seed = null)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x220196E) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public ShakeResult UpdateShake(float deltaTime)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2201E06) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public void Start(float fadeTime)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22021B5) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public void Stop(float fadeTime, bool removeWhenStopped)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2202199) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public void Pause(float fadeTime)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22021C0) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public void Resume(float fadeTime)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22021E0) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public void TogglePaused(float fadeTime)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2202204) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private Vector3 getPositionShake()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2202005) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		private Vector3 getRotationShake()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22020E9) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		private float getNoise(float x, float y)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2202243) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}
	}
}
