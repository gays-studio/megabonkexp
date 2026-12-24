using System;
using Cpp2IlInjected;
using Steamworks;
using UnityEngine;

public class SteamManager : MonoBehaviour
{
	protected static bool initialized;

	protected static SteamManager Instance;

	public static AppId_t APP_ID;

	public static Action A_UpdateComponents;

	public static Action A_Initialized;

	public static ulong steamId;

	public static Action<ulong> A_PlayerInformationArrived;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void InitOnPlayMode()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x235D2B2) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public virtual void Load()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x235D39D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected virtual void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x235D8D6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void InitComponents()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x235D7C7) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void DestroyComponents()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x235D98D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnPersonaStateChange(PersonaStateChange_t param)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x235DA11) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected virtual void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x235DAAB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public static bool IsInitialized()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x235DB6B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	static SteamManager()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x235DC01) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
