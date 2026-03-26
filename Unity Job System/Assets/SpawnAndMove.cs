using UnityEngine;
using UnityEngine.Jobs;
using Unity.Collections;
using Unity.Jobs;

public class SpawnAndMove : MonoBehaviour
{
    public GameObject prefab;
    public int count = 100;
    public float radius = 5f;
    public float speed = 2f;

    private TransformAccessArray transformArray;
    private NativeArray<float> offsets;

    void Start()
    {
        Transform[] transforms = new Transform[count];
        offsets = new NativeArray<float>(count, Allocator.Persistent);

        for (int i = 0; i < count; i++)
        {
            GameObject obj = Instantiate(prefab);

            float angle = (float)i / count * Mathf.PI * 2f;
            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;
            obj.transform.position = new Vector3(x, 0f, z);

            transforms[i] = obj.transform;

            offsets[i] = angle;
        }

        transformArray = new TransformAccessArray(transforms);
    }

    void Update()
    {
        MoveInCircleJob job = new MoveInCircleJob
        {
            time = Time.time,
            radius = radius,
            speed = speed,
            offsets = offsets
        };

        JobHandle handle = job.Schedule(transformArray);
        handle.Complete(); 
    }

    void OnDestroy()
    {
        if (transformArray.isCreated)
            transformArray.Dispose();

        if (offsets.IsCreated)
            offsets.Dispose();
    }
}