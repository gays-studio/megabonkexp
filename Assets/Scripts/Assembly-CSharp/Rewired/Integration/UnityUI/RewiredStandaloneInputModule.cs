using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using Rewired.Components;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;

namespace Rewired.Integration.UnityUI
{
	[AddComponentMenu("Rewired/Rewired Standalone Input Module")]
	public sealed class RewiredStandaloneInputModule : RewiredPointerInputModule
	{
		[Serializable]
		public class PlayerSetting
		{
			public int playerId;

			public List<Rewired.Components.PlayerMouse> playerMice;

			public PlayerSetting()
			{
				throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21EABF9) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
			}

			private PlayerSetting(PlayerSetting other)
			{
				throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21EACD3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
			}

			public PlayerSetting Clone()
			{
				throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21EAF0D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
			}
		}

		private const string DEFAULT_ACTION_MOVE_HORIZONTAL = "UIHorizontal";

		private const string DEFAULT_ACTION_MOVE_VERTICAL = "UIVertical";

		private const string DEFAULT_ACTION_SUBMIT = "UISubmit";

		private const string DEFAULT_ACTION_CANCEL = "UICancel";

		[Tooltip("(Optional) Link the Rewired Input Manager here for easier access to Player ids, etc.")]
		[SerializeField]
		private InputManager_Base rewiredInputManager;

		[SerializeField]
		[Tooltip("Use all Rewired game Players to control the UI. This does not include the System Player. If enabled, this setting overrides individual Player Ids set in Rewired Player Ids.")]
		private bool useAllRewiredGamePlayers;

		[SerializeField]
		[Tooltip("Allow the Rewired System Player to control the UI.")]
		private bool useRewiredSystemPlayer;

		[SerializeField]
		[Tooltip("A list of Player Ids that are allowed to control the UI. If Use All Rewired Game Players = True, this list will be ignored.")]
		private int[] rewiredPlayerIds;

		[SerializeField]
		[Tooltip("Allow only Players with Player.isPlaying = true to control the UI.")]
		private bool usePlayingPlayersOnly;

		[SerializeField]
		[Tooltip("Player Mice allowed to interact with the UI. Each Player that owns a Player Mouse must also be allowed to control the UI or the Player Mouse will not function.")]
		private List<Rewired.Components.PlayerMouse> playerMice;

		[SerializeField]
		[Tooltip("Makes an axis press always move only one UI selection. Enable if you do not want to allow scrolling through UI elements by holding an axis direction.")]
		private bool moveOneElementPerAxisPress;

		[SerializeField]
		[Tooltip("If enabled, Action Ids will be used to set the Actions. If disabled, string names will be used to set the Actions.")]
		private bool setActionsById;

		[SerializeField]
		[Tooltip("Id of the horizontal Action for movement (if axis events are used).")]
		private int horizontalActionId;

		[SerializeField]
		[Tooltip("Id of the vertical Action for movement (if axis events are used).")]
		private int verticalActionId;

		[SerializeField]
		[Tooltip("Id of the Action used to submit.")]
		private int submitActionId;

		[SerializeField]
		[Tooltip("Id of the Action used to cancel.")]
		private int cancelActionId;

		[SerializeField]
		[Tooltip("Name of the horizontal axis for movement (if axis events are used).")]
		private string m_HorizontalAxis;

		[SerializeField]
		[Tooltip("Name of the vertical axis for movement (if axis events are used).")]
		private string m_VerticalAxis;

		[SerializeField]
		[Tooltip("Name of the action used to submit.")]
		private string m_SubmitButton;

		[SerializeField]
		[Tooltip("Name of the action used to cancel.")]
		private string m_CancelButton;

		[SerializeField]
		[Tooltip("Number of selection changes allowed per second when a movement button/axis is held in a direction.")]
		private float m_InputActionsPerSecond;

		[SerializeField]
		[Tooltip("Delay in seconds before vertical/horizontal movement starts repeating continouously when a movement direction is held.")]
		private float m_RepeatDelay;

		[SerializeField]
		[Tooltip("Allows the mouse to be used to select elements.")]
		private bool m_allowMouseInput;

		[SerializeField]
		[Tooltip("Allows the mouse to be used to select elements if the device also supports touch control.")]
		private bool m_allowMouseInputIfTouchSupported;

		[SerializeField]
		[Tooltip("Allows touch input to be used to select elements.")]
		private bool m_allowTouchInput;

		[SerializeField]
		[Tooltip("Deselects the current selection on mouse/touch click when the pointer is not over a selectable object.")]
		private bool m_deselectIfBackgroundClicked;

		[SerializeField]
		[Tooltip("Deselects the current selection on mouse/touch click before selecting the next object.")]
		private bool m_deselectBeforeSelecting;

		[SerializeField]
		[FormerlySerializedAs("m_AllowActivationOnMobileDevice")]
		[Tooltip("Forces the module to always be active.")]
		private bool m_ForceModuleActive;

		[NonSerialized]
		private int[] playerIds;

		private bool recompiling;

		[NonSerialized]
		private bool isTouchSupported;

		[NonSerialized]
		private double m_PrevActionTime;

		[NonSerialized]
		private Vector2 m_LastMoveVector;

		[NonSerialized]
		private int m_ConsecutiveMoveCount;

		[NonSerialized]
		private bool m_HasFocus;

		public InputManager_Base RewiredInputManager
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E4987) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("No IL was generated.");
			}
		}

		public bool UseAllRewiredGamePlayers
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E49A6) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21E49C3) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		public bool UseRewiredSystemPlayer
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E5046) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21E5063) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		public int[] RewiredPlayerIds
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E50A4) is corrupt (Mismatched instance parameter. Expecting an instance of System.Array, actually {'this' (function parameter, type Rewired.Integration.UnityUI.RewiredStandaloneInputModule)}) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E511D) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		public bool UsePlayingPlayersOnly
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E51B6) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public List<Rewired.Components.PlayerMouse> PlayerMice
		{
			get
			{
				throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21E5210) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21E5289) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
			}
		}

		public bool MoveOneElementPerAxisPress
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E52F6) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public bool allowMouseInput
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E5316) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public bool allowMouseInputIfTouchSupported
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E5336) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public bool allowTouchInput
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E5356) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public bool deselectIfBackgroundClicked
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E5376) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		private bool deselectBeforeSelecting
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E5396) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public bool SetActionsById
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E53B6) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21E53C9) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		public int HorizontalActionId
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E53E6) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E541B) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		public int VerticalActionId
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E5576) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E55AB) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		public int SubmitActionId
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E5706) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E573B) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		public int CancelActionId
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E5896) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E58CB) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		protected override bool isMouseSupported
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E5A24) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}
		}

		private bool isTouchAllowed
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E5A66) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[Obsolete("allowActivationOnMobileDevice has been deprecated. Use forceModuleActive instead")]
		public bool allowActivationOnMobileDevice
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E5A76) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public bool forceModuleActive
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E5A96) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public float inputActionsPerSecond
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E5AB8) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public float repeatDelay
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E5AD8) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public string horizontalAxis
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E5AF7) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E5B33) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
			}
		}

		public string verticalAxis
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E5C07) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E5C43) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
			}
		}

		public string submitButton
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E5D17) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E5D53) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
			}
		}

		public string cancelButton
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E5E27) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E5E63) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
			}
		}

		private RewiredStandaloneInputModule()
		{
			throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x21E5FAA) is corrupt (Missing created local or type of array) and cannot be created as IL.");
		}

		protected override void Awake()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21E6125) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void UpdateModule()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E6492) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override bool IsModuleSupported()
		{
			return true;
		}

		public override bool ShouldActivateModule()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E6763) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public override void ActivateModule()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21E723B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void DeactivateModule()
		{
			base.DeactivateModule();
			ClearSelection();
		}

		public override void Process()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E7315) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool ProcessTouchEvents()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E7CDA) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void ProcessTouchPress(PointerEventData pointerEvent, bool pressed, bool released)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E8270) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool SendSubmitEventToSelectedObject()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E79FF) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private Vector2 GetRawMoveVector()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21E8DCA) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool SendMoveEventToSelectedObject()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E7634) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void CheckButtonOrKeyMovement(out bool downHorizontal, out bool downVertical)
		{
			throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x21E9236) is corrupt (FieldRead is null) and cannot be created as IL.");
		}

		private void ProcessMouseEvents()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E8081) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void ProcessMouseEvent(int playerId, int pointerIndex)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E9412) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool SendUpdateEventToSelectedObject()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E74D3) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void ProcessMousePress(MouseButtonEventData data)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E984C) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void HandleMouseTouchDeselectionOnSelectionChanged(GameObject currentOverGo, BaseEventData pointerEvent)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E8BFF) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnApplicationFocus(bool hasFocus)
		{
		}

		private bool ShouldIgnoreEventsOnNoFocus()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E661B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected override void OnDestroy()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21EA0C8) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		protected override bool IsDefaultPlayer(int playerId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21EA1A3) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void InitializeRewired()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E626B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SetupRewiredVars()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E49FD) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SetUpRewiredPlayerMice()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21EA88C) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SetUpRewiredActions()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21EA496) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool GetButton(Player player, int actionId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E91A8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool GetButtonDown(Player player, int actionId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E6DF8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool GetNegativeButton(Player player, int actionId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E91C8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool GetNegativeButtonDown(Player player, int actionId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E6E18) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private float GetAxis(Player player, int actionId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E6E38) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void CheckEditorRecompile()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E655A) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnEditorRecompile()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21EAA64) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		private void ClearRewiredVars()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21EAADE) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool DidAnyMouseMove()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E6EA0) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool GetMouseButtonDownOnAnyMouse(int buttonIndex)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E7084) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnRewiredInitialized()
		{
			InitializeRewired();
		}

		private void OnRewiredShutDown()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21EAB5E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}
