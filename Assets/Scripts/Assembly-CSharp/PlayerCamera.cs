using System;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using MilkShake;
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
	public enum ECameraState
	{
		Portal = 0,
		Player3rd = 1,
		Player1st = 2,
		Death = 3
	}

	public Vector3 offset3rdPerson = new Vector3(0f, 0.5f, 9.5f);

	private float currentBob;

	private float desiredBob;

	public Shaker shaker;

	private ECameraState cameraState;

	public CameraOutlines cameraOutlines;

	public Camera camera;

	private bool inited;

	public static PlayerCamera Instance;

	private float defaultZ;

	private Transform portal;

	public bool isPortalCameraFocusingPlayer;

	private float currentZ;

	private float maxExtraZoomoutDistance = 15f;

	public bool useCenter;

	public Transform testingTarget;

	public Camera deathCamera;

	public RenderTexture deathRenderTexture;

	private float deathOffset = 4f;

	public static Action<GameObject> A_CameraFadeObjectEnter;

	private float cameraRadius = 1f;

	public float testDist;

	private void Awake()
	{
		TryInit();
	}

	public void TryInit()
	{
		if (!inited)
		{
			inited = true;
			if (Instance != null)
			{
				UnityEngine.Object.Destroy(base.gameObject);
				return;
			}
			Instance = this;
			defaultZ = offset3rdPerson.z;
			currentZ = offset3rdPerson.z;
			PlayerMovement.A_Landed += OnPlayerLanded;
			CurrentSettings.A_SettingUpdated += OnSettingUpdated;
			SetFov((int)SaveManager.Instance.config.cfVideoSettings.fov);
			UpdateZoom();
		}
	}

	private void OnDestroy()
	{
		if (!(Instance != this))
		{
			PlayerMovement.A_Landed -= OnPlayerLanded;
			CurrentSettings.A_SettingUpdated -= OnSettingUpdated;
		}
	}

	private void Start()
	{
		AdjustCameraFar();
	}

	private void AdjustCameraFar()
	{
		camera.farClipPlane = MapController.currentStage.farClipPlane;
	}

	public ECameraState GetCameraState()
	{
		return cameraState;
	}

	private void Update()
	{
		UpdateBob();
		if (cameraState == ECameraState.Portal)
		{
			PortalCamera();
		}
		else if (cameraState == ECameraState.Death)
		{
			DeathCam();
		}
	}

	private void UpdateBob()
	{
		desiredBob = Mathf.Lerp(desiredBob, 0f, Time.deltaTime * 7f);
		currentBob = Mathf.Lerp(currentBob, desiredBob, Time.deltaTime * 12f);
	}

	public void SetCameraState(ECameraState state)
	{
		cameraState = state;
	}

	public void CameraInput(Vector3 playerRotation)
	{
		if (cameraState == ECameraState.Player3rd)
		{
			PlayerCam(playerRotation);
		}
	}

	public void StartPortalCamera(Transform portal)
	{
		isPortalCameraFocusingPlayer = false;
		this.portal = portal;
		base.transform.position = portal.transform.position + portal.forward * 0.25f;
		base.transform.LookAt(portal);
		MyPlayer.Instance.playerInput.SetSpawnDirection(VectorExtensions.XZVector(-portal.forward));
	}

	public void StopPortalCamera()
	{
		cameraState = ECameraState.Player3rd;
	}

	private void PortalCamera()
	{
		if (!isPortalCameraFocusingPlayer && portal != null)
		{
			Vector3 b = portal.position + GetPortalOffsetPosition(portal.forward);
			base.transform.position = Vector3.Lerp(base.transform.position, b, Time.deltaTime * 0.9f);
			base.transform.LookAt(portal);
		}
		else
		{
			base.transform.position = Vector3.Lerp(base.transform.position, GetCameraPosition(), Time.deltaTime * 5f);
			base.transform.rotation = Quaternion.Lerp(base.transform.rotation, Quaternion.Euler(MyPlayer.Instance.playerInput.cameraRotation), Time.deltaTime * 3f);
		}
	}

	public Vector3 GetPortalOffsetPosition(Vector3 portalForward)
	{
		return portalForward * (offset3rdPerson.z + 3f) + Vector3.up * offset3rdPerson.y;
	}

	private void PlayerCam(Vector3 playerRotation)
	{
		base.transform.rotation = Quaternion.Euler(playerRotation);
		base.transform.position = GetCameraPosition();
	}

	public void MovePositionOnly()
	{
		base.transform.position = GetCameraPosition();
	}

	private void DeathCam()
	{
		Vector3 vector = MyPlayer.Instance.transform.position + MyPlayer.Instance.playerRenderer.transform.up * 0.55f;
		Vector3 up = MyPlayer.Instance.transform.up;
		Quaternion b = Quaternion.LookRotation(vector - base.transform.position, up);
		base.transform.rotation = Quaternion.Lerp(base.transform.rotation, b, Time.deltaTime);
		Vector3 b2 = vector + Vector3.up * 4.5f;
		base.transform.position = Vector3.Lerp(base.transform.position, b2, Time.deltaTime * 0.5f);
	}

	private Vector3 GetPlayerHeadPosition()
	{
		if (useCenter)
		{
			return MyPlayer.Instance.transform.position;
		}
		return GameManager.Instance.GetPlayer().head.position + Vector3.down * 0.5f + Vector3.up * offset3rdPerson.y;
	}

	private Vector3 GetCameraPosition()
	{
		Vector3 playerHeadPosition = GetPlayerHeadPosition();
		float num = Get3rdPersonOffset();
		Vector3 vector = playerHeadPosition - base.transform.forward * num;
		Vector3 origin = playerHeadPosition - base.transform.forward * cameraRadius;
		Ray ray = new Ray(origin, (vector - playerHeadPosition).normalized);
		float num2 = (vector - playerHeadPosition).magnitude - cameraRadius;
		RaycastHit[] array = Physics.SphereCastAll(ray, cameraRadius, num2, GameManager.Instance.whatIsCameraCollision);
		float num3 = float.MaxValue;
		for (int i = 0; i < array.Length; i++)
		{
			RaycastHit raycastHit = array[i];
			if (!raycastHit.collider.gameObject.CompareTag("CameraFade") && !raycastHit.collider.gameObject.CompareTag("CameraIgnore") && !raycastHit.collider.gameObject.CompareTag("Ignore") && !raycastHit.collider.isTrigger && !raycastHit.collider.gameObject.CompareTag("Interactable") && raycastHit.distance < num3)
			{
				num = raycastHit.distance;
				num3 = raycastHit.distance;
			}
		}
		CheckFadeObjects(ray, num2, 6f);
		currentZ = Mathf.Lerp(currentZ, num, Time.deltaTime * 30f);
		return playerHeadPosition + Get3rdPersonOffset(currentZ) + GetBobOffset();
	}

	private void CheckFadeObjects(Ray ray, float distance, float radius)
	{
		ray.origin += ray.direction * (radius + 0.25f);
		RaycastHit[] array = Physics.SphereCastAll(ray, radius, distance + radius, GameManager.Instance.whatIsCameraCollision);
		for (int i = 0; i < array.Length; i++)
		{
			RaycastHit raycastHit = array[i];
			if (raycastHit.collider.gameObject.CompareTag("CameraFade"))
			{
				A_CameraFadeObjectEnter?.Invoke(raycastHit.collider.gameObject);
			}
		}
	}

	public void DeathCamera()
	{
		deathRenderTexture = new RenderTexture(Screen.width, Screen.height, 24);
		deathRenderTexture.useMipMap = false;
		deathRenderTexture.autoGenerateMips = false;
		deathRenderTexture.format = RenderTextureFormat.ARGB32;
		deathCamera.targetTexture = deathRenderTexture;
		deathCamera.gameObject.SetActive(true);
		cameraState = ECameraState.Death;
	}

	public void HideDeathCamera()
	{
		deathCamera.gameObject.SetActive(false);
	}

	private void OnPlayerLanded(float fallSpeed)
	{
		if (!(fallSpeed < 6f))
		{
			BobOnce(2f);
		}
	}

	private void BobOnce(float strength = 0.5f)
	{
		desiredBob = strength;
	}

	private Vector3 GetBobOffset()
	{
		return Vector3.down * currentBob;
	}

	private float Get3rdPersonOffset()
	{
		float num = Mathf.Clamp(MyTime.runTimer / 1320f, 0f, 1.5f);
		if (MapController.IsFinalBossStage() && !GameManager.Instance.IsFinalBossDead())
		{
			num *= 0.5f;
		}
		float num2 = maxExtraZoomoutDistance * num;
		float num3 = 0f;
		float fieldOfView = camera.fieldOfView;
		if (fieldOfView < 90f)
		{
			num3 = (fieldOfView - 90f) / -5f;
		}
		else if (fieldOfView > 90f)
		{
			num3 = (fieldOfView - 90f) / -10f;
		}
		return offset3rdPerson.z + num2 + num3;
	}

	private Vector3 Get3rdPersonOffset(float zValue)
	{
		return Vector3.up - base.transform.forward * zValue;
	}

	private void OnSettingUpdated(string name, object oldValue, object newValue)
	{
		if (name == "fov")
		{
			SetFov((int)(float)newValue);
		}
		if (name == "camera_distance")
		{
			SetZoom((float)newValue);
		}
	}

	public void SetFov(int fov)
	{
		camera.fieldOfView = fov;
		deathCamera.fieldOfView = fov;
	}

	public void SetZoom(float ratio)
	{
		UpdateZoom();
	}

	private void UpdateZoom()
	{
		if (!(SaveManager.Instance == null))
		{
			float num = defaultZ + SaveManager.Instance.config.cfVideoSettings.camera_distance;
			currentZ = num;
			offset3rdPerson.z = num;
		}
	}
}
