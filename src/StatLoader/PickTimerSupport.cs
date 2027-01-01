using System;
using System.Collections;
using System.Reflection;
using HarmonyLib;
using UnboundLib;
using UnityEngine;

namespace StatLoader
{
    /// <summary>
    /// Holds the optional PickTimer mod while the menu is open. When its time runs out it picks a
    /// random card, which fails if no card has been drawn yet.
    /// </summary>
    internal static class PickTimerSupport
    {
        private static MethodInfo start;
        private static MethodInfo cleanup;
        private static FieldInfo display;
        private static bool paused;

        public static void Init()
        {
            Type handler = AccessTools.TypeByName("PickTimer.Util.TimerHandler");
            Type controller = AccessTools.TypeByName("PickTimer.Util.PickTimerController");
            if (handler == null || controller == null) { return; }

            start = AccessTools.Method(handler, "Start");
            cleanup = AccessTools.Method(controller, "Cleanup");
            display = AccessTools.Field(controller, "TimerUi");
        }

        public static void Pause()
        {
            paused = false;
            if (start == null || cleanup == null || display == null) { return; }

            // Only restart a timer that was running.
            if (!(display.GetValue(null) is GameObject timer) || !timer || !timer.activeSelf) { return; }

            Run(cleanup);
            paused = true;
        }

        public static void Resume()
        {
            if (paused && CardChoice.instance && CardChoice.instance.IsPicking) { Run(start); }
            paused = false;
        }

        private static void Run(MethodInfo method)
        {
            try
            {
                Unbound.Instance.StartCoroutine((IEnumerator)method.Invoke(null, new object[] { null }));
            }
            catch (Exception e)
            {
                Plugin.Log.LogError($"PickTimer could not be controlled: {e}");
            }
        }
    }
}
