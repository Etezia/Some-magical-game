using UnityEngine;
using Steamworks;

using static SteamAPIConstants;

public class SteamBootstrap : MonoBehaviour
{
	internal static event System.Action BeforeShutdown;
	private static SteamBootstrap instance;
	private static bool isQuitting;
	private SteamAPIWarningMessageHook_t steamAPIWarningMessageHook;

	private bool isInitialized = false;
	private static bool everInitialized = false;

	private static SteamBootstrap Instance => 
		instance == null && !isQuitting && !everInitialized ? new GameObject("SteamBootstrap").AddComponent<SteamBootstrap>() : instance;
	public static bool IsInitialized => Instance != null && Instance.isInitialized;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetSessionFlags()
	{
		isQuitting = false;
		everInitialized = false;
	}

	private void Awake()
	{
		if (instance != null)
		{
			Destroy(gameObject);
			return;
		}
		
		instance = this;

		if (!CheckIsLaunchCorrect() || !Initialize())
		{
			Destroy(gameObject);
			return;
		}
		
		everInitialized = true;
		DontDestroyOnLoad(gameObject);
	}

	private void OnEnable()
	{
		if (instance == null)
			instance = this;

		if (!isInitialized)
			return;

		if (steamAPIWarningMessageHook == null)
		{
			steamAPIWarningMessageHook = new SteamAPIWarningMessageHook_t(SteamAPIDebugTextHook);
			SteamClient.SetWarningMessageHook(steamAPIWarningMessageHook);
		}
	}

	private void OnApplicationQuit()
	{
		isQuitting = true;
	}

	private void OnDestroy()
	{
		if (instance != this)
			return;

		try
		{
			if (isInitialized)
				BeforeShutdown?.Invoke();
		}
		finally
		{
			instance = null;
			if (isInitialized)
			{
				isInitialized = false;
				SteamAPI.Shutdown();
				Debug.Log("Steam API shutdown completed");
			}
		}
	}

	private void Update()
	{
		if (!isInitialized)
			return;

		SteamAPI.RunCallbacks();
	}

	private bool Initialize()
	{
		var initResult = SteamAPI.InitEx(out var outSteamErrMsg);

		if (initResult == ESteamAPIInitResult.k_ESteamAPIInitResult_OK)
			isInitialized = true;
		else
			isInitialized = false;

		if (!isInitialized)
		{
			Debug.LogError($"{initResult.ToString()}\n{outSteamErrMsg}", this);
			Debug.LogError("[Steamworks.NET] SteamAPI_Init() failed. Refer to Valve's documentation or the comment above this line for more information.", this);
			return false;
		}

		return true;
	}

	private bool CheckIsLaunchCorrect()
	{
		try
		{
			if (SteamAPI.RestartAppIfNecessary((AppId_t)SteamAppId))
			{
				Application.Quit();
				return false;
			}
		}
		catch (System.DllNotFoundException ex)
		{
			Debug.LogError("[Steamworks.NET] Could not load [lib]steam_api.dll/so/dylib. It's likely not in the correct location. Refer to the README for more details.\n" + ex, this);
			return false;
		}

		if (!Packsize.Test())
		{
			Debug.LogError("[Steamworks.NET] Packsize Test returned false, the wrong version of Steamworks.NET is being run in this platform.", this);
			return false;
		}

		if (!DllCheck.Test())
		{
			Debug.LogError("[Steamworks.NET] DllCheck Test returned false, One or more of the Steamworks binaries seems to be the wrong version.", this);
			return false;
		}

		return true;
	}

	private static void SteamAPIDebugTextHook(int nSeverity, System.Text.StringBuilder pchDebugText)
	{
		Debug.LogWarning(pchDebugText);
	}
}