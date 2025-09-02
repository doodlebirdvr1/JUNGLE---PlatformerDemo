using Interactions;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractiveButtonDetectionHandler : PersistentDetectionHandler<InteractiveButton>
{
    protected override void Start()
    {
        base.Start();
    }

    public override bool TryDetectAll(out List<InteractiveButton> results)
    {
        return base.TryDetectAll(out results);
    }

    protected override IEnumerator Tick()
    {
        //avoid garbage collection
        WaitForSeconds waitForSeconds = new WaitForSeconds(_detectionFrequency);

        while (_autoDetect)
        {
            yield return waitForSeconds;
            TryDetectAll(out List<InteractiveButton> results);
        }

        _tick = null;
    }
}
