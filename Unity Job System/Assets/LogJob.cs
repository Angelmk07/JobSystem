using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

public struct LogJob : IJob
{
    public float input;
    public NativeArray<float> result;

    public void Execute()
    {
        result[0] = Mathf.Log(input);
    }
}