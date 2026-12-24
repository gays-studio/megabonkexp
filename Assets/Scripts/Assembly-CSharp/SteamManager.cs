using System;
using Assets.Scripts.Steam;
using Assets.Scripts.Utility;
using Steamworks;
using UnityEngine;

public class SteamManager : MonoBehaviour
{
	protected static bool initialized;

	protected static SteamManager Instance;

	public static AppId_t APP_ID = new AppId_t(3405340u);

	public static Action A_UpdateComponents;

	public static Action A_Initialized;

	public static ulong steamId;

	public static Action<ulong> A_PlayerInformationArrived;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void InitOnPlayMode()
	{
		initialized = false;
		Instance = null;
	}

	public virtual void Load()
	{
		if (Instance != null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		Instance = this;
		if (initialized)
		{
			throw new Exception("Tried to Initialize the SteamAPI twice in one session!");
		}
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		if (!Packsize.Test())
		{
			Debug.LogError("[Steamworks.NET] Packsize Test returned false, the wrong version of Steamworks.NET is being run in this platform.", this);
		}
		if (!DllCheck.Test())
		{
			Debug.LogError("[Steamworks.NET] DllCheck Test returned false, One or more of the Steamworks binaries seems to be the wrong version.", this);
		}
		if (SteamAPI.RestartAppIfNecessary(AppId_t.Invalid))
		{
			Debug.LogError("[Steamworks.NET] Shutting down because RestartAppIfNecessary returned true. Steam will restart the application.");
			return;
		}
		initialized = SteamAPI.Init();
		if (!initialized)
		{
			Debug.LogError("[Steamworks.NET] SteamAPI_Init() failed. Refer to Valve's documentation or the comment above this line for more information.", this);
			return;
		}
		InitComponents();
		initialized = true;
		steamId = SteamUser.GetSteamID().m_SteamID;
		A_Initialized?.Invoke();
		MyLogger.LogInBuild("Steam initialized");
	}

	protected virtual void OnDestroy()
	{
		if (!(Instance != this))
		{
			Instance = null;
			DestroyComponents();
			if (initialized)
			{
				SteamAPI.Shutdown();
			}
		}
	}

	private void InitComponents()
	{
		SteamTimelineManager.Init();
		SteamStatsManager.Init();
		SteamAchievementsManager.Init();
		SteamRichPresenceManager.Init();
		SteamLeaderboardsManagerNew.Init();
		Callback<PersonaStateChange_t>.Create(OnPersonaStateChange);
	}

	private void DestroyComponents()
	{
		SteamTimelineManager.OnDestroy();
		SteamStatsManager.OnDestroy();
		SteamAchievementsManager.OnDestroy();
		SteamRichPresenceManager.OnDestroy();
		SteamLeaderboardsManagerNew.OnDestroy();
	}

	private void OnPersonaStateChange(PersonaStateChange_t param)
	{
		A_PlayerInformationArrived?.Invoke(param.m_ulSteamID);
	}

	protected virtual void Update()
	{
		if (initialized)
		{
			SteamAPI.RunCallbacks();
			A_UpdateComponents?.Invoke();
		}
	}

	public static bool IsInitialized()
	{
		return initialized;
	}
}
