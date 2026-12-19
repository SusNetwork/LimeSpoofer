using BepInEx;
using BepInEx.Logging;
using BepInEx.PluginInfoProps;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace PlatformSpoofer;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, "LimeSpoofer", "v1.0.0")]
[BepInProcess("Among Us.exe")]
public class PlatformSpooferPlugin : BasePlugin
{
	internal static new ManualLogSource Log;
	private static readonly Harmony harmony = new Harmony("in.isroot.susnetwork.limespoofer");

	public override void Load()
	{
		Log = base.Log;

		harmony.PatchAll();

		Log.LogInfo("LimeSpoofer loaded - forcing platform to Itch.io");
	}
}
