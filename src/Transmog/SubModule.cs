using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace Transmog
{
	public class SubModule : MBSubModuleBase
	{
		protected override void OnSubModuleLoad()
		{
			base.OnSubModuleLoad();
			var harmony = new Harmony("mod.transmog.bannerlord");
			harmony.PatchAll();
			Refs.Test();
		}

		protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
		{
			base.OnGameStart(game, gameStarterObject);
			if (!(game.GameType is Campaign))
			{
				return;
			}
			if (gameStarterObject != null)
			{
				CampaignGameStarter campaign = gameStarterObject as CampaignGameStarter;
				campaign.AddBehavior(new TransmogBehavior());
			}
		}
	}
}