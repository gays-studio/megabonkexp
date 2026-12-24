using System.Collections.Generic;
using Cpp2IlInjected;
using Rewired.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Rewired.Integration.UnityUI
{
	public abstract class RewiredPointerInputModule : BaseInputModule
	{
		protected class MouseState
		{
			private List<ButtonState> m_TrackedButtons;

			public bool AnyPressesThisFrame()
			{
				throw new AnalysisFailedException("An action of type Implicit4ByteFieldReadAction at (0x21E4288) is corrupt (Local local2 has been stripped out for being unused, so doesn't have a variable.) and cannot be created as IL.");
			}

			public bool AnyReleasesThisFrame()
			{
				throw new AnalysisFailedException("An action of type Implicit4ByteFieldReadAction at (0x21E4338) is corrupt (Local local2 has been stripped out for being unused, so doesn't have a variable.) and cannot be created as IL.");
			}

			public ButtonState GetButtonState(int button)
			{
				throw new AnalysisFailedException("An action of type Implicit4ByteFieldReadAction at (0x21E4409) is corrupt (Local local3 has been stripped out for being unused, so doesn't have a variable.) and cannot be created as IL.");
			}

			public void SetButtonState(int button, PointerEventData.FramePressState stateForMouseButton, PlayerPointerEventData data)
			{
				throw new AnalysisFailedException("An action of type Implicit4ByteFieldReadAction at (0x21E2A16) is corrupt (Local local4 has been stripped out for being unused, so doesn't have a variable.) and cannot be created as IL.");
			}

			public MouseState()
			{
				throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21E41E9) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
			}
		}

		public class MouseButtonEventData
		{
			public PointerEventData.FramePressState buttonState;

			public PlayerPointerEventData buttonData;

			public bool PressedThisFrame()
			{
				throw new AnalysisFailedException("An action of type EqualRegisterSetAction at (0x21E42D7) is corrupt (Missing a comparison argument) and cannot be created as IL.");
			}

			public bool ReleasedThisFrame()
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21E4383) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		protected class ButtonState
		{
			private int m_Button;

			private MouseButtonEventData m_EventData;

			public MouseButtonEventData eventData
			{
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E4544) is corrupt (Return value is missing) and cannot be created as IL.");
				}
				set
				{
					throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21E4554) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
				}
			}

			public int button
			{
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E4563) is corrupt (Return value is missing) and cannot be created as IL.");
				}
				set
				{
				}
			}
		}

		private sealed class UnityInputSource : IMouseInputSource, ITouchInputSource
		{
			private Vector2 m_MousePosition;

			private Vector2 m_MousePositionPrev;

			private int m_LastUpdatedFrame;

			int IMouseInputSource.playerId
			{
				get
				{
					throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E4586) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
				}
			}

			int ITouchInputSource.playerId
			{
				get
				{
					throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E45F6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
				}
			}

			bool IMouseInputSource.enabled
			{
				get
				{
					throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E4636) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
				}
			}

			bool IMouseInputSource.locked
			{
				get
				{
					throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E4676) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
				}
			}

			int IMouseInputSource.buttonCount
			{
				get
				{
					throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E46B6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
				}
			}

			Vector2 IMouseInputSource.screenPosition
			{
				get
				{
					throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E47B6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
				}
			}

			Vector2 IMouseInputSource.screenPositionDelta
			{
				get
				{
					throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E47F6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
				}
			}

			Vector2 IMouseInputSource.wheelDelta
			{
				get
				{
					throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E4846) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
				}
			}

			bool ITouchInputSource.touchSupported
			{
				get
				{
					throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E4886) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
				}
			}

			int ITouchInputSource.touchCount
			{
				get
				{
					throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E48C6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
				}
			}

			bool IMouseInputSource.GetButtonDown(int button)
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E46FA) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}

			bool IMouseInputSource.GetButtonUp(int button)
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E473A) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}

			bool IMouseInputSource.GetButton(int button)
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E477A) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}

			Touch ITouchInputSource.GetTouch(int index)
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E4913) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}

			private void TryUpdate()
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E45C6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}

			public UnityInputSource()
			{
				throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21E07B0) is corrupt (Instance or field is null) and cannot be created as IL.");
			}
		}

		public const int kMouseLeftId = -1;

		public const int kMouseRightId = -2;

		public const int kMouseMiddleId = -3;

		public const int kFakeTouchesId = -4;

		private const int customButtonsStartingId = -2147483520;

		private const int customButtonsMaxCount = 128;

		private const int customButtonsLastId = -2147483392;

		private readonly List<IMouseInputSource> m_MouseInputSourcesList;

		private Dictionary<int, Dictionary<int, PlayerPointerEventData>[]> m_PlayerPointerData;

		private ITouchInputSource m_UserDefaultTouchInputSource;

		private UnityInputSource __m_DefaultInputSource;

		private readonly MouseState m_MouseState;

		private UnityInputSource defaultInputSource
		{
			get
			{
				throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21E076A) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		private IMouseInputSource defaultMouseInputSource
		{
			get
			{
				throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21E07EA) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		protected ITouchInputSource defaultTouchInputSource
		{
			get
			{
				throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21E085A) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		protected virtual bool isMouseSupported
		{
			get
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E11F4) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		protected bool IsDefaultMouse(IMouseInputSource mouse)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21E08CE) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public IMouseInputSource GetMouseInputSource(int playerId, int mouseIndex)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E09BD) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void RemoveMouseInputSource(IMouseInputSource source)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E0BB9) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void AddMouseInputSource(IMouseInputSource source)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E0C93) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public int GetMouseInputSourceCount(int playerId)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21E0DF0) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public ITouchInputSource GetTouchInputSource(int playerId, int sourceIndex)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E0F78) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public void RemoveTouchInputSource(ITouchInputSource source)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E0FF4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void AddTouchInputSource(ITouchInputSource source)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E10B7) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public int GetTouchInputSourceCount(int playerId)
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E1145) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		protected void ClearMouseInputSources()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E1177) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected abstract bool IsDefaultPlayer(int playerId);

		protected bool GetPointerData(int playerId, int pointerIndex, int pointerTypeId, out PlayerPointerEventData data, bool create, PointerEventType pointerEventType)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E14A3) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		private PlayerPointerEventData CreatePointerEventData(int playerId, int pointerIndex, int pointerTypeId, PointerEventType pointerEventType)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21E1895) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		protected void RemovePointerData(PlayerPointerEventData data)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E19AD) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected PlayerPointerEventData GetTouchPointerEventData(int playerId, int touchDeviceIndex, Touch input, out bool pressed, out bool released)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E1A98) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Touch, actually {'this' (function parameter, type Rewired.Integration.UnityUI.RewiredPointerInputModule)}) and cannot be created as IL.");
		}

		protected virtual MouseState GetMousePointerEventData(int playerId, int mouseIndex)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E1DD1) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		protected PlayerPointerEventData GetLastPointerEventData(int playerId, int pointerIndex, int pointerTypeId, bool ignorePointerTypeId, PointerEventType pointerEventType)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E2B18) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		private static bool ShouldStartDrag(Vector2 pressPos, Vector2 currentPos, float threshold, bool useDragThreshold)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E2C85) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected virtual void ProcessMove(PlayerPointerEventData pointerEvent)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E2CDD) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected virtual void ProcessDrag(PlayerPointerEventData pointerEvent)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E2EDA) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override bool IsPointerOverGameObject(int pointerTypeId)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E339E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected void ClearSelection()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E36E5) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override string ToString()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E3B14) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		protected void DeselectIfSelectionChanged(GameObject currentOverGo, BaseEventData pointerEvent)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E3FDA) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		protected void CopyFromTo(PointerEventData from, PointerEventData to)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E2807) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected PointerEventData.FramePressState StateForMouseButton(int playerId, int mouseIndex, int buttonId)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21E28E6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		protected RewiredPointerInputModule()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21E40AE) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
