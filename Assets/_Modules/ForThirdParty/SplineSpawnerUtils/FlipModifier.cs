/*
using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace sc.splines.spawner.runtime
{
    [Serializable]
    [Modifier("Flip", "Flip sprite renderers randomly")]
    public sealed class FlipModifier : Modifier
    {
        public float RandomnessFrequency = 10f;

        [BurstCompile]
        private struct Job : IJobParallelFor
        {
            private readonly float _randomnessFrequency;

            [NativeDisableParallelForRestriction]
            private NativeList<SpawnPoint> _spawnPoints;

            public Job(FlipModifier settings, ref NativeList<SpawnPoint> spawnPoints)
            {
                _spawnPoints = spawnPoints;

                _randomnessFrequency = settings.RandomnessFrequency;
            }

            public void Execute(int i)
            {
                var spawnPoint = _spawnPoints[i];

                //Skip any spawn points invalidated
                if (!spawnPoint.isValid) return;

                var context = spawnPoint.context;

                var noiseCoord = (context.noiseCoord) * _randomnessFrequency;
                float noise = Unity.Mathematics.noise.cnoise(noiseCoord);
                float r = noise * 0.5f + 0.5f;
                bool flip = (i / (int)math.max(1, _randomnessFrequency)) % 2 != 0;

                _spawnPoints[i] = spawnPoint;
            }
        }

        public override JobHandle CreateJob(SplineSpawner spawner, ref NativeList<SpawnPoint> spawnPoints)
        {
            var job = new Job(this, ref spawnPoints);

            var jobHandle = job.Schedule(spawnPoints.Length, DEFAULT_BATCHSIZE);

            return jobHandle;
        }
    }
}
*/
