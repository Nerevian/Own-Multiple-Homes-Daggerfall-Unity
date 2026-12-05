using HarmonyLib;
using DaggerfallWorkshop.Game.UserInterface;

[HarmonyPatch(typeof(DaggerfallBankingWindow), "SellHouseButton_OnMouseClick")]
public class SellHouseButton_OnMouseClickPatch
{
    //Future mods can add a Postfix() for new functionality.
    public static bool Prefix()
    {
        return false;
    }
}
