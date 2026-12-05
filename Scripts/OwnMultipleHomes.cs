using System.Reflection;
using DaggerfallWorkshop.Game;
using DaggerfallWorkshop.Game.Utility.ModSupport;
using HarmonyLib;
using UnityEngine;

namespace OwnMultipleHomesMod
{
    public class OwnMultipleHomes : MonoBehaviour
    {
        private static Mod mod;

        private static OwnedHomeSaveDataManager saveGameHandler;

        [Invoke(StateManager.StateTypes.Start, 0)]
        public static void Init(InitParams initParams)
        {
            mod = initParams.Mod;

            saveGameHandler = new OwnedHomeSaveDataManager();
            initParams.Mod.SaveDataInterface = saveGameHandler;

            var go = new GameObject(mod.Title);
            go.AddComponent<OwnMultipleHomes>();

            mod.IsReady = true;
        }

        private void Start()
        {
            var harmony = new Harmony("OwnMultipleHomes");
            harmony.PatchAll(Assembly.GetExecutingAssembly());
        }
    }
}
