using UnityEngine;

public struct BenchmarkPosition
{
    public float X;
    public float Y;
    public float Z;

    public BenchmarkPosition(float x, float y, float z)
    {
        X = x;
        Y = y;
        Z = z;
    }
}

public static class LuaBridgeBenchmark
{
    public static void SetPosition(Transform t, BenchmarkPosition position)
    {
        LuaBridge.SetPosition(t, position.X, position.Y, position.Z);
    }
}