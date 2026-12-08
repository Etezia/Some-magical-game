using UnityEngine;

public class NetworkInstanceManager : MonoBehaviour
{
    private static NetworkInstanceManager instance;

	private void Awake()
	{
		print(SteamBootstrap.IsInitialized);

		if (instance != this)
		{
			Destroy(gameObject);
			return;
		}

		instance = this;

		DontDestroyOnLoad(gameObject);		
	}

	private void OnEnable()
	{
		if (instance  == null)
			instance = this;
	}

	private void OnDestroy()
	{
		if (instance == this)
			instance = null;
	}
}
