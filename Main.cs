using System.Reflection;
using HarmonyLib;
using UnityModManagerNet;

namespace SharpPortraits
{
	public static class Main
	{
		public static bool Enabled;
		public static UnityModManager.ModEntry.ModLogger Log;

		public static bool Load(UnityModManager.ModEntry modEntry)
		{
			Log = modEntry.Logger;
			modEntry.OnToggle = OnToggle;

			var harmony = new Harmony(modEntry.Info.Id);
			harmony.PatchAll(Assembly.GetExecutingAssembly());

			Log.Log("SharpPortraits loaded.");
			return true;
		}

		static bool OnToggle(UnityModManager.ModEntry modEntry, bool value)
		{
			Enabled = value;
			return true;
		}
	}
}