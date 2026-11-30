using System.Collections.Generic;
using UnityEngine;

namespace TheFairyHills.Gameplay
{
    public static class ChapterPause
    {
        private static readonly HashSet<Object> Owners = new HashSet<Object>();
        private static float previousScale;
        public static event System.Action<Object> Acquired;
        public static bool Active => Owners.Count > 0;

        public static void Acquire(Object owner)
        {
            if (Owners.Count == 0) previousScale = Time.timeScale;
            if (Owners.Add(owner))
            {
                Time.timeScale = 0;
                Acquired?.Invoke(owner);
            }
        }

        public static void Release(Object owner)
        {
            if (Owners.Remove(owner) && Owners.Count == 0) Time.timeScale = previousScale;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            if (Active) Time.timeScale = previousScale;
            Owners.Clear();
            Acquired = null;
        }
    }
}