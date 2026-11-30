using System;
using UIRethemed.Core;

namespace ResearchRethemed
{
    internal static class Look
    {
        public const string ResearchOrganizedPackageId = "cruesoe.research.organized";
        public const string Part = "ResearchRethemed.Window";

        // Research: Organized draws its own UI Rethemed look on the same window.
        public static bool DeferToOrganized;

        public static bool On => !DeferToOrganized && !Failsafe.Failed(Part);

        public static void Caught(Exception ex)
        {
            Failsafe.Caught(ex);
            Theme.Reset();
        }
    }
}
