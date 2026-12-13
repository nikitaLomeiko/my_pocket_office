using System;

namespace UnityEngine
{
    public static class Debug
    {
        public static void Log(object message) => Console.WriteLine(message);
        public static void LogError(object message) => Console.WriteLine("ERROR " + message);
        public static void LogWarning(object message) => Console.WriteLine("WARN " + message);
    }

    public static class Mathf
    {
        public static bool Approximately(float a, float b) => Math.Abs(a - b) < 1e-5f;
    }
}

namespace UnityEditor
{
    public sealed class MenuItem : Attribute
    {
        public MenuItem(string path) { }
    }
}
