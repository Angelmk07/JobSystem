using UnityEngine;
using UnityEngine.Jobs;
using Unity.Collections;
using Unity.Jobs;

public class SpawnAndMove2 : MonoBehaviour
{
    public GameObject prefab;
    public int count = 100;
    public float radius = 5f;
    public float speed = 2f;

    public float interval = 2f;

    private TransformAccessArray transformArray;
    private NativeArray<float> offsets;

    private NativeArray<float> timers;
    private NativeArray<float> results;

    void Start()
    {
        Transform[] transforms = new Transform[count];

        offsets = new NativeArray<float>(count, Allocator.Persistent);
        timers = new NativeArray<float>(count, Allocator.Persistent);
        results = new NativeArray<float>(count, Allocator.Persistent);

        for (int i = 0; i < count; i++)
        {
            GameObject obj = Instantiate(prefab);

            float angle = (float)i / count * Mathf.PI * 2f;

            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;

            obj.transform.position = new Vector3(x, 0f, z);

            transforms[i] = obj.transform;
            offsets[i] = angle;

            timers[i] = Random.Range(0f, interval);
        }

        transformArray = new TransformAccessArray(transforms);
    }

    void Update()
    {
        MoveInCircleJob moveJob = new MoveInCircleJob
        {
            time = Time.time,
            radius = radius,
            speed = speed,
            offsets = offsets
        };

        JobHandle moveHandle = moveJob.Schedule(transformArray);

        for (int i = 0; i < count; i++)
        {
            timers[i] += Time.deltaTime;

            if (timers[i] >= interval)
            {
                timers[i] = 0f;

                float randomValue = Random.Range(1f, 100f);

                NativeArray<float> tempResult = new NativeArray<float>(1, Allocator.TempJob);

                LogJob logJob = new LogJob
                {
                    input = randomValue,
                    result = tempResult
                };

                JobHandle logHandle = logJob.Schedule();
                logHandle.Complete();

                results[i] = tempResult[0];

                tempResult.Dispose();

                Debug.Log($"Object {i}: log({randomValue}) = {results[i]}");
            }
        }

        moveHandle.Complete();
    }

    void OnDestroy()
    {
        if (transformArray.isCreated) transformArray.Dispose();
        if (offsets.IsCreated) offsets.Dispose();
        if (timers.IsCreated) timers.Dispose();
        if (results.IsCreated) results.Dispose();
    }
}