using System;
using System.IO;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;
using Unity.Profiling;
using Liv.Lck;

public class ServiceLifecycleMemoryTests
{
    private long _startManagedMemory;
    private long _startProcessMemory;
    private ProfilerRecorder _systemMemoryRecorder;
    private ProfilerRecorder _gcMemoryRecorder;
    private GameObject _listener;

    private DateTime _startTime;
    private int _iterations;

    [SetUp]
    public async Task Setup()
    {
        Debug.Log("SETUP");
        _listener = new GameObject();
        _listener.AddComponent<AudioListener>();

        _systemMemoryRecorder.Dispose();
        _gcMemoryRecorder.Dispose();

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
    public async Task CreateAndDestroyService(int iterations)
    {
        Debug.Log("TEST");
        _iterations = iterations;

        Debug.Log("Running test for " + iterations + " iterations");

        await Task.Yield();

        for(int i = 0; i < iterations; i++)
        {
            var managedMemory = _gcMemoryRecorder.LastValue;
            var processMemory = _systemMemoryRecorder.LastValue;

            var gm = new GameObject();
            gm.AddComponent<LckServiceHelper>();

            await Task.Delay(250);

            GameObject.Destroy(gm);

            await Task.Delay(250);

            var endManagedMemory = _gcMemoryRecorder.LastValue;
            var endProcessMemory = _systemMemoryRecorder.LastValue;

            var iterationManagedMemoryDiff = endManagedMemory - managedMemory;
            var iterationProcessMemoryDiff = endProcessMemory - processMemory;

            var totalManagedMemoryDiff = endManagedMemory - _startManagedMemory;
            var totalProcessMemoryDiff = endProcessMemory - _startProcessMemory;

            Debug.Log($"Iteration {i}, Managed Memory Diff: {iterationManagedMemoryDiff/(1024*1024)}MB, Process Memory Diff: {iterationProcessMemoryDiff/(1024*1024)}MB");
            Debug.Log($"Iteration{ i}, Total Managed Memory Diff: {totalManagedMemoryDiff/(1024*1024)}MB, Total Process Memory Diff: {totalProcessMemoryDiff/(1024*1024)}MB");
        }

        await Task.Delay(1000);// wind down
    }
    
    [TearDown]
    public async Task TearDown()
    {
        Debug.Log("TEARDOWN");
        GameObject.Destroy(_listener);

        await Task.Yield();
        
        TimeSpan duration = DateTime.UtcNow - _startTime;

        var endManagedMemory = _gcMemoryRecorder.LastValue;
        var endProcessMemory = _systemMemoryRecorder.LastValue;

        var managedMemoryDiff = endManagedMemory - _startManagedMemory;
        var processMemoryDiff = endProcessMemory - _startProcessMemory;

        Debug.Log($"Duration: {duration.TotalSeconds}");
        Debug.Log($"Managed Memory Diff: {managedMemoryDiff/(1024*1024)}MB");
        Debug.Log($"Process Memory Diff: {processMemoryDiff/(1024*1024)}MB");
        
        // WriteMemoryReport(managedMemoryDiff, processMemoryDiff, _iterations);
        
        Assert.LessOrEqual(endManagedMemory, _startManagedMemory + 1024 * 1024, "Potential memory leak detected!");

    }

    private void WriteMemoryReport(long managedMemoryDiff, long processMemoryDiff, int iterations)
    {
        string path = Path.Combine(Application.persistentDataPath, "ServiceLifecycleReport.csv");
        bool fileExists = File.Exists(path);

        using (StreamWriter writer = new StreamWriter(path, true))
        {
            if (!fileExists) writer.WriteLine("Timestamp,ProcessMemoryDiff,ManagedMemoryDiff,Duration");
            writer.WriteLine($"{DateTime.UtcNow},{processMemoryDiff},{managedMemoryDiff},{iterations}");
        }
    }
}
