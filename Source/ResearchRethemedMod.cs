using HarmonyLib;
using Verse;

namespace ResearchRethemed
{
    public class ResearchRethemedMod : Mod
    {
        public ResearchRethemedMod(ModContentPack content) : base(content)
        {
            Look.DeferToOrganized = ModsConfig.IsActive(Look.ResearchOrganizedPackageId);
            Patches.Apply(new Harmony(content.PackageId));
        }
    }
}
