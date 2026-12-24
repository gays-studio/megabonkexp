using Rewired;
using Steamworks;
using UnityEngine;

public class PauseHandler : MonoBehaviour
{
	protected Callback<GameOverlayActivated_t> m_GameOverlayActivated;

	public PauseUi pauseUi;

	private void Start()
	{
		if (SteamManager.IsInitialized())
		{
			m_GameOverlayActivated = Callback<GameOverlayActivated_t>.Create(OnGameOverlayActivated);
		}
		ReInput.ControllerDisconnectedEvent += OnControllerDisconnected;
	}

	private void OnDestroy()
	{
		m_GameOverlayActivated?.Dispose();
		ReInput.ControllerDisconnectedEvent -= OnControllerDisconnected;
	}

	private void OnControllerDisconnected(ControllerStatusChangedEventArgs args)
	{
		if (SaveManager.Instance.config.cfControlSettings.pause_on_controller_disconnect != 0 && args.controllerType == ControllerType.Joystick)
		{
			pauseUi.Pause();
		}
	}

	private void OnGameOverlayActivated(GameOverlayActivated_t pCallback)
	{
		if (pCallback.m_bActive != 0)
		{
			pauseUi.Pause();
		}
	}
}
