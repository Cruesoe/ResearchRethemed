using UIRethemed.Core;
using UnityEngine;
using Verse;

namespace ResearchRethemed
{
    [StaticConstructorOnStartup]
    internal static class Icons
    {
        public static readonly Texture2D Title = CoreWidgets.Icon("flask");

        static Icons()
        {
            Failsafe.Label(Look.Part, "ResearchRethemed_Part");
        }
    }
}
