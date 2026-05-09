using System;
using System.Collections.Generic;
using System.IO;
using HarmonyLib;
using UnityEngine;

namespace SharpPortraits
{
    [HarmonyPatch(typeof(CustomPortraitsManager), "LoadPortrait")]
    static class LoadPortrait_Patch
    {
        private static readonly AccessTools.FieldRef<CustomPortraitsManager, Dictionary<string, Sprite>>
            LoadedPortraitsRef =
                AccessTools.FieldRefAccess<CustomPortraitsManager, Dictionary<string, Sprite>>("m_LoadedPortraits");

        static bool Prefix(
            CustomPortraitsManager __instance,
            string portraitPath,
            Sprite baseSprite,
            bool force,
            ref Sprite __result)
        {
            if (!Main.Enabled) 
                return true;

            try
            {
                var loaded = LoadedPortraitsRef(__instance);
                
                if (!force && loaded.TryGetValue(portraitPath, out Sprite cached) && cached != null)
                {
                    __result = cached;
                    return false;
                }

                if (!File.Exists(portraitPath))
                {
                    Main.Log?.Log("Portrait file not found: " + portraitPath);
                    __result = null;
                    return false;
                }

                byte[] data = File.ReadAllBytes(portraitPath);

                // Ключевой фикс: mipChain: false.
                // Без мипов Texture Quality в настройках не может переключиться на низкий уровень детализации.
                Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, mipChain: false);
                tex.LoadImage(data, markNonReadable: false);
                tex.filterMode = FilterMode.Bilinear;
                tex.anisoLevel = 0;
                tex.Apply(updateMipmaps: false, makeNoLongerReadable: true);

                // Sprite по фактическим размерам PNG, а не по baseSprite
                // это попутно чинит возможное обрезание/растяжение при нестандартных размерах.
                var sprite = Sprite.Create(
                    tex,
                    new Rect(0f, 0f, tex.width, tex.height),
                    new Vector2(0f, 0f),
                    200f);

                loaded[portraitPath] = sprite;
                __result = sprite;
                return false;
            }
            catch (Exception ex)
            {
                Main.Log?.Log("SharpPortraits LoadPortrait failed: " + ex);
                __result = null;
                return false;
            }
        }
    }
}