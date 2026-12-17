using System.Collections.Generic;
using System.Linq;
using DaggerfallWorkshop.Game;
using DaggerfallWorkshop.Game.Banking;
using DaggerfallWorkshop.Game.Serialization;

/*I'd like some functions of OMHManager to be more easily accessed, like via an API, for other mod authors to work with and make patches for this mod,
but I decided to stick with what works and leave that idea for later.*/
public class OMHManager
{
    private static readonly OMHManager manager = new OMHManager();
    private Dictionary<int, List<HouseData_v1>> ownedHomesByMapID = new Dictionary<int, List<HouseData_v1>>();

    private OMHManager() { }

    public Dictionary<int, List<HouseData_v1>> GetOwnedHomesDict() => ownedHomesByMapID;

    public void SetOwnedHomesDict(Dictionary<int, List<HouseData_v1>> dict)
    {
        ownedHomesByMapID = dict;
    }

    public static OMHManager GetOMHManager()
    {
        return manager;
    }

    public void VanillaHomeCheck()
    {
        //The distinction between "house" for DaggerfallBankManager data.Houses[] data and "home" for OMHManager data was intentional.
        foreach (HouseData_v1 house in DaggerfallBankManager.Houses)
        {
            if (house.buildingKey > 0 &&
                !CheckForHomeOwnership(house.buildingKey,
                house.regionIndex,
                house.mapID))
            {
                AddToOwnedHomes(house);
            }
        }

        ClearBankManagerHouses();
    }

    public void AddToOwnedHomes(HouseData_v1 house)
    {
        //Deep copy is required:
        HouseData_v1 modHomeData = new HouseData_v1
        {
            buildingKey = house.buildingKey,
            location = house.location,
            mapID = house.mapID,
            regionIndex = house.regionIndex
        };

        List<HouseData_v1> homesAtMapId = new List<HouseData_v1>();

        if (HasAHomeAtMapID(house.mapID))
        {
            homesAtMapId = ownedHomesByMapID[house.mapID];
        } else
        {
            ownedHomesByMapID.Add(house.mapID, homesAtMapId);
        }

        homesAtMapId.Add(modHomeData);
    }

    public bool CheckForHomeOwnership(int buildingKey, int regionIndex, int mapID)
    {
        bool owned = false;

        if (HasAHomeAtMapID(mapID))
        {
            foreach (HouseData_v1 ownedHome in ownedHomesByMapID[mapID])
            {
                if (ownedHome.buildingKey == buildingKey && ownedHome.regionIndex == regionIndex && ownedHome.mapID == mapID)
                {
                    owned = true;
                    break;
                }
            }
        }

        return owned;
    }

    public bool IsInOwnedHome()
    {
        PlayerEnterExit playerEnterExit = GameManager.Instance.PlayerEnterExit;
        if (playerEnterExit.IsPlayerInsideBuilding)
        {
            int currentBuildingKey = playerEnterExit.BuildingDiscoveryData.buildingKey;
            int currentRegionIndex = LocationUtility.GetCurrentRegionIndex();
            int currentMapID = LocationUtility.GetCurrentMapID();

            return CheckForHomeOwnership(currentBuildingKey, currentRegionIndex, currentMapID);
        }
        else { return false; }
    }

    /*
     The very first time DFU loads the game after being opened, it builds the interior scene before interacting with mods.
     This creates a case where NPCs repopulate player-owned homes if the player saves inside them, exits the game, reopens it, and loads their save.
     If they load the game again, the NPCs will disappear.

     The game does this because this mod clears DaggerfallBankManager.Houses[].
     A side effect of this is that it sets DaggerfallBankManager.OwnsHouse to false, though that doesn't cause the NPC issue.

     The reason I clear Houses[] is because otherwise, I'd have to Prefix certain methods so that they skip the OwnsHouse check.
     The Prefix for KnightlyOrder.ReceiveHouse() would involve Harmony Traverse and repeating a lot of code,
     and Prefixing DaggerfallBankingWindow.BuyHouseButton_OnMouseClick() is also unnecessarily complex.

     I've confirmed through testing that there's possibly at least one mod that implements something like this as well,
     but in all buildings (or some kind of bug that makes this same respawn happen).
     At first I thought it might be Beautiful Cities/Villages, but I'm not sure, because I tested it in a big mod list and haven't narrowed it down,
     but it happened with this mod never having been enabled on that save.

     UPDATE: After releasing the mod, I realized this resets vanilla containers, so I'm going to have to come up with a solution. Sorry to anyone affected.
     */
    public void Workaround()
    {
        int worldX = GameManager.Instance.PlayerGPS.WorldX;
        int worldZ = GameManager.Instance.PlayerGPS.WorldZ;

        PlayerEnterExit playerEnterExit = GameManager.Instance.PlayerEnterExit;
        playerEnterExit.RespawnPlayer(worldX, worldZ, false, true, playerEnterExit.ExteriorDoors);
    }

    public bool HasAHomeAtMapID(int mapID)
    {
        List<HouseData_v1> homeList;
        bool hasAHomeAtMapID = ownedHomesByMapID.TryGetValue(mapID, out homeList);
        return hasAHomeAtMapID;
    }

    public void ClearBankManagerHouses()
    {
        for (int i = 0; i < DaggerfallBankManager.Houses.Count(); i++)
        {
            if (DaggerfallBankManager.Houses[i].buildingKey > 0)
            {
                DaggerfallBankManager.Houses[i] = new HouseData_v1 { regionIndex = DaggerfallBankManager.Houses[i].regionIndex };
            }
        }
    }
}
