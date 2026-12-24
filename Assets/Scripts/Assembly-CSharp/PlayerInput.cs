using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Player.Movement;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.UI.Debug;
using Assets.Scripts.Utility;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
	public DetectInteractables detectInteractables;

	private float moveHorizontal;

	private float moveVertical;

	private bool jumping;

	private bool interacting;

	private bool sliding;

	private bool aiming;

	private bool holdingJump;

	private bool holdingWallrun;

	public Vector3 cameraRotation;

	private Vector3 desiredCameraRotation;

	private float cameraSmoothingMin = 0.25f;

	private float cameraSmoothingMax = 0.75f;

	private bool hasWallrunActionBound;

	private string stringMouseX = "Mouse X";

	private string stringMouseY = "Mouse Y";

	private int jumpBufferTicks = 4;

	private int currentJumpBufferTick;

	private void Awake()
	{
		PlayerHealth.A_Died += OnPlayerDied;
		KeyListener.A_MapChanged += OnInputMappingChanged;
	}

	private void OnDestroy()
	{
		PlayerHealth.A_Died -= OnPlayerDied;
		KeyListener.A_MapChanged -= OnInputMappingChanged;
	}

	private void Start()
	{
		hasWallrunActionBound = MyInputManager.IsActionBound(MyInputManager.Wallrun);
	}

	private void Update()
	{
		if (CanInput() && !MyTime.paused && MyTime.tick > MyTime.unpauseTick && !IsConsoleOpen())
		{
			MovementInput();
			RotationInput();
		}
	}

	public static bool IsConsoleOpen()
	{
		if (DebugConsole.Instance != null)
		{
			return DebugConsole.Instance.IsActive();
		}
		return false;
	}

	public Vector3 GetWishDir()
	{
		Quaternion quaternion = Quaternion.Euler(0f, cameraRotation.y, 0f);
		Vector3 vector = quaternion * Vector3.forward;
		Vector3 vector2 = quaternion * Vector3.right;
		return (vector * moveVertical + vector2 * moveHorizontal).normalized;
	}

	private void TestInput()
	{
	}

	private void MovementInput()
	{
		moveHorizontal = 0f;
		moveVertical = 0f;
		moveHorizontal = MyInputManager.GetAxis(MyInputManager.MoveHorizontal);
		moveVertical = MyInputManager.GetAxis(MyInputManager.MoveVertical);
		if (ChallengesTracker.HasChallengeModifier("inverted_controls"))
		{
			moveHorizontal = 0f - moveHorizontal;
			moveVertical = 0f - moveVertical;
		}
		if (MyInputManager.GetButtonDown(MyInputManager.Jump))
		{
			jumping = true;
			currentJumpBufferTick = 0;
		}
		else if (MyInputManager.GetButtonDown(MyInputManager.JumpBhop) && MyPlayer.Instance.playerMovement.CanBhopJump())
		{
			jumping = true;
			currentJumpBufferTick = 0;
		}
		holdingJump = MyInputManager.GetButton(MyInputManager.Jump);
		if (SaveManager.Instance.config.cfControlSettings.hold_crouch == 1)
		{
			if (MyInputManager.GetButton(MyInputManager.Slide))
			{
				sliding = true;
			}
			else
			{
				sliding = false;
			}
		}
		else if (MyInputManager.GetButtonDown(MyInputManager.Slide))
		{
			sliding = !sliding;
		}
		if (MyInputManager.GetButtonDown(MyInputManager.Interact))
		{
			interacting = true;
		}
		if (!MyPlayer.Instance.inventory.weaponInventory.HasAimableWeapon())
		{
			aiming = false;
		}
		else if (SaveManager.Instance.config.cfControlSettings.hold_aim == 1)
		{
			aiming = false;
			if (MyInputManager.GetButton(MyInputManager.Aim))
			{
				aiming = true;
			}
		}
		else if (MyInputManager.GetButtonDown(MyInputManager.Aim))
		{
			aiming = !aiming;
		}
		if (!hasWallrunActionBound)
		{
			holdingWallrun = true;
		}
		else
		{
			holdingWallrun = MyInputManager.GetButton(MyInputManager.Wallrun);
		}
	}

	private void AbilityInput()
	{
	}

	public void SetSpawnDirection(Vector3 direction, float pitch = 0f)
	{
		Vector3 eulerAngles = Quaternion.LookRotation(direction).eulerAngles;
		desiredCameraRotation = new Vector3(pitch, eulerAngles.y, 0f);
		cameraRotation = new Vector3(pitch, eulerAngles.y, 0f);
	}

	public bool IsHoldingJump()
	{
		return MyInputManager.GetButton(MyInputManager.Jump);
	}

	public void RotationInput()
	{
		if (Cursor.lockState != CursorLockMode.None)
		{
			ManualRotation();
			PlayerCamera.Instance.CameraInput(cameraRotation);
		}
		else
		{
			PlayerCamera.Instance.MovePositionOnly();
		}
	}

	private void AutoRotation()
	{
	}

	private void ManualRotation()
	{
		float sensitivity = SaveManager.Instance.config.cfControlSettings.sensitivity;
		float controller_sensitivity = SaveManager.Instance.config.cfControlSettings.controller_sensitivity;
		float num = Input.GetAxis(stringMouseX) * sensitivity;
		float num2 = Input.GetAxis(stringMouseY) * sensitivity;
		float num3 = MyInputManager.GetPlayer().GetAxis(MyInputManager.LookHorizontal) * controller_sensitivity * Time.deltaTime * 50f;
		float num4 = MyInputManager.GetPlayer().GetAxis(MyInputManager.LookVertical) * controller_sensitivity * Time.deltaTime * 50f;
		float num5 = 0f;
		float num6 = 0f;
		if (SaveManager.Instance.config.cfControlSettings.rotate_camera_with_arrow_keys == 1)
		{
			num5 = (Input.GetKey(KeyCode.LeftArrow) ? (-3f) : (Input.GetKey(KeyCode.RightArrow) ? 3f : 0f));
			num6 = (Input.GetKey(KeyCode.UpArrow) ? 3f : (Input.GetKey(KeyCode.DownArrow) ? (-3f) : 0f));
		}
		float num7 = num3 + num + num5;
		if (SaveManager.Instance.config.cfControlSettings.inverted_horizontal_axis == 1)
		{
			num7 = 0f - num7;
		}
		float num8 = num4 - num2 + num6;
		if (SaveManager.Instance.config.cfControlSettings.inverted_vertical_axis == 1)
		{
			num8 = 0f - num8;
		}
		if (ChallengesTracker.HasChallengeModifier("inverted_controls"))
		{
			num7 = 0f - num7;
			num8 = 0f - num8;
		}
		float y = desiredCameraRotation.y + num7;
		float x = Mathf.Clamp(desiredCameraRotation.x + num8, -40f, 75f);
		desiredCameraRotation = new Vector3(x, y, 0f);
		float num9 = cameraSmoothingMin + (cameraSmoothingMax - cameraSmoothingMin) * (1f - GetCameraSmoothing());
		if (GetCameraSmoothing() <= 0f)
		{
			cameraRotation = desiredCameraRotation;
		}
		else
		{
			cameraRotation = Vector3.Lerp(cameraRotation, desiredCameraRotation, Time.deltaTime * num9 * 20f);
		}
	}

	private float GetCameraSmoothing()
	{
		return SaveManager.Instance.config.cfControlSettings.look_smoothing;
	}

	private void FixedUpdate()
	{
		if (!GameManager.Instance.IsPlaying() || MyPlayer.Instance == null || MyPlayer.Instance.playerMovement == null || MyTime.paused)
		{
			return;
		}
		if (!MyPlayer.Instance.IsDead() && !IsMovementDisabled())
		{
			MyPlayer.Instance.playerMovement.SetBetterInput(GetInputState());
		}
		MyPlayer.Instance.playerMovement.MovementTick();
		if (interacting)
		{
			detectInteractables.TryInteract();
		}
		if (currentJumpBufferTick < jumpBufferTicks)
		{
			currentJumpBufferTick++;
			if (currentJumpBufferTick >= jumpBufferTicks)
			{
				jumping = false;
			}
		}
		interacting = false;
	}

	private void OnPlayerDied()
	{
		MyPlayer.Instance.playerMovement.SetBetterInput(default(InputState));
	}

	private InputState GetInputState()
	{
		return new InputState(moveHorizontal, moveVertical, cameraRotation.y, cameraRotation.x, jumping, sliding, holdingJump, holdingWallrun);
	}

	private bool CanInput()
	{
		if (GameManager.Instance.GetPlayer() == null)
		{
			return false;
		}
		if (PlayerCamera.Instance == null)
		{
			return false;
		}
		return PlayerCamera.Instance.GetCameraState() == PlayerCamera.ECameraState.Player3rd;
	}

	private bool IsMovementDisabled()
	{
		return ChallengesTracker.HasChallengeModifier("no_movement");
	}

	public bool IsAiming()
	{
		return aiming;
	}

	private void OnInputMappingChanged()
	{
		hasWallrunActionBound = MyInputManager.IsActionBound(MyInputManager.Wallrun);
	}
}
