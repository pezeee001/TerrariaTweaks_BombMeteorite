using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using Terraria;

namespace Tweaks
{
    [HarmonyPatch(typeof(Terraria.Projectile), "CanExplodeTile")]
    public class Patch
    {
        public static void Execute()
        {
            var harmony = new Harmony("org.pezeee.bomb_meteorite");

            harmony.PatchAll();
        }

        public static void Postfix(ref bool __result, int x, int y)
        {
            ushort num = Main.tile[x, y].type;
            if(num == Terraria.ID.TileID.Meteorite)
            {
                __result = true;
            }
        }
    }
}