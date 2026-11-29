using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEditor.Build.Reporting;
using UnityEngine;

internal static class SnowZippyRelease
{
    const string Output = "Builds/SnowZippy";

    internal static string[] BuildScenes() => EditorBuildSettings.scenes
        .Where(scene => scene.enabled).Select(scene => scene.path).ToArray();

    internal static HashSet<string> RuntimeDependencies(bool includeDuplicateGroup)
    {
        var roots = new HashSet<string>(BuildScenes(), StringComparer.Ordinal);
        var settings = AddressableAssetSettingsDefaultObject.Settings;
        foreach (var group in settings.groups)
        {
            if (group == null || !includeDuplicateGroup && group.Name == "Duplicate Asset Isolation")
                continue;
            var bundle = group.GetSchema<BundledAssetGroupSchema>();
            if (bundle != null && !bundle.IncludeInBuild) continue;
            var entries = new List<AddressableAssetEntry>();
            group.GatherAllAssets(entries, true, true, false);
            foreach (var entry in entries)
                if (!string.IsNullOrEmpty(entry.AssetPath)) roots.Add(entry.AssetPath);
        }
        foreach (string path in AssetDatabase.GetAllAssetPaths())
            if (path.StartsWith("Assets/", StringComparison.Ordinal) &&
                path.Contains("/Resources/") && !path.Contains("/Editor/") &&
                !AssetDatabase.IsValidFolder(path))
                roots.Add(path);
        roots.UnionWith(AssetDatabase.GetDependencies(roots.ToArray(), true));
        return roots;
    }

    internal static string[] RemoveOrphanedDuplicateEntries()
    {
        var settings = AddressableAssetSettingsDefaultObject.Settings;
        var group = settings.FindGroup("Duplicate Asset Isolation");
        if (group == null) return Array.Empty<string>();
        var used = RuntimeDependencies(false);
        var stale = group.entries.Where(entry => entry.address.StartsWith("Assets/", StringComparison.Ordinal) &&
            !used.Contains(entry.AssetPath)).ToArray();
        string[] removed = stale.Select(entry => entry.AssetPath + "\t" + entry.address).ToArray();
        foreach (var entry in stale) settings.RemoveAssetEntry(entry.guid);
        AssetDatabase.SaveAssets();
        return removed;
    }

    internal static int TrimDisabledTrackArt()
    {
        int removed = 0;
        string backup = "_SnowZippyArchive/Track-prefabs-before-release";
        string[] folder = { FrostlineArt.Pack+"/Prefabs" };
        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", folder))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (PrefabUtility.GetPrefabAssetType(asset) != PrefabAssetType.Regular ||
                !asset.TryGetComponent(out TrackSegment _) ||
                asset.transform.Find("Frostline Visuals") == null)
                continue;
            var contents = PrefabUtility.LoadPrefabContents(path);
            try
            {
                var track = contents.GetComponent<TrackSegment>();
                var unused = track.transform.Cast<Transform>().Where(child => !child.gameObject.activeSelf &&
                    child != track.pathParent && !track.pathParent.IsChildOf(child)).ToArray();
                var filter = track.GetComponent<MeshFilter>();
                var renderer = track.GetComponent<MeshRenderer>();
                bool hiddenMesh = renderer != null && !renderer.enabled &&
                    (renderer.sharedMaterials.Any(material => material != null) || filter != null && filter.sharedMesh != null);
                if (unused.Length == 0 && !hiddenMesh) continue;
                string saved = Path.Combine(backup, path);
                Directory.CreateDirectory(Path.GetDirectoryName(saved));
                if (!File.Exists(saved)) File.Copy(path, saved);
                foreach (var child in unused) UnityEngine.Object.DestroyImmediate(child.gameObject);
                if (hiddenMesh)
                {
                    renderer.sharedMaterials = Array.Empty<Material>();
                    if (filter != null) filter.sharedMesh = null;
                }
                PrefabUtility.SaveAsPrefabAsset(contents, path);
                removed += unused.Length;
            }
            finally { PrefabUtility.UnloadPrefabContents(contents); }
        }
        return removed;
    }

    [MenuItem("SnowZippy/Build WebGL release")]
    public static void Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)
            throw new InvalidOperationException("Stop Play Mode and wait for scripts to finish importing.");
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
            throw new InvalidOperationException("Switch the active build profile to WebGL.");

        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Brotli;
        PlayerSettings.WebGL.decompressionFallback = true;
        Directory.CreateDirectory(Output);
        Directory.CreateDirectory("Logs");
        string status = "Logs/SnowZippy-WebGL-release.txt";
        File.WriteAllText(status, "Building");
        bool previousLayout = ProjectConfigData.GenerateBuildLayout;
        try
        {
            ProjectConfigData.GenerateBuildLayout = true;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = BuildScenes(),
                locationPathName = Output,
                target = BuildTarget.WebGL,
                options = BuildOptions.DetailedBuildReport
            });
            var summary = report.summary;
            File.WriteAllText(status,
                $"{summary.result}\nPlayer bytes: {summary.totalSize}\nTime: {summary.totalTime}\n" +
                $"Warnings: {summary.totalWarnings}\nErrors: {summary.totalErrors}\n{Path.GetFullPath(Output)}");
            if (summary.result != BuildResult.Succeeded)
                Debug.LogError($"SnowZippy WebGL build: {summary.result}. See the Editor log for details.");
        }
        catch (Exception error)
        {
            File.WriteAllText(status, error.ToString());
            throw;
        }
        finally { ProjectConfigData.GenerateBuildLayout = previousLayout; }
    }
}
