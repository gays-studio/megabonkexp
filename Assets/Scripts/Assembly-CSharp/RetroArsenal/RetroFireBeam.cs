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
			beamTransform = base.gameObject.transform;
			if ((bool)textBeamName)
			{
				textBeamName.text = beamLineRendererPrefab[(int)currentBeam].name;
			}
			if ((bool)endOffsetSlider)
			{
				endOffsetSlider.value = beamEndOffset;
			}
			if ((bool)scrollSpeedSlider)
			{
				scrollSpeedSlider.value = textureScrollSpeed;
			}
			CreateBeamObjects();
		}

		private void CreateBeamObjects()
		{
			beamStart = UnityEngine.Object.Instantiate(beamStartPrefab[(int)currentBeam], Vector3.zero, Quaternion.identity, beamTransform);
			beamEnd = UnityEngine.Object.Instantiate(beamEndPrefab[(int)currentBeam], Vector3.zero, Quaternion.identity, beamTransform);
			beam = UnityEngine.Object.Instantiate(beamLineRendererPrefab[(int)currentBeam], Vector3.zero, Quaternion.identity, beamTransform);
			line = beam.GetComponent<LineRenderer>();
			beamStart.SetActive(value: false);
			beamEnd.SetActive(value: false);
			beam.SetActive(value: false);
		}

		private void Update()
		{
		}

		private void UpdateBeam()
		{
			if ((bool)textBeamName)
			{
				textBeamName.text = beamLineRendererPrefab[(int)currentBeam].name;
			}
			UnityEngine.Object.Destroy(beamStart);
			UnityEngine.Object.Destroy(beamEnd);
			UnityEngine.Object.Destroy(beam);
			CreateBeamObjects();
		}

		private void ShootBeamInDir(Vector3 start, Vector3 dir)
		{
			line.SetPosition(0, start);
			beamStart.transform.position = start;
			Vector3 zero = Vector3.zero;
			zero = ((!Physics.Raycast(start, dir, out var hitInfo)) ? (beamTransform.position + dir * 100f) : (hitInfo.point - dir.normalized * beamEndOffset));
			beamEnd.transform.position = zero;
			line.SetPosition(1, zero);
			beamStart.transform.LookAt(beamEnd.transform.position);
			beamEnd.transform.LookAt(beamStart.transform.position);
			float num = Vector3.Distance(start, zero);
			line.sharedMaterial.mainTextureScale = new Vector2(num / textureLengthScale, 1f);
			textureScrollOffset -= Time.deltaTime * textureScrollSpeed;
			if (textureScrollOffset < 0f)
			{
				textureScrollOffset += 1f;
			}
			line.sharedMaterial.mainTextureOffset = new Vector2(textureScrollOffset, 0f);
		}

		public RetroFireBeam()
		{
			beamEndOffset = 1f;
			textureScrollSpeed = 8f;
			textureLengthScale = 3f;
		}
	}
}
