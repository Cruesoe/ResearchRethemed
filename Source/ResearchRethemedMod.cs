using HarmonyLib;
using Verse;

namespace ResearchRethemed
{
    public class ResearchRethemedMod : Mod
    {
        public ResearchRethemedMod(ModContentPack content) : base(content)
        {
            Patches.Apply(new Harmony(content.PackageId));
        }
    }
}
