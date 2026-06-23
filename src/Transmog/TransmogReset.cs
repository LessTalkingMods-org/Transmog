using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.ViewModelCollection.Inventory;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace Transmog
{
	class TransmogReset
	{

		public static EquipmentElement SelectedItemReset(SPItemVM selected_SPItemVM, bool verbose = true)
		{
			EquipmentElement selected_element = selected_SPItemVM.ItemRosterElement.EquipmentElement;
			ItemObject transmog_item = selected_element.Item;
			if (transmog_item.StringId.StartsWith("TMOG_"))
			{
				ItemObject original_item = TransmogBehavior.Instance.transmogs_stat[transmog_item];
				EquipmentElement original_element = new EquipmentElement(original_item, selected_element.ItemModifier);
				selected_SPItemVM.ReplaceSPItemVM(original_element);
				if (verbose)
					InformationManager.DisplayMessage(new InformationMessage("Transmog revert: " + original_item.Name.ToString(), Colors.Green));
				return original_element;
			}
			else if (verbose)
				InformationManager.DisplayMessage(new InformationMessage("This is not a transmogrified item.", Colors.Yellow));
			return EquipmentElement.Invalid;
		}

		public static void SelectedEquipmentReset(SPItemVM selected_SPItemVM)
		{
			EquipmentElement selected_element = selected_SPItemVM.ItemRosterElement.EquipmentElement;
			ItemObject transmog_item = selected_element.Item;
			if (transmog_item.StringId.StartsWith("TMOG_"))
			{
				XElement element = new XElement("TransmogData");
				element.Add(new XAttribute(transmog_item.ItemType.ToString(), TransmogBehavior.Instance.transmogs_stat[transmog_item].StringId));
				TransmogPaste.EquipmentPaste(element.ToString());
				// Give command to transmog item's original mesh, Transmogrifier will revert item to original
			}
		}

		public static void SelectedItemHide(SPItemVM selected_SPItemVM)
		{
			EquipmentElement selected_element = selected_SPItemVM.ItemRosterElement.EquipmentElement;
			ItemObject transmog_item = selected_element.Item;
			if (!Transmogrifier.ValidateItems(transmog_item, transmog_item))
				return;
			if (transmog_item.StringId.StartsWith("TMOG_") && TransmogBehavior.Instance.transmogs_stat[transmog_item] == TransmogBehavior.Instance.transmogs_mesh[transmog_item])
				SelectedItemReset(selected_SPItemVM);
			else
			{
				XElement element = new XElement("TransmogData");
				element.Add(new XAttribute(transmog_item.ItemType.ToString(), "hidden"));
				TransmogPaste.SelectedItemPaste(selected_SPItemVM, element.ToString());
				// Give command to transmog item, Transmogrifier will hide the mesh
			}
		}

		public static void SelectedEquipmentHide(SPItemVM selected_SPItemVM)
		{
			EquipmentElement selected_element = selected_SPItemVM.ItemRosterElement.EquipmentElement;
			ItemObject transmog_item = selected_element.Item;
			if (!Transmogrifier.ValidateItems(transmog_item, transmog_item))
				return;
			if (transmog_item.StringId.StartsWith("TMOG_") && TransmogBehavior.Instance.transmogs_stat[transmog_item] == TransmogBehavior.Instance.transmogs_mesh[transmog_item])
				SelectedEquipmentReset(selected_SPItemVM);
			else
			{
				XElement element = new XElement("TransmogData");
				element.Add(new XAttribute(transmog_item.ItemType.ToString(), "hidden"));
				TransmogPaste.EquipmentPaste(element.ToString());
				// Give command to transmog item, Transmogrifier will hide the mesh
			}
		}

		public static void EquipmentReset()
		{
			SPInventoryVM vm = TransmogInventoryScreen.GetSPInventoryVM();
			XElement element = new XElement("TransmogData");
			XmlAddReset(element, vm.CharacterHelmSlot);
			XmlAddReset(element, vm.CharacterCloakSlot);
			XmlAddReset(element, vm.CharacterTorsoSlot);
			XmlAddReset(element, vm.CharacterGloveSlot);
			XmlAddReset(element, vm.CharacterBootSlot);
			XmlAddReset(element, vm.CharacterMountArmorSlot);
			TransmogPaste.EquipmentPaste(element.ToString());
			//ClipboardService.SetText(element.ToString());
			//InformationManager.DisplayMessage(new InformationMessage("Transmog equipment copied!", Colors.Green));
		}

		static void XmlAddReset(XElement element, SPItemVM item_vm)
		{
			ItemObject item = item_vm.ItemRosterElement.EquipmentElement.Item;
			if (item != null && item.StringId.StartsWith("TMOG_"))
			{
				item = Transmogrifier.FindOriginal(item, ref TransmogBehavior.Instance.transmogs_stat);
				element.Add(new XAttribute(item.ItemType.ToString(), item.StringId));
			}
		}

		public static void DeleteUnusedTransmogs(bool reset_inventories = false)
		{
			HashSet<ItemObject> used_transmogs = new HashSet<ItemObject>();
			foreach (Hero hero in Campaign.Current.AliveHeroes)
				FindTransmogItems(hero, ref used_transmogs);
			foreach (Hero hero in Campaign.Current.DeadOrDisabledHeroes)
				FindTransmogItems(hero, ref used_transmogs);
			foreach (var pair in TransmogBehavior.Instance.player_troop_transmogs)
				FindTransmogItems(pair.Value, ref used_transmogs);
			foreach (CharacterObject character in Campaign.Current.Characters)
				FindTransmogItems(character, ref used_transmogs);
			if (!reset_inventories)
			{
				foreach (var party in Campaign.Current.LordParties)
					FindTransmogItems(party.ItemRoster, ref used_transmogs);
				foreach (Settlement settlement in Campaign.Current.Settlements)
					FindTransmogItems(settlement.Stash, ref used_transmogs);
			}
			else
			{
				foreach (var party in Campaign.Current.LordParties)
					ReplaceTransmogItems(party.ItemRoster, used_transmogs);
				foreach (Settlement settlement in Campaign.Current.Settlements)
					ReplaceTransmogItems(settlement.Stash, used_transmogs);
			}
			int num_deleted = 0;
			foreach (ItemObject transmog in TransmogBehavior.Instance.transmogs_mesh.Keys.ToList())
			{
				if (!used_transmogs.Contains(transmog))
				{
					TransmogBehavior.Instance.transmogs_mesh.Remove(transmog);
					TransmogBehavior.Instance.transmogs_stat.Remove(transmog);
					num_deleted++;
					if (Refs.get_IsRegistered(transmog))
						Game.Current.ObjectManager.UnregisterObject(transmog);
				}
			}
			if (!reset_inventories)
				InformationManager.DisplayMessage(new InformationMessage("Number of unused transmog items removed: " + num_deleted, Colors.Yellow));
			else
				InformationManager.DisplayMessage(new InformationMessage("Number of unworn transmog items removed: " + num_deleted, Colors.Yellow));
		}


		public static void ResetAllTransmogs()
		{
			foreach (var party in Campaign.Current?.LordParties)
				ReplaceTransmogItems(party.ItemRoster);
			foreach (Settlement settlement in Campaign.Current?.Settlements)
				ReplaceTransmogItems(settlement.Stash);
			foreach (CharacterObject character in Campaign.Current?.Characters)
				ReplaceTransmogEquipment(character);
			foreach (Hero hero in Campaign.Current?.AliveHeroes)
			{
				ReplaceTransmogEquipment(hero.BattleEquipment, EquipmentIndex.Body);
				ReplaceTransmogEquipment(hero.BattleEquipment, EquipmentIndex.Cape);
				ReplaceTransmogEquipment(hero.BattleEquipment, EquipmentIndex.Gloves);
				ReplaceTransmogEquipment(hero.BattleEquipment, EquipmentIndex.Head);
				ReplaceTransmogEquipment(hero.BattleEquipment, EquipmentIndex.Leg);
				ReplaceTransmogEquipment(hero.BattleEquipment, EquipmentIndex.HorseHarness);
				ReplaceTransmogEquipment(hero.CivilianEquipment, EquipmentIndex.Body);
				ReplaceTransmogEquipment(hero.CivilianEquipment, EquipmentIndex.Cape);
				ReplaceTransmogEquipment(hero.CivilianEquipment, EquipmentIndex.Gloves);
				ReplaceTransmogEquipment(hero.CivilianEquipment, EquipmentIndex.Head);
				ReplaceTransmogEquipment(hero.CivilianEquipment, EquipmentIndex.Leg);
				ReplaceTransmogEquipment(hero.CivilianEquipment, EquipmentIndex.HorseHarness);
			}
			TransmogBehavior.Instance.transmogs_mesh = new Dictionary<ItemObject, ItemObject>();
			TransmogBehavior.Instance.transmogs_stat = new Dictionary<ItemObject, ItemObject>();
			TransmogBehavior.Instance.player_troop_transmogs = new Dictionary<BasicCharacterObject, List<Equipment>>();
			InformationManager.DisplayMessage(new InformationMessage("All Transmog items reverted, MAKE A NEW SAVE before you uninstall!", Colors.Yellow));
		}

		static void ReplaceTransmogEquipment(BasicCharacterObject character)
		{
			//foreach (var equipment in character.AllEquipments)
			MBEquipmentRoster roster = Refs._equipmentRoster(character);
			if (roster == null)
				return;
			foreach (var equipment in roster.AllEquipments)
				for (int i = 0; i < 12; i++)
					ReplaceTransmogEquipment(equipment, (EquipmentIndex)i);
		}

		static void ReplaceTransmogEquipment(Equipment equipment, EquipmentIndex index)
		{

			ItemObject transmog_item = equipment.GetEquipmentFromSlot(index).Item;
			if (transmog_item != null && transmog_item.StringId.StartsWith("TMOG_"))
			{
				string stat_id = transmog_item.StringId.Substring(5).Split(new string[] { "_TMOG_" }, StringSplitOptions.None)[0];
				foreach (ItemObject original_item in Items.All)
				{
					if (original_item.Id.ToString() == stat_id)
					{
						equipment.AddEquipmentToSlotWithoutAgent(index, new EquipmentElement(original_item, equipment.GetEquipmentFromSlot(index).ItemModifier));
						break;
					}
				}
				if (Refs.get_IsRegistered(transmog_item))
					Game.Current.ObjectManager.UnregisterObject(transmog_item);
				InformationManager.DisplayMessage(new InformationMessage("Replaced transmog equipment " + transmog_item.Name, Colors.Green));
			}
		}

		static void ReplaceTransmogItems(ItemRoster roster, HashSet<ItemObject> items_to_skip = null)
		{
			for (int i = roster.Count - 1; i >= 0; i--)
			{
				ItemObject transmog_item = roster[i].EquipmentElement.Item;
				if (transmog_item.StringId.StartsWith("TMOG_") && (items_to_skip == null || !items_to_skip.Contains(transmog_item)))
				{
					string stat_id = transmog_item.StringId.Substring(5).Split(new string[] { "_TMOG_" }, StringSplitOptions.None)[0];
					foreach (ItemObject original_item in Items.All)
					{
						if (original_item.Id.ToString() == stat_id)
						{
							int amount = roster[i].Amount;
							//roster.AddToCountsAtIndex(i, -amount);
							roster.Remove(roster[i]);
							roster.AddToCounts(original_item, amount);
							break;
						}
					}
					if (Refs.get_IsRegistered(transmog_item))
						Game.Current.ObjectManager.UnregisterObject(transmog_item);
					InformationManager.DisplayMessage(new InformationMessage("Replaced transmog item " + transmog_item.Name, Colors.Green));
				}
			}
		}

		static void FindTransmogItems(ItemRoster roster, ref HashSet<ItemObject> transmogs)
		{
			foreach (ItemRosterElement element in roster)
			{
				ItemObject item = element.EquipmentElement.Item;
				if (item.StringId.StartsWith("TMOG_"))
					transmogs.Add(item);
			}
		}

		static void FindTransmogItems(Hero hero, ref HashSet<ItemObject> transmogs)
		{
			FindEquipmentTransmog(hero.BattleEquipment, EquipmentIndex.Body, ref transmogs);
			FindEquipmentTransmog(hero.BattleEquipment, EquipmentIndex.Cape, ref transmogs);
			FindEquipmentTransmog(hero.BattleEquipment, EquipmentIndex.Gloves, ref transmogs);
			FindEquipmentTransmog(hero.BattleEquipment, EquipmentIndex.Head, ref transmogs);
			FindEquipmentTransmog(hero.BattleEquipment, EquipmentIndex.Leg, ref transmogs);
			FindEquipmentTransmog(hero.BattleEquipment, EquipmentIndex.HorseHarness, ref transmogs);
			FindEquipmentTransmog(hero.CivilianEquipment, EquipmentIndex.Body, ref transmogs);
			FindEquipmentTransmog(hero.CivilianEquipment, EquipmentIndex.Cape, ref transmogs);
			FindEquipmentTransmog(hero.CivilianEquipment, EquipmentIndex.Gloves, ref transmogs);
			FindEquipmentTransmog(hero.CivilianEquipment, EquipmentIndex.Head, ref transmogs);
			FindEquipmentTransmog(hero.CivilianEquipment, EquipmentIndex.Leg, ref transmogs);
			FindEquipmentTransmog(hero.CivilianEquipment, EquipmentIndex.HorseHarness, ref transmogs);
		}

		static void FindTransmogItems(BasicCharacterObject character, ref HashSet<ItemObject> transmogs)
		{
			//foreach (var equipment in character.AllEquipments)
			MBEquipmentRoster roster = Refs._equipmentRoster(character);
			if (roster == null)
				return;
			foreach (var equipment in roster.AllEquipments)
				for (int i = 0; i < 12; i++)
					FindEquipmentTransmog(equipment, (EquipmentIndex)i, ref transmogs);
		}
		static void FindTransmogItems(List<Equipment> list, ref HashSet<ItemObject> transmogs)
		{
			foreach (var equipment in list)
				if (equipment != null)
					for (int i = 0; i < 12; i++)
						FindEquipmentTransmog(equipment, (EquipmentIndex)i, ref transmogs);
		}


		static void FindEquipmentTransmog(Equipment equipment, EquipmentIndex index, ref HashSet<ItemObject> transmogs)
		{
			if (equipment == null)
				return;
			ItemObject item = equipment[index].Item;
			if (item != null && item.StringId.StartsWith("TMOG_"))
				transmogs.Add(item);
		}
	}
}
