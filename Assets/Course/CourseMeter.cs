using UnityEngine;
using Unity.Profiling;
using System.IO;
using System.Globalization;
using System.Collections;

public sealed class CourseMeter : MonoBehaviour
{
    static double begin;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
        if(Application.isEditor || System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-course")<0) return;
        begin=Time.realtimeSinceStartupAsDouble;
        var go=new GameObject("CourseMeter");
        DontDestroyOnLoad(go);
        go.AddComponent<CourseMeter>();
    }
    ProfilerRecorder calls,batches,gc,used;
    readonly FrameTiming[] timing=new FrameTiming[1];
    static double Clock=>Time.realtimeSinceStartupAsDouble;
    IEnumerator Start()
    {
        int originalScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().handle;
        yield return new WaitForEndOfFrame();
        double first=Clock,load=first-begin;
        calls=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Draw Calls Count");
        batches=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Batches Count");
        gc=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"GC Allocated In Frame");
        used=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"Total Used Memory");
        yield return new WaitForSecondsRealtime(10);
        double start=Clock,cpu=0,gpu=0,dc=0,ba=0,alloc=0,peak=0;
        int frames=0,ncpu=0,ngpu=0;
        ulong last=0;
        while(Clock-start<60)
        {
            FrameTimingManager.CaptureFrameTimings();
            yield return null;
            frames++;
            if(FrameTimingManager.GetLatestTimings(1,timing)>0 && timing[0].frameStartTimestamp!=last)
            {
                last=timing[0].frameStartTimestamp;
                if(timing[0].cpuFrameTime>0){cpu+=timing[0].cpuFrameTime;ncpu++;}
                if(timing[0].gpuFrameTime>0){gpu+=timing[0].gpuFrameTime;ngpu++;}
            }
            if(calls.Valid) dc+=calls.LastValue;
            if(batches.Valid) ba+=batches.LastValue;
            if(gc.Valid) alloc+=gc.LastValue;
            if(used.Valid) peak=System.Math.Max(peak,used.LastValue);
        }
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().handle != originalScene)
        {
            Debug.LogWarning("Course: scene changed, discard run");
            Destroy(gameObject);
            yield break;
        }
        double dt=Clock-start;
        string folder=Path.Combine(Application.persistentDataPath,"Course");
        Directory.CreateDirectory(folder);
        string file=Path.Combine(folder,System.DateTime.UtcNow.ToString("yyyyMMdd-HHmmss")+".csv");
        File.WriteAllText(file,"fps,cpu_ms,gpu_ms,draw,batches,gc_B,peak_MiB,scene_window_ms,first_ms,cpu_samples,gpu_samples,frames\n"+
            string.Join(",",F(frames/dt),F(cpu/ncpu),F(gpu/ngpu),F(dc/frames),F(ba/frames),
            F(alloc/frames),F(peak/1048576),F(load*1000),F(first*1000),ncpu,ngpu,frames));
        Debug.Log("Course CSV "+file);
        Destroy(gameObject);
    }
    static string F(double v)=>v>0 && !double.IsInfinity(v)?v.ToString("F4",CultureInfo.InvariantCulture):"NA";
    void OnDestroy(){calls.Dispose();batches.Dispose();gc.Dispose();used.Dispose();}
}
