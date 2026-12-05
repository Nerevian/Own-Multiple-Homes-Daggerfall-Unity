using DaggerfallWorkshop.Game;

public class LocationUtility
{
    public static int GetCurrentMapID()
    {
        return GameManager.Instance.PlayerGPS.CurrentLocation.MapTableData.MapId;
    }

    public static int GetCurrentRegionIndex()
    {
        return GameManager.Instance.PlayerGPS.CurrentLocation.RegionIndex;
    }
}
