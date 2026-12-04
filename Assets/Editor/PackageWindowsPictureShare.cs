using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;

internal static class PackageWindowsPictureShare
{
    [PostProcessBuild]
    private static void CopyShareDialog(BuildTarget target, string playerPath)
    {
        if (target != BuildTarget.StandaloneWindows && target != BuildTarget.StandaloneWindows64) return;
        string playerData = Path.Combine(Path.GetDirectoryName(playerPath),
            Path.GetFileNameWithoutExtension(playerPath) + "_Data");
        File.Copy("Tools/WindowsShare/SharePicture.exe.bytes", Path.Combine(playerData, "SharePicture.exe"), true);
    }
}
