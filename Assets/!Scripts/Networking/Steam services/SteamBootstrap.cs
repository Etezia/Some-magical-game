using UnityEngine;
using Steamworks;

using static SteamAPIConstants;

public class SteamBootstrap : MonoBehaviour
{
    private static SteamBootstrap instance;
	private bool isInitialized;
	private SteamAPIWarningMessageHook_t steamAPIWarningMessageHook;
	
	private static SteamBootstrap Instance => instance ?? new GameObject("SteamBootstrap").AddComponent<SteamBootstrap>();
	public static bool IsInitialized => Instance.isInitialized;

	private void Awake()
	{
		if (instance != null)
		{
			Destroy(gameObject);
			return;
		}
		
		instance = this;

		var isLaunchedCorrect = CheckIsLaunchCorrect();
		var isInit = Initialize();

		if (!isLaunchedCorrect || !isInit)
			return;
		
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

	private void OnDestroy()
	{
		if (instance == this)
		{
			instance = null;

			if(isInitialized)
			{
				SteamAPI.Shutdown();
				isInitialized = false;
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