using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;
using MCM.Common;
using System;
using System.Collections.Generic;
using System.IO;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;
using TaleWorlds.ModuleManager;

namespace Transmog
{
	internal sealed class MCMUISettings : AttributeGlobalSettings<MCMUISettings> // AttributePerCharacterSettings<MCMUISettings>
	{
		public override string Id => "Transmog";
		public override string DisplayName => "Transmog - Cosmetic Equipment";
		public override string FolderName => "Transmog";
		public override string FormatType => "xml";

		public static bool PlayerKingdomTroopTransmogs = false;

		public MCMUISettings()
		{
			ExportPlayerFactionTransmogs = () =>
			{
				if (TransmogBehavior.Instance.player_troop_transmogs.Count > 0)

					InformationManager.ShowTextInquiry(new TextInquiryData("Export to file", "Choose a name for the exported file", true, true, "Export", "Cancel",
					(name) =>
					{
						if (name.Length > 0)
						{
							TransmogTroops.ExportPlayerFactionTroopTransmogs(name);
							PlayerFactionTransmogFiles = new Dropdown<TroopTransmogFile>(GetPlayerFactionTroopTransmogFiles(), selectedIndex: 0);
							//PlayerFactionTransmogFiles.Clear();
							//PlayerFactionTransmogFiles.AddRange((GetPlayerFactionTroopTransmogFiles()));
							OnPropertyChanged(nameof(PlayerFactionTransmogFiles));
						}
						else
							InformationManager.DisplayMessage(new InformationMessage("The file name cannot be empty!", Colors.Yellow));
					},
					() => { }));
				else
					InformationManager.DisplayMessage(new InformationMessage("There are no player-faction-only transmoged troops to export!", Colors.Yellow));
			};

			ImportPlayerFactionTransmogs = () =>
			{
				TransmogTroops.LoadTroopTransmogs(PlayerFactionTransmogFiles.SelectedValue.FilePath, true);
			};
		}

		[SettingPropertyBool("Campaign Options", RequireRestart = false, HintText = "Only accessible from the campaign map, load a savegame first!", IsToggle = true)]
		[SettingPropertyGroup("Campaign Options", GroupOrder = 1)]
		public bool IsResetEnabled
		{
			get => Campaign.Current != null;
			set { }
		}

		[SettingPropertyButton("Revert ALL transmogrified items", Content = "Revert", Order = 2, RequireRestart = false, HintText = "MAKE A NEW SAVE after enabling the option above before disabling the Transmog mod in your mod launcher! Otherwise your savegame will not load after uninstallation.")]
		[SettingPropertyGroup("Campaign Options/Reset", GroupOrder = 1)]
		public Action ResetMod { get; set; } = (() =>
		{
			TransmogBehavior.Instance.player_troop_transmogs.Clear();
			TransmogReset.ResetAllTransmogs();
		});

		[SettingPropertyButton("Clear all unused transmogrified items", Content = "Clear", Order = 0, RequireRestart = false, HintText = "Create a backup save before using just in case! Delete all records of non-existing transmog items. You can use this to combat savegame bloat.")]
		[SettingPropertyGroup("Campaign Options/Reset")]
		public Action DeleteUnusedMod { get; set; } = (() =>
		{
			TransmogReset.DeleteUnusedTransmogs();
		});

		[SettingPropertyButton("Clear all unequiped transmogrified items", Content = "Clear", Order = 1, RequireRestart = false, HintText = "Create a backup save before using just in case! Revert/delete all records of transmog items that are NOT currently equipped by characters. You can use this to combat savegame bloat.")]
		[SettingPropertyGroup("Campaign Options/Reset")]
		public Action DeleteUnequipedMod { get; set; } = (() =>
		{
			TransmogReset.DeleteUnusedTransmogs(true);
		});

		[SettingPropertyInteger("Item Tier Difference Allowed", 0, 6, RequireRestart = false, HintText = "With a value of 1, the item to be transmogrified may not be more than 1 tier lower than the item from which the visual is to be copied. At 6, no restrictions apply.")]
		[SettingPropertyGroup("General", GroupOrder = 0)]
		public int TransmogItemTierDifferenceAllowed
		{
			get => Transmogrifier.TransmogItemTierDifferenceAllowed;
			set
			{
				Transmogrifier.TransmogItemTierDifferenceAllowed = value;
			}
		}

