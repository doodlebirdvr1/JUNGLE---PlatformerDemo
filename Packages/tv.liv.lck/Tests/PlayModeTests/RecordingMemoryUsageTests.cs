using System;
using System.Collections;
using System.IO;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.SceneManagement;
using UnityEngine.Profiling;
using Unity.Profiling;
using Liv.Lck;

public class RecordingMemoryUsageTests
{
    private long _startManagedMemory;
    private long _startProcessMemory;
    private ProfilerRecorder _systemMemoryRecorder;
    private ProfilerRecorder _gcMemoryRecorder;

    private DateTime _startTime;

    [UnitySetUp]
    public IEnumerator UnitySetUp()
    {
        yield return SceneManager.LoadSceneAsync("Packages/tv.liv.lck/Tests/PlayModeTests/Scenes/RecordingMemoryUsageTests.unity", new LoadSceneParameters(LoadSceneMode.Additive));
    }
    
    [SetUp]
    public async Task Setup()
    {
        _systemMemoryRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "System Used Memory");
        _gcMemoryRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Reserved Memory");

        await Task.Delay(1000); // warmup

        _startManagedMemory = _gcMemoryRecorder.LastValue;
        _startProcessMemory = _systemMemoryRecorder.LastValue;
        _startTime = DateTime.UtcNow;
    }

    [TestCase(30)]
    [TestCase(60)]
    [TestCase(120)]
    [TestCase(300)]
    [TestCase(600)]
    [Test]
    public async Task TestMemoryUsage(int seconds)
    {
        Debug.Log("Running test for " + seconds + " seconds");

        await Task.Yield();

        LckService.GetService().Result.StartRecording();

        await Task.Delay(seconds * 1000);

        LckService.GetService().Result.StopRecording();

        await Task.Delay(1000);// wind down
    }
    
    [TestCase(50)]
    [Test]
    public async Task StartStopMultipleTimes(int iterations)
    {
        Debug.Log("Running test for " + iterations + " iterations");

        await Task.Yield();

        for (int i = 0; i < iterations; i++)
        {
            Debug.Log("Iteration " + i);

            var managedMemory = _gcMemoryRecorder.LastValue;
            var processMemory = _systemMemoryRecorder.LastValue;

            LckService.GetService().Result.StartRecording();

            await Task.Delay(1000);

            LckService.GetService().Result.StopRecording();

            await Task.Delay(500);

            var endManagedMemory = _gcMemoryRecorder.LastValue;
            var endProcessMemory = _systemMemoryRecorder.LastValue;

            var iterationManagedMemoryDiff = endManagedMemory - managedMemory;
            var iterationProcessMemoryDiff = endProcessMemory - processMemory;

            var totalManagedMemoryDiff = endManagedMemory - _startManagedMemory;
            var totalProcessMemoryDiff = endProcessMemory - _startProcessMemory;

            Debug.Log($"Iteration {i}, Managed Memory Diff: {iterationManagedMemoryDiff/(1024*1024)}MB, Process Memory Diff: {iterationProcessMemoryDiff/(1024*1024)}MB");
            Debug.Log($"Iteration{ i}, Total Managed Memory Diff: {totalManagedMemoryDiff/(1024*1024)}MB, Total Process Memory Diff: {totalProcessMemoryDiff/(1024*1024)}MB");
        }
    }

    [TearDown]
    public async Task TearDown()
    {
        await Task.Yield();
        
        TimeSpan duration = DateTime.UtcNow - _startTime;

        var endManagedMemory = _gcMemoryRecorder.LastValue;
        var endProcessMemory = _systemMemoryRecorder.LastValue;

        var managedMemoryDiff = endManagedMemory - _startManagedMemory;
        var processMemoryDiff = endProcessMemory - _startProcessMemory;

        Debug.Log($"Duration: {duration.TotalSeconds}");
        Debug.Log($"Managed Memory Diff: {managedMemoryDiff/(1024*1024)}MB");
        Debug.Log($"Process Memory Diff: {processMemoryDiff/(1024*1024)}MB");
        
        // WriteMemoryReport(managedMemoryDiff, processMemoryDiff, (float)duration.TotalSeconds);

        var unload = SceneManager.UnloadSceneAsync("RecordingMemoryUsageTests");
        
        Assert.LessOrEqual(endManagedMemory, _startManagedMemory + 1024 * 1024, "Potential memory leak detected!");

        _systemMemoryRecorder.Dispose();
        _gcMemoryRecorder.Dispose();

        while (!unload.isDone) await Task.Yield();

        Debug.Log("Teardown complete");
    }

    private void WriteMemoryReport(long managedMemoryDiff, long processMemoryDiff, float duration)
    {
        string path = Path.Combine(Application.persistentDataPath, "MemoryUsageReport.csv");
        bool fileExists = File.Exists(path);

        using (StreamWriter writer = new StreamWriter(path, true))
        {
            if (!fileExists) writer.WriteLine("Timestamp,ProcessMemoryDiff,ManagedMemoryDiff,Duration");
            writer.WriteLine($"{DateTime.UtcNow},{processMemoryDiff},{managedMemoryDiff},{duration}");
        }
    }
}
