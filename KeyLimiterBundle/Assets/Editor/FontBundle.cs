using System.IO;
using UnityEditor;
using UnityEngine;

public static class FontBundle
{
    [MenuItem("Tools/KeyLimiter Font Bundle")]
    public static void Build()
    {
        const string bundleName = "keylimiter_fonts";
        const string outputPath = "AssetBundles";

        static string GetPath(string weight)
            => $"Assets/Fonts/Pretendard-{weight}.ttf";

        Directory.CreateDirectory(outputPath);

        var manifest = BuildPipeline.BuildAssetBundles(
            new BuildAssetBundlesParameters
            {
                outputPath = outputPath,
                targetPlatform = BuildTarget.StandaloneWindows64,
                options = BuildAssetBundleOptions.ChunkBasedCompression,
                bundleDefinitions = new[]
                {
                    new AssetBundleBuild
                    {
                        assetBundleName = bundleName,
                        assetNames = new[]
                        {
                            GetPath("Thin"),
                            GetPath("ExtraLight"),
                            GetPath("Light"),
                            GetPath("Regular"),
                            GetPath("Medium"),
                            GetPath("SemiBold"),
                            GetPath("Bold"),
                            GetPath("ExtraBold"),
                            GetPath("Black")
                        }
                    }
                }
            }
        );

        if (manifest == null)
        {
            Debug.LogError("Font bundle failed");
            return;
        }

        Debug.Log($"Font bundle created: {outputPath}/{bundleName}");
    }
}