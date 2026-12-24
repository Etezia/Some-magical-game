using System;
using System.Diagnostics;

using Object = UnityEngine.Object;
using Debug = UnityEngine.Debug;

public static class ConditionalLogger
{
	private static readonly bool isDebugEnabled =
		Array.Exists(Environment.GetCommandLineArgs(), arg => arg == "--debug");

	public static void DevLog(string msg, Object context = null)
	{
		if (!isDebugEnabled)
			return;
		Debug.Log(msg, context);
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void MsgLog(string msg, Object context = null) => Debug.Log(msg, context);

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void WarningLog(string msg, Object context = null) => Debug.LogWarning(msg, context);

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void ErrorLog(string msg, Object context = null) => Debug.LogError(msg, context);
}