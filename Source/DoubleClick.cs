using System;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace ResearchRethemed
{
    internal static class DoubleClick
    {
        private const float MaxInterval = 0.5f;

        private static readonly AccessTools.FieldRef<MainTabWindow_Research, ResearchProjectDef> SelectedProject =
            AccessTools.FieldRefAccess<MainTabWindow_Research, ResearchProjectDef>("selectedProject");

        private static readonly Action<MainTabWindow_Research, ResearchProjectDef> AttemptBeginResearch =
            AccessTools.MethodDelegate<Action<MainTabWindow_Research, ResearchProjectDef>>(
                AccessTools.Method(typeof(MainTabWindow_Research), "AttemptBeginResearch", new[] { typeof(ResearchProjectDef) }));

        // Lifetime: one research window; cleared when it opens.
        private static ResearchProjectDef? lastProject;
        private static float lastClickAt;

        public static void Reset() => lastProject = null;

        // Runs right after vanilla selects a clicked project card.
        public static void Clicked(MainTabWindow_Research window)
        {
            ResearchProjectDef project = SelectedProject(window);
            float now = Time.realtimeSinceStartup;
            if (project != null && project == lastProject && now - lastClickAt <= MaxInterval)
            {
                lastProject = null;
                if (project.CanStartNow && !Find.ResearchManager.IsCurrentProject(project)) AttemptBeginResearch(window, project);
                return;
            }
            lastProject = project;
            lastClickAt = now;
        }
    }
}
