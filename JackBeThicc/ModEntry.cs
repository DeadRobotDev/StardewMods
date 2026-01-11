using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace JackBeThicc;

internal sealed class ModEntry : Mod
{
	public override void Entry(IModHelper helper)
	{
		var version = new SemanticVersion(1, 6, 9);
		var currentVersion = new SemanticVersion(Game1.version);

		if (currentVersion.IsOlderThan(version))
		{
			helper.Events.Content.AssetRequested += ContentOnAssetRequested_Before_1_6_9;
		}
		else
		{
			helper.Events.Content.AssetRequested += ContentOnAssetRequested;
		}
	}

	private static void ContentOnAssetRequested(object? sender, AssetRequestedEventArgs e)
	{
		if (e.NameWithoutLocale.IsEquivalentTo("Strings/Objects"))
		{
			e.Edit(asset =>
			{
				var editor = asset.AsDictionary<string, string>();
				editor.Data["Book_Defense_Name"] = "Jack Be Nimble, Jack Be Thicc";
			});
		}
	}

	private static void ContentOnAssetRequested_Before_1_6_9(object? sender, AssetRequestedEventArgs e)
	{
		if (e.NameWithoutLocale.IsEquivalentTo("Strings/1_6_Strings"))
		{
			e.Edit(asset =>
			{
				var editor = asset.AsDictionary<string, string>();
				editor.Data["Book_Defense_Name"] = "Jack Be Nimble, Jack Be Thicc";
			});
		}
	}
}
