using HarmonyLib;
using DaggerfallWorkshop.Game.Banking;
using DaggerfallWorkshop.Game.Serialization;

[HarmonyPatch(typeof(DaggerfallBankManager), "AllocateHouseToPlayer")]
public class AllocateHouseToPlayerPatch
{
    public static void Postfix()
    {
        OMHManager manager = OMHManager.GetOMHManager();
        int currentRegionIndex = LocationUtility.GetCurrentRegionIndex();
        HouseData_v1 house = DaggerfallBankManager.Houses[currentRegionIndex];

        manager.AddToOwnedHomes(house);
        manager.ClearBankManagerHouses();
    }
}
