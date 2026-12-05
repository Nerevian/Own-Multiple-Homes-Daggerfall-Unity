using HarmonyLib;
using System.Collections.Generic;
using DaggerfallWorkshop;
using DaggerfallWorkshop.Game;

[HarmonyPatch(typeof(BuildingDirectory), "GetHousesForSale")]
public class GetHousesForSalePatch
{
    public static void Postfix(ref List<BuildingSummary> __result)
    {
        __result = OMHPurchaseSetup.GetHousesForSale();
    }
}
