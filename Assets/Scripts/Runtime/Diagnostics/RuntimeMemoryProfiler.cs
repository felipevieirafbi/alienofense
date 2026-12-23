using System;
using UnityEngine.Profiling;

namespace ChronoCoalition.Runtime.Diagnostics
{
    public struct MemoryProfileSnapshot
    {
        public float TotalAllocatedMb;
        public float TotalReservedMb;
        public float MonoUsedMb;
        public float GcManagedMb;
        public int GcGen0Delta;
    }

    public static class RuntimeMemoryProfiler
    {
        private const float BytesToMb = 1f / (1024f * 1024f);

        public static int BeginGcGen0Marker()
        {
            return GC.CollectionCount(0);
        }

        public static MemoryProfileSnapshot Capture(int startGen0Count)
        {
            int endGen0 = GC.CollectionCount(0);
            return new MemoryProfileSnapshot
            {
                TotalAllocatedMb = Profiler.GetTotalAllocatedMemoryLong() * BytesToMb,
                TotalReservedMb = Profiler.GetTotalReservedMemoryLong() * BytesToMb,
                MonoUsedMb = Profiler.GetMonoUsedSizeLong() * BytesToMb,
                GcManagedMb = GC.GetTotalMemory(false) * BytesToMb,
                GcGen0Delta = endGen0 >= startGen0Count ? (endGen0 - startGen0Count) : 0
            };
        }
    }
}
