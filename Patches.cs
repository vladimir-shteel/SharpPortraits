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
                    return true;
                }

                byte[] data = File.ReadAllBytes(portraitPath);

                // Главный фикс — mipChain: false. Ванила создаёт текстуру с
                // мип-цепочкой, и при низком Texture Quality игра подменяет её на
                // размытый мип-уровень. Без мипов портрет остаётся резким.
                int width = baseSprite.texture.width;
                int height = baseSprite.texture.height;

                Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, mipChain: false);
                tex.LoadImage(data);

                var sprite = Sprite.Create(
                    tex,
                    new Rect(0f, 0f, (float)width, (float)height),
                    new Vector2(0f, 0f),
                    200f);

                loaded[portraitPath] = sprite;
                __result = sprite;
                return false;
            }
            catch (Exception ex)
            {
                Main.Log?.Log("SharpPortraits LoadPortrait failed: " + ex);
                return true;
            }
        }
    }
}