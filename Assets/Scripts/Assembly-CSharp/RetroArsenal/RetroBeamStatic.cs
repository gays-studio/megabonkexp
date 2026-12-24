using Assets.Scripts.Utility;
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
			SpawnBeam();
			originalWidth = line.startWidth;
			customWidth = originalWidth * widthMultiplier;
		}

		private void FixedUpdate()
		{
			if ((bool)beam)
			{
				line.SetPosition(0, base.transform.position);
				Vector3 zero = Vector3.zero;
				if (beamCollides && Physics.Raycast(base.transform.position, base.transform.forward, out var hitInfo))
				{
					zero = hitInfo.point - base.transform.forward * beamEndOffset;
					if (Vector3.Distance(base.transform.position, zero) > beamLength)
					{
						zero = base.transform.position + base.transform.forward * beamLength;
					}
				}
				else
				{
					zero = base.transform.position + base.transform.forward * beamLength;
				}
				line.SetPosition(1, zero);
				beamStart.transform.position = base.transform.position;
				beamStart.transform.LookAt(zero);
				beamEnd.transform.position = zero;
				beamEnd.transform.LookAt(beamStart.transform.position);
				float num = Vector3.Distance(base.transform.position, zero);
				line.material.mainTextureScale = new Vector2(num / textureLengthScale, 1f);
				line.material.mainTextureOffset -= new Vector2(Time.deltaTime * textureScrollSpeed, 0f);
			}
			if (pulseExpanding)
			{
				lerpValue += Time.deltaTime * pulseSpeed;
			}
			else
			{
				lerpValue -= Time.deltaTime * pulseSpeed;
			}
			if (lerpValue >= 1f)
			{
				pulseExpanding = false;
				lerpValue = 1f;
			}
			else if (lerpValue <= 0f)
			{
				pulseExpanding = true;
				lerpValue = 0f;
			}
			float num2 = Mathf.Lerp(originalWidth, customWidth, Mathf.Sin(lerpValue * Mathf.PI));
			line.startWidth = num2;
			line.endWidth = num2;
		}

		public void SpawnBeam()
		{
			if ((bool)beamLineRendererPrefab)
			{
				beam = UnityEngine.Object.Instantiate(beamLineRendererPrefab);
				beam.transform.position = base.transform.position;
				beam.transform.parent = base.transform;
				beam.transform.rotation = base.transform.rotation;
				line = beam.GetComponent<LineRenderer>();
				line.useWorldSpace = true;
				line.positionCount = 2;
				beamStart = (beamStartPrefab ? UnityEngine.Object.Instantiate(beamStartPrefab, beam.transform) : null);
				beamEnd = (beamEndPrefab ? UnityEngine.Object.Instantiate(beamEndPrefab, beam.transform) : null);
			}
			else
			{
				MyLogger.LogError("A prefab with a line renderer must be assigned to the `beamLineRendererPrefab` field in the RetroArsenalBeamStatic script on " + base.gameObject.name);
			}
		}

		public RetroBeamStatic()
		{
			beamCollides = true;
			beamLength = 100f;
			textureLengthScale = 1f;
			widthMultiplier = 1.5f;
			pulseSpeed = 1f;
			pulseExpanding = true;
		}
	}
}
