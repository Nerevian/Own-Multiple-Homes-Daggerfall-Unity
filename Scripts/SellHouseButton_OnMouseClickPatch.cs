using HarmonyLib;
using DaggerfallWorkshop.Game.UserInterface;

/*Todo: Delete for next version because this Prefix() is pointless.
DaggerfallBankManager.OwnsHouse always evaluates to false with this mod, so the sell button won't do anything anyway.*/

[HarmonyPatch(typeof(DaggerfallBankingWindow), "SellHouseButton_OnMouseClick")]
public class SellHouseButton_OnMouseClickPatch
{
    //Future mods can add a Postfix() for new functionality.
    public static bool Prefix()
    {
        return false;
    }
}
