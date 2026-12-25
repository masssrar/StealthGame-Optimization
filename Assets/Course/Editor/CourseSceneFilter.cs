using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

// Only the temporary player build scene is changed. The editor keeps the lab exercises.
public sealed class CourseSceneFilter : IProcessSceneWithReport
{
    public int callbackOrder => 0;
    public void OnProcessScene(Scene scene, BuildReport report)
    {
        if(report==null || !BuildPipeline.isBuildingPlayer || scene.name!="DemoScene") return;
        int n=0;
        foreach(var root in scene.GetRootGameObjects())
        {
            foreach(var input in root.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if(input && input.GetType().Name=="Lab2TestInput") {input.enabled=false;n++;}
            }
            foreach(var t in root.GetComponentsInChildren<Transform>(true))
            {
                switch(t.name)
                {
                    case "Lab2Manager": case "Lab4_Agent": case "Lab4_GridTest":
                    case "Lab5_Pool": case "Lab5_Benchmark": case "Lab5_LeakTest": case "Lab5_LazyLoader":
                        t.gameObject.SetActive(false);
                        n++;
                        break;
                }
            }
        }
        Debug.Log("Course: isolated lab entries in player build = "+n);
    }
}
