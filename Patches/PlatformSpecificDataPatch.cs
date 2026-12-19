using HarmonyLib;
using InnerNet;

namespace PlatformSpoofer.Patches;

[HarmonyPatch(typeof(PlatformSpecificData), nameof(PlatformSpecificData.Serialize))]
internal static class PlatformSpecificDataPatch
{
	private const Platforms SpoofedPlatform = Platforms.StandaloneItch;

	private static void Prefix(PlatformSpecificData __instance)
	{
		__instance.Platform = SpoofedPlatform;

		// Itch.io sends no platform-specific data beyond the generic name,
		// so blank every other identifier to stay consistent.
		__instance.PlatformName = "TESTNAME";
		__instance.XboxPlatformId = 0;
		__instance.PsnPlatformId = 0;

		PlatformSpooferPlugin.Log?.LogDebug("Spoofed platform data as Itch.io");
	}
}
