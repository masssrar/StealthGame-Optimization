using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.IO;
using System.Linq;

static class CourseBuild
{
    const string scene="Assets/_3DStealthGame/Tutorial_Demo/Demo_Scenes/DemoScene.unity";
    [MenuItem("Course/1 Enable timing")]
    static void Timing(){ PlayerSettings.enableFrameTimingStats=true; AssetDatabase.SaveAssets(); }

    [MenuItem("Course/2 Build before")]
    static void Before()=>Build("Before", BuildOptions.None);
    [MenuItem("Course/5 Build after")]
    static void After()=>Build("After", BuildOptions.None);
    static void Build(string label,BuildOptions options)
    {
        if(!File.Exists(scene) || EditorUserBuildSettings.activeBuildTarget!=BuildTarget.StandaloneWindows64 ||
            !PlayerSettings.enableFrameTimingStats)
            throw new System.InvalidOperationException("Check DemoScene, Windows x64 and Course/1");
        var scenes=EditorBuildSettings.scenes.Where(x=>x.enabled).Select(x=>x.path).ToArray();
        if(scenes.Length==0 || scenes[0]!=scene) throw new System.Exception("DemoScene must be first");
        string dir="Builds/"+label;
        if(Directory.Exists(dir)) throw new System.Exception("Move existing "+dir+" first");
        Directory.CreateDirectory(dir);
        var report=BuildPipeline.BuildPlayer(scenes,dir+"/Stealth.exe",BuildTarget.StandaloneWindows64,options);
        Debug.Log(label+" "+report.summary.result+" bytes="+report.summary.totalSize);
        if(report.summary.result!=BuildResult.Succeeded) throw new System.Exception("Build failed");
    }
    [MenuItem("Course/3 Disable shadows on selected decorative lights")]
    static void Shadows()
    {
        var lights=Selection.gameObjects.Where(g=>g.scene.path==scene)
            .Select(g=>g.GetComponent<Light>())
            .Where(l=>l && (l.type==LightType.Point || l.type==LightType.Spot)
                && l.lightmapBakeType!=LightmapBakeType.Baked && l.shadows!=LightShadows.None).ToArray();
        if(lights.Length==0){Debug.LogWarning("Select shadow-casting point or spot lights in DemoScene");return;}
        if(!EditorUtility.DisplayDialog("DemoScene","Disable shadows on "+lights.Length+" selected lights?","Apply","Cancel"))return;
        foreach(var light in lights)
        {
            Undo.RecordObject(light,"Disable decorative shadows");
            light.shadows=LightShadows.None;
            PrefabUtility.RecordPrefabInstancePropertyModifications(light);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(light.gameObject.scene);
            Debug.Log("Course shadows off: "+light.name,light);
        }
    }
    [MenuItem("Course/4 Limit selected environment textures")]
    static void Textures()
    {
        var paths=Selection.GetFiltered<Texture2D>(SelectionMode.Assets).Select(t=>AssetDatabase.GetAssetPath(t))
            .Where(p=>p.StartsWith("Assets/")).Distinct().ToArray();
        if(!EditorUtility.DisplayDialog("Standalone",paths.Length+" selected. Limit default textures to 1024 and enable compression?","Apply","Cancel")) return;
        int n=0;
        foreach(string path in paths)
        {
            var t=AssetImporter.GetAtPath(path) as TextureImporter;
            if(!t || t.textureType!=TextureImporterType.Default || t.isReadable || !t.mipmapEnabled) continue;
            var settings=t.GetPlatformTextureSettings("Standalone");
            if(settings.overridden) continue;
            var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if(Mathf.Max(texture.width,texture.height)<=1024) continue;
            settings.name="Standalone";
            settings.overridden=true;
            settings.maxTextureSize=1024;
            settings.format=TextureImporterFormat.Automatic;
            settings.textureCompression=TextureImporterCompression.Compressed;
            t.SetPlatformTextureSettings(settings);
            t.SaveAndReimport();
            Debug.Log("Course texture: "+path);
            n++;
        }
        Debug.Log("Changed textures: "+n);
    }
}
