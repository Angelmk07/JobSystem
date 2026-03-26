using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Jobs;


public struct MoveInCircleJob : IJobParallelForTransform
{
    public float time;
    public float radius;
    public float speed;

    [ReadOnly] public NativeArray<float> offsets;

    public void Execute(int index, TransformAccess transform)
    {
        float angle = time * speed + offsets[index];

        float x = Mathf.Cos(angle) * radius;
        float z = Mathf.Sin(angle) * radius;

        transform.position = new Vector3(x, 0f, z);
    }
}