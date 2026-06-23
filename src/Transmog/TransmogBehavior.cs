using System.Collections.Generic;
using System.IO;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.ModuleManager;
using TaleWorlds.SaveSystem;

namespace Transmog
{
	public class TransmogBehavior : CampaignBehaviorBase
	{
		public static TransmogBehavior Instance;
		public Dictionary<ItemObject, ItemObject> transmogs_mesh; //Transmog_item first, mesh_item second
		public Dictionary<ItemObject, ItemObject> transmogs_stat; //Transmog_item first, stat_item second
		public Dictionary<BasicCharacterObject, List<Equipment>> player_troop_transmogs; // Player-clan-only generic troop transmogs
		public ItemRoster RosterAll;

		public TransmogBehavior()
		{
			Instance = this;
			transmogs_mesh = new Dictionary<ItemObject, ItemObject>();
			transmogs_stat = new Dictionary<ItemObject, ItemObject>();
			player_troop_transmogs = new Dictionary<BasicCharacterObject, List<Equipment>>();
		}
		public override void RegisterEvents()
		{
			//CampaignEvents.start.AddNonSerializedListener(this, new Action(this.BeforeSaveEvent));
		}

		public override void SyncData(IDataStore dataStore)
		{
			if (dataStore.IsLoading)
			{
				//transmogs_mesh = new Dictionary<ItemObject, ItemObject>();
				//transmogs_stat = new Dictionary<ItemObject, ItemObject>();
				//player_troop_transmogs = new Dictionary<BasicCharacterObject, List<Equipment>>();
				dataStore.SyncData("transmogs_mesh", ref transmogs_mesh);
				dataStore.SyncData("transmogs_stat", ref transmogs_stat);
				dataStore.SyncData("player_troop_transmogs", ref player_troop_transmogs);
				//var chars = MBObjectManager.Instance.GetObjectTypeList<CharacterObject>();
				//var heroes = chars.Where(c => c.IsHero).ToList();
				if (transmogs_mesh?.Count > 0)
				{
					foreach (ItemObject transmog_item in transmogs_mesh.Keys.ToList())
					{
						// REPAIR OLD SAVEGAME START
						//ItemObject stat_item = transmogs_stat[transmog_item];
						//ItemObject mesh_item = transmogs_mesh[transmog_item];
						//while (stat_item.StringId.StartsWith("TMOG_"))
						//    stat_item = TransmogBehavior.Instance.transmogs_stat[stat_item]; // stat_item is a transmogrified item, grab its original stat_item
						//while (mesh_item.StringId.StartsWith("TMOG_"))
						//    mesh_item = TransmogBehavior.Instance.transmogs_mesh[mesh_item]; // mesh_item is a transmogrified item, grab its original mesh_item
						//transmogs_mesh[transmog_item] = mesh_item;
						//transmogs_stat[transmog_item] = stat_item;
						// REPAIR OLD SAVEGAME END

						if (transmog_item != null && !transmogs_stat.ContainsKey(transmog_item))
						{
							if (transmogs_stat.ContainsKey(transmog_item))
								transmogs_stat.Remove(transmog_item);
							if (transmogs_mesh.ContainsKey(transmog_item))
								transmogs_mesh.Remove(transmog_item);
						}
						else if (transmog_item != null)
						{
							Transmogrifier.CopyStats(transmog_item, transmogs_stat[transmog_item], transmogs_mesh[transmog_item]);
							transmog_item.AfterInitialized(); // Prevents game making the items Trash
						}
						//transmog_item.BeforeLoad(null); //    NECESSARY OR NOT?
					}
				}
				LoadTroopTransmogs();
			}
			else if (dataStore.IsSaving)
			{
				dataStore.SyncData("transmogs_mesh", ref transmogs_mesh);
				dataStore.SyncData("transmogs_stat", ref transmogs_stat);
				dataStore.SyncData("player_troop_transmogs", ref player_troop_transmogs);
			}
		}

		protected void LoadTroopTransmogs()
		{
			var active_modules = Utilities.GetModulesNames();
			foreach (var module in ModuleHelper.GetModules())
				if (!module.IsOfficial && module.DependedModules.Exists(m => m.ModuleId == "Transmog") && active_modules.Contains(module.Id))
					LoadForModule(module);
			LoadForModule(ModuleHelper.GetModuleInfo("Transmog"));

			void LoadForModule(ModuleInfo module)
			{
				string folder = System.IO.Path.Combine(module.FolderPath, "ModuleData", "TroopTransmogs");
				if (Directory.Exists(folder))
					foreach (var file in Directory.GetFiles(folder))
						TransmogTroops.LoadTroopTransmogs(file);
			}
		}

		public void RegisterTransmogItem(ItemObject transmog_item, ItemObject stat_item, ItemObject mesh_item)
		{
			transmogs_mesh[transmog_item] = mesh_item;
			transmogs_stat[transmog_item] = stat_item;
		}

		public class MySaveDefiner : SaveableTypeDefiner
		{
			public MySaveDefiner() : base(568947283)
			{
			}

			protected override void DefineContainerDefinitions()
			{
				ConstructContainerDefinition(typeof(Dictionary<ItemObject, ItemObject>));
				ConstructContainerDefinition(typeof(Dictionary<BasicCharacterObject, List<Equipment>>));
			}
		}
	}
}
