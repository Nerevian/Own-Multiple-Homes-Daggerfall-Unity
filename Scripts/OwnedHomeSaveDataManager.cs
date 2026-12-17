using System;
using System.Collections.Generic;
using DaggerfallWorkshop.Game;
using DaggerfallWorkshop.Game.Serialization;
using DaggerfallWorkshop.Game.Utility.ModSupport;

public class OwnedHomeSaveData
{
    public Dictionary<int, List<HouseData_v1>> ownedHomesByMapID = new Dictionary<int, List<HouseData_v1>>();
}

public class OwnedHomeSaveDataManager : IHasModSaveData
{
    private readonly OMHManager manager = OMHManager.GetOMHManager();

    public Type SaveDataType => typeof(OwnedHomeSaveData);

    public object NewSaveData()
    {
        return new OwnedHomeSaveData
        {
            //Todo: Remove on next non-bugfix update if possible, because this doesn't do anything:
            ownedHomesByMapID = new Dictionary<int, List<HouseData_v1>>()
        };
    }

    public object GetSaveData()
    {
        return new OwnedHomeSaveData
        {
            ownedHomesByMapID = manager.GetOwnedHomesDict()
        };
    }

    public void RestoreSaveData(object saveData)
    {
        var data = (OwnedHomeSaveData)saveData;
        manager.SetOwnedHomesDict(data.ownedHomesByMapID);
        //Technically, the workaround isn't needed for a vanilla home being brought in for the first time, but running it anyway makes the behavior consistent.
        manager.VanillaHomeCheck();
        if (manager.IsInOwnedHome())
        {
            //See comment in OMHManager.cs.
            manager.Workaround();
        }
    }

}
