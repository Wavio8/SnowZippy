using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

internal static class SnowZippyAudioAssets
{
    const string Root=FrostlineArt.Root+"/Audio/";
    internal static AudioClip Effect(string name) => AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"Effects/"+name+".ogg");

    static AudioClip Music(string file) => AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"Music/"+file);

    internal static void ConfigurePrefab()
    {
        const string path=FrostlineArt.Pack+"/Prefabs/MusicPlayer.prefab";
        GameObject root=PrefabUtility.LoadPrefabContents(path);
        try
        {
            MusicPlayer player=root.GetComponent<MusicPlayer>();
            MusicPlayer.Stem main=player.stems[0];
            foreach (MusicPlayer.Stem unused in player.stems.Skip(1))
            {
                unused.source.playOnAwake=false;
                unused.source.clip=null;
                unused.source.enabled=false;
            }
            main.clip=Music("Bossa Nova.mp3");
            main.source.clip=main.clip;
            main.startingSpeedRatio=0;
            main.source.loop=true;
            main.source.playOnAwake=false;
            player.stems=new[] {main};
            player.maxVolume=.42f;
            Transform old=player.transform.Find("SnowZippy interface audio");
            if (old!=null) Object.DestroyImmediate(old.gameObject);
            var ui=new GameObject("SnowZippy interface audio",typeof(AudioSource));
            ui.transform.SetParent(player.transform,false);
            player.uiSource=ui.GetComponent<AudioSource>();
            player.uiSource.playOnAwake=false;
            player.uiSource.ignoreListenerPause=true;
            player.uiSource.outputAudioMixerGroup=player.mixer.FindMatchingGroups("SFXUnducked").FirstOrDefault();
            PrefabUtility.SaveAsPrefabAsset(root,path);
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }

    internal static void ConfigureMusic(Scene scene)
    {
        AudioClip lobby=Music("Bossa Nova.mp3");
        AudioClip race=Music("Empacotatron.ogg");
        AudioClip results=Music("Victory.wav");
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (LoadoutState state in root.GetComponentsInChildren<LoadoutState>(true))
                state.menuTheme=lobby;
            foreach (GameState state in root.GetComponentsInChildren<GameState>(true))
                state.gameTheme=race;
            foreach (GameOverState state in root.GetComponentsInChildren<GameOverState>(true))
                state.gameOverTheme=results;
            foreach (MusicPlayer player in root.GetComponentsInChildren<MusicPlayer>(true))
            {
                var oldSources=player.transform.Cast<Transform>().Where(child =>
                    child.name=="SnowZippy interface audio" &&
                    PrefabUtility.GetCorrespondingObjectFromSource(child.gameObject)==null).ToArray();
                foreach (Transform old in oldSources)
                    UnityEngine.Object.DestroyImmediate(old.gameObject);
            }
        }
    }

    internal static void ConfigureBonuses()
    {
        foreach (var pair in new[] {
            ("CoinMagnet","Magnet On"),("Invincibilty","Shield On"),("ScoreMultiplier","Score Boost"),("ExtraLife","Extra Heart")
        })
        {
            string path=FrostlineArt.Pack+"/Prefabs/Powerup/"+pair.Item1+".prefab";
            GameObject root=PrefabUtility.LoadPrefabContents(path);
            try
            {
                root.GetComponent<Consumable>().activatedSound=Effect(pair.Item2);
                PrefabUtility.SaveAsPrefabAsset(root,path);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
    }

    internal static void ConfigureObstacles()
    {
        string[] folders = { FrostlineArt.Pack+"/Prefabs/Themes", FrostlineArt.Root+"/City" };
        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", folders))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!AssetDatabase.LoadAssetAtPath<GameObject>(path).TryGetComponent(out Obstacle _)) continue;
            bool snowman = path.EndsWith("/ObstacleBin.prefab", System.StringComparison.Ordinal);
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                ConfigureObstacleSound(root.GetComponent<Obstacle>(), snowman);
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
    }

    internal static void ConfigureObstacleSound(Obstacle obstacle, bool snowman)
    {
        AudioClip knock = Effect("Impact Wood");
        obstacle.impactedSound = snowman ? Effect("Impact Snow") : knock;
        if (obstacle is PatrollingObstacle patrol)
            patrol.patrollingSound = new[] { knock };
        if (obstacle is Missile missile)
            missile.movingSound = new[] { knock };

        var source = obstacle.GetComponent<AudioSource>();
        var mixer = AssetDatabase.LoadAssetAtPath<UnityEngine.Audio.AudioMixer>(
            FrostlineArt.Pack+"/Audio/Mixers/MainMix.mixer");
        source.outputAudioMixerGroup = mixer.FindMatchingGroups("SFX").First(group => group.name=="SFX");
        source.clip = null;
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = .8f;
    }
}
