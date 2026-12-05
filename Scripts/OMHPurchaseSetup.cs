using DaggerfallConnect;
using DaggerfallConnect.Arena2;
using DaggerfallWorkshop;
using DaggerfallWorkshop.Game;
using DaggerfallWorkshop.Game.Banking;
using System.Collections.Generic;

public class OMHPurchaseSetup
{
    public static List<BuildingSummary> GetHousesForSale()
    {
        List<BuildingSummary> forSale = new List<BuildingSummary>();
        BuildingDirectory buildingDirectory = GameManager.Instance.StreamingWorld.GetCurrentBuildingDirectory();
        if (buildingDirectory)
        {
            List<BuildingSummary> buildings = GetBuildings(buildingDirectory);

            foreach (BuildingSummary building in buildings)
            {
                if (!IsBuildingExcluded(building))
                {
                    forSale.Add(building);
                }
            }

            return forSale;
        } else
        {
            DaggerfallUI.MessageBox((int)TransactionResult.NO_HOUSES_FOR_SALE);
            return forSale;
        }
    }

    /*
     This might need patches for mods that add guild halls in buyable home types.
     */
    private static bool IsBuildingExcluded(BuildingSummary building)
    {
        OMHManager manager = OMHManager.GetOMHManager();
        bool isAlreadyPlayerOwned = manager.CheckForHomeOwnership(building.buildingKey, LocationUtility.GetCurrentRegionIndex(), LocationUtility.GetCurrentMapID());
        /*Vanilla has no check to prevent the player from purchasing a TG or DB guild hall building, which was probably the behavior in classic as well, so I don't know
        if that's intentional.
        I add that check to this mod because this mod makes it easier to accidentally do that, but I suppose I could make a revision that removes it
        or turns it into a mod setting in the mod manager menu.*/
        bool isGuildBuilding = (building.FactionId == (int)FactionFile.FactionIDs.The_Thieves_Guild
                    || building.FactionId == (int)FactionFile.FactionIDs.The_Dark_Brotherhood);
        bool isUsedForQuests = GameManager.Instance.PlayerActivate.IsActiveQuestBuilding(building, true);
        bool isHouse = (building.BuildingType >= DFLocation.BuildingTypes.House1 &&
                         building.BuildingType <= DFLocation.BuildingTypes.House4) || (building.BuildingType == DFLocation.BuildingTypes.HouseForSale);

        return (isAlreadyPlayerOwned || isGuildBuilding || isUsedForQuests || !isHouse);

    }

    private static List<BuildingSummary> GetBuildings(BuildingDirectory buildingDirectory)
    {
        List<BuildingSummary> buildings = new List<BuildingSummary>();
        buildings.AddRange(buildingDirectory.GetBuildingsOfType(DFLocation.BuildingTypes.HouseForSale));
        buildings.AddRange(buildingDirectory.GetBuildingsOfType(DFLocation.BuildingTypes.House1));
        buildings.AddRange(buildingDirectory.GetBuildingsOfType(DFLocation.BuildingTypes.House2));
        buildings.AddRange(buildingDirectory.GetBuildingsOfType(DFLocation.BuildingTypes.House3));
        buildings.AddRange(buildingDirectory.GetBuildingsOfType(DFLocation.BuildingTypes.House4));
        return buildings;
    }
}