		[SettingPropertyBool("Keep original item Material", HintText = "In vanilla, the Material of an item only affects sound effects. If you use a mod that uses armor Material in damage calculations, you should enable this option.", Order = 0, RequireRestart = true)]
		[SettingPropertyGroup("General", GroupOrder = 0)]
		public bool KeepMaterial
		{
			get => Transmogrifier.KeepItemMaterial;
			set => Transmogrifier.KeepItemMaterial = value;
		}

		[SettingPropertyBool("Player-faction troop transmogs for entire Player Kingdom", HintText = "By default player-faction-only troop transmogs only apply to the player clan. Enable this to apply them to all clans in the player-owned kingdom.", Order = 1, RequireRestart = false)]
		[SettingPropertyGroup("General", GroupOrder = 0)]
		public bool PlayerKingdomTransmogs
		{
			get => PlayerKingdomTroopTransmogs;
			set => PlayerKingdomTroopTransmogs = value;
		}

		[SettingPropertyButton("Clear player-faction-only troop transmogs", Content = "Clear", Order = 0, RequireRestart = false, HintText = "Clear player-faction-only troop transmogs. Stored in savegame.")]
		[SettingPropertyGroup("Campaign Options/Player-faction troop transmogs", GroupOrder = 0)]
		public Action ClearPlayerFactionTransmogs { get; set; } = (() =>
		{
			TransmogBehavior.Instance.player_troop_transmogs.Clear();
		});

		[SettingPropertyButton("Export player-faction-only troop transmogs", Content = "Export", Order = 1, RequireRestart = false, HintText = "Export player-faction-only troop transmogs. Stored in savegame.")]
		[SettingPropertyGroup("Campaign Options/Player-faction troop transmogs", GroupOrder = 0)]
		public Action ExportPlayerFactionTransmogs { get; set; }


		[SettingPropertyDropdown("Player-faction transmogs files", Order = 2, HintText = "Choose which player-faction-only troop transmogs file to import with the button below. Transmogs will be merged with existing transmogs, so you can import multiple files.", RequireRestart = false)]
		[SettingPropertyGroup("Campaign Options/Player-faction troop transmogs", GroupOrder = 0)]
		public Dropdown<TroopTransmogFile> PlayerFactionTransmogFiles { get; set; } = new Dropdown<TroopTransmogFile>(GetPlayerFactionTroopTransmogFiles(), selectedIndex: 0);

		public static TroopTransmogFile[] GetPlayerFactionTroopTransmogFiles()
		{
			List<TroopTransmogFile> files = new List<TroopTransmogFile>();
			LoadForModule(ModuleHelper.GetModuleInfo("Transmog"));
			foreach (var module in ModuleHelper.GetModules())
				if (module.IsSelected && !module.IsOfficial && module.DependedModules.Exists(m => m.ModuleId == "Transmog"))
					LoadForModule(module);
			return files.ToArray();

			void LoadForModule(ModuleInfo module)
			{
				string folder = Path.Combine(module.FolderPath, "ModuleData", "TroopTransmogs", "PlayerOnly");
				if (Directory.Exists(folder))
					foreach (var file in Directory.GetFiles(folder))
						files.Add(new TroopTransmogFile(file));
			}
		}

		[SettingPropertyButton("Import player-faction-only troop transmogs", Content = "Import", Order = 3, RequireRestart = false, HintText = "Import selected player-faction-only troop transmogs file. In case of conflicts, last imported file will win. Results are stored in savegame.")]
		[SettingPropertyGroup("Campaign Options/Player-faction troop transmogs", GroupOrder = 0)]
		public Action ImportPlayerFactionTransmogs { get; set; }

		public class TroopTransmogFile
		{
			public string FilePath;
			public TroopTransmogFile(string file_path) => FilePath = file_path;
			public override string ToString() => Path.GetFileName(FilePath);
		}
	}

}
