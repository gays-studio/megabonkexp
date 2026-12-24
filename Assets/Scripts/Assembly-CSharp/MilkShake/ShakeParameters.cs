using System;
using Cpp2IlInjected;
using UnityEngine;

namespace MilkShake
{
	[Serializable]
	public class ShakeParameters : IShakeParameters
	{
		[Header("Shake Type")]
		[SerializeField]
		private ShakeType shakeType;

		[Header("Shake Strength")]
		[SerializeField]
		private float strength;

		[SerializeField]
		private float roughness;

		[Header("Fade")]
		[SerializeField]
		private float fadeIn;

		[SerializeField]
		private float fadeOut;

		[Header("Shake Influence")]
		[SerializeField]
		private Vector3 positionInfluence;

		[SerializeField]
		private Vector3 rotationInfluence;

		public ShakeType ShakeType
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2202273) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public float Strength
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2202295) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public float Roughness
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22022B5) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public float FadeIn
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22022D5) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public float FadeOut
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22022F5) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public Vector3 PositionInfluence
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x220231A) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public Vector3 RotationInfluence
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x220233A) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public ShakeParameters()
		{
		}

		public ShakeParameters(IShakeParameters original)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2201AD4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}
