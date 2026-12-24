using Cpp2IlInjected;
using Rewired;
using Steamworks;
using UnityEngine;

public class PauseHandler : MonoBehaviour
{
	protected Callback<GameOverlayActivated_t> m_GameOverlayActivated;

	public PauseUi pauseUi;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2385C85) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2385E7A) is corrupt (Mismatched instance parameter. Expecting an instance of Steamworks.Callback`1, actually {'this' (function parameter, type PauseHandler)}) and cannot be created as IL.");
	}

	private void OnControllerDisconnected(ControllerStatusChangedEventArgs args)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2385F09) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnGameOverlayActivated(GameOverlayActivated_t pCallback)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23860A4) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
