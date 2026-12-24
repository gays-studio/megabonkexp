using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

namespace RetroArsenal
{
	public class RetroFireBeam : MonoBehaviour
	{
		[Header("Prefabs")]
		public GameObject[] beamLineRendererPrefab;

		public GameObject[] beamStartPrefab;

		public GameObject[] beamEndPrefab;

		private BeamType currentBeam;

		private GameObject beamStart;

		private GameObject beamEnd;

		private GameObject beam;

		private LineRenderer line;

		private Transform beamTransform;

		private float textureScrollOffset;

		[Header("Adjustable Variables")]
		public float beamEndOffset;

		public float textureScrollSpeed;

		public float textureLengthScale;

		[Header("Put Sliders here (Optional)")]
		public Slider endOffsetSlider;

		public Slider scrollSpeedSlider;

		[Header("UI Text object to show beam name")]
		public Text textBeamName;

		private bool isFiringBeam;

		private void Start()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F4B69) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void CreateBeamObjects()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22F4CFB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void Update()
		{
		}

		private void UpdateBeam()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F4F68) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void ShootBeamInDir(Vector3 start, Vector3 dir)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F5082) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.LineRenderer, actually {'this' (function parameter, type RetroArsenal.RetroFireBeam)}) and cannot be created as IL.");
		}

		public RetroFireBeam()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22F554E) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
