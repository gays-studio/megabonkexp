using Cpp2IlInjected;
using UnityEngine;

namespace MilkShake
{
	[CreateAssetMenu(fileName = "New Shake Preset", menuName = "MilkShake/Shake Preset")]
	public class ShakePreset : ScriptableObject, IShakeParameters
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
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2202353) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public float Strength
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2202375) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public float Roughness
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2202395) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public float FadeIn
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22023B5) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public float FadeOut
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22023D5) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public Vector3 PositionInfluence
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22023FA) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public Vector3 RotationInfluence
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x220241A) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}
	}
}
