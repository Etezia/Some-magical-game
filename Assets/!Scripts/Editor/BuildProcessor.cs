using UnityEditor;
using UnityEditor.Callbacks;
using System.IO;

using static Networking.SteamAPIConstants;

public static class BuildProcessor
{
    [PostProcessBuild]
    public static void OnPostprocessBuild(BuildTarget buildTarget, string path)
    {
        var directoryName = Path.GetDirectoryName(path);
        var filePath = Path.Combine(directoryName, IdFileName);

        File.WriteAllText(filePath, SteamAppId.ToString());
    }
}