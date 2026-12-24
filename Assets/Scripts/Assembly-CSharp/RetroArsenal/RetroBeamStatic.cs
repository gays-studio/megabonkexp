using Cpp2IlInjected;
using UnityEngine;

namespace RetroArsenal
{
	public class RetroBeamStatic : MonoBehaviour
	{
		[Header("Prefabs")]
		public GameObject beamLineRendererPrefab;

		public GameObject beamStartPrefab;

		public GameObject beamEndPrefab;

		private GameObject beamStart;

		private GameObject beamEnd;

		private GameObject beam;

		private LineRenderer line;

		[Header("Beam Options")]
		public bool beamCollides;

		public float beamLength;

		public float beamEndOffset;

		public float textureScrollSpeed;

		public float textureLengthScale;

		[Header("Width Pulse Options")]
		public float widthMultiplier;

		private float customWidth;

		private float originalWidth;

		private float lerpValue;

		public float pulseSpeed;

		private bool pulseExpanding;

		private void Start()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22F9A50) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void FixedUpdate()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F9E0A) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public void SpawnBeam()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F9AEB) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public RetroBeamStatic()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22FA4A0) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
