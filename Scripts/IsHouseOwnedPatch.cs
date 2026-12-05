using HarmonyLib;
using DaggerfallWorkshop.Game.Banking;

[HarmonyPatch(typeof(DaggerfallBankManager), "IsHouseOwned")]
public class IsHouseOwnedPatch
{
    public static void Postfix(ref bool __result, int buildingKey)
    {
        int currentRegionIndex = LocationUtility.GetCurrentRegionIndex();
        int currentMapId = LocationUtility.GetCurrentMapID();

        if (buildingKey > 0 && OMHManager.GetOMHManager().CheckForHomeOwnership(buildingKey, currentRegionIndex, currentMapId))
        {
            __result = true;
        }
    }
}
