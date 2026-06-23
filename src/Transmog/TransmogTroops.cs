using HarmonyLib;
using Helpers;
using SandBox.CampaignBehaviors;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.ViewModelCollection.GameMenu.Recruitment;
using TaleWorlds.CampaignSystem.ViewModelCollection.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace Transmog
{
	public static class TransmogTroops
	{
		private static CharacterObject TransmogTroop;
		private static List<CharacterObject> variants_list;
		private static InventoryLogic MustCancel;
		private static bool PlayerClanTroops;
		private static ItemRoster cached_favorites_roster;
		public static void OpenInventoryScreenTransmogVariants(MobileParty party, CharacterObject character)
		{
			InformationManager.ShowInquiry(new InquiryData("Troop Transmog", "Transmog troops for all or for player faction only?", true, true, "All", "Player Faction",
				() => { PlayerClanTroops = false; InformationManager.HideInquiry(); OpenInventoryScreenTransmogVariants2(character); },
				() => { PlayerClanTroops = true; InformationManager.HideInquiry(); OpenInventoryScreenTransmogVariants2(character); }), true);
		}


		private static void OpenInventoryScreenTransmogVariants2(CharacterObject character)
		{
			TransmogTroop = character;
			MobileParty dummy_party = new MobileParty();
			dummy_party.ActualClan = Clan.PlayerClan;
			dummy_party.Party.SetCustomName(new TextObject("Favorites"));
			TroopRoster variants_roster = dummy_party.MemberRoster;
			variants_list = new List<CharacterObject>();

			var equipments = character.BattleEquipments.ToList();
			for (int j = 0; j < equipments.Count; j++)
				equipments[j] = equipments[j].Clone();

			List<Equipment> transmog_equipments;
			if (PlayerClanTroops && TransmogBehavior.Instance.player_troop_transmogs.TryGetValue(character, out transmog_equipments))
				for (int j = 0; j < equipments.Count && j < transmog_equipments.Count; j++)
					if (transmog_equipments[j] != null)
						for (var e = EquipmentIndex.ArmorItemBeginSlot; e < EquipmentIndex.HorseHarness; e++)
						{
							if (e == EquipmentIndex.ArmorItemEndSlot)
								e = EquipmentIndex.HorseHarness;
							if (!transmog_equipments[j][e].IsEmpty)
								equipments[j][e] = new EquipmentElement(transmog_equipments[j][e].Item, equipments[j][e].ItemModifier, equipments[j][e].CosmeticItem, equipments[j][e].IsQuestItem);
						}

			int i = 0;
			foreach (Equipment equipment in equipments)
			{
				i++;
				Hero variant_hero = CreateUnregisteredHero(character);
				//HeroCreator.CreateBasicHero(character, out variant_hero);
				variant_hero.SetName(new TextObject(character.Name + " v" + i), new TextObject(character.Name + " v" + i));
				Refs.set__battleEquipment(variant_hero, equipment);
				variants_roster.AddToCounts(variant_hero.CharacterObject, 1);
				variants_list.Add(variant_hero.CharacterObject);
			}
			if (TransmogBehavior.Instance.RosterAll == null)
			{
				TransmogBehavior.Instance.RosterAll = new ItemRoster();
				cached_favorites_roster = new ItemRoster();
				foreach (ItemObject item in MBObjectManager.Instance.GetObjectTypeList<ItemObject>().Where(o => o.HasArmorComponent && !o.StringId.StartsWith("TMOG_")))
					TransmogBehavior.Instance.RosterAll.AddToCounts(item, 100);
			}

			InventoryState inventoryState = Game.Current.GameStateManager.CreateState<InventoryState>();
			InventoryLogic inventoryLogic = new InventoryLogic(dummy_party, variants_list[0], null);
			IMarketData market_data = Refs.GetCurrentMarketDataForPlayer();
			//Refs._currentMode(InventoryManager.Instance) = InventoryMode.Stash;
			inventoryLogic.Initialize(TransmogBehavior.Instance.RosterAll, cached_favorites_roster, variants_roster, false, false,
				variants_list[0], InventoryScreenHelper.InventoryCategoryType.Armors, market_data, true,
				InventoryScreenHelper.InventoryMode.Stash, new TextObject("All"));
			inventoryState.InventoryLogic = inventoryLogic;
			inventoryState.InventoryMode = InventoryScreenHelper.InventoryMode.Stash;
			//inventoryState.InitializeLogic(InventoryManager.InventoryLogic);
			Game.Current.GameStateManager.PushState(inventoryState, 0);

			//var char_list = TransmogInventoryScreen.GetSPInventoryVM().CharacterList;
			//int selected_index = char_list.ItemList.Count;
			//for (i = 0; i < variants_roster.Count; i++)
			//{
			//	var variant_hero = variants_roster.GetCharacterAtIndex(i);
			//	char_list.AddItem(new InventoryCharacterSelectorItemVM(variant_hero.HeroObject.StringId, variant_hero.HeroObject, variant_hero.HeroObject.Name));
			//}

			//char_list.RefreshValues();
			//for (i = 0; i < selected_index; i++)
			//	char_list.ItemList[i].CanBeSelected = false;
			//char_list.SelectedIndex = selected_index;

			TransmogInventoryScreen.GetSPInventoryVM()?.RefreshValues();
			MustCancel = inventoryLogic;
		}

		private static Hero CreateUnregisteredHero(CharacterObject character)
		{
			CharacterObject newCharacter = CharacterObject.CreateFrom(character);
			Hero hero = new Hero();
			Refs.SetCharacterObject(hero, newCharacter);
			Refs._heroObject(newCharacter) = hero;
			hero.SetBirthDay(HeroHelper.GetRandomBirthDayForAge(newCharacter.Age));
			//hero.ModifyPlayersFamilyAppearance(BodyProperties.GetRandomBodyProperties(character.Race, character.IsFemale, character.GetBodyPropertiesMin(false), character.GetBodyPropertiesMax(), 0, MBRandom.RandomInt(), newCharacter.HairTags, newCharacter.BeardTags, newCharacter.TattooTags).StaticProperties);
			//hero.ModifyPlayersFamilyAppearance(character.GetBodyProperties(character.Equipment).StaticProperties);
			hero.StaticBodyProperties = character.GetBodyProperties(character.Equipment).StaticProperties;
			Refs._clan(hero) = Clan.PlayerClan;
			MBObjectManager.Instance.UnregisterObject(newCharacter);
			return hero;
		}


		[HarmonyPatch(typeof(InventoryScreenHelper), "CloseInventoryPresentation")]
		class CloseInventoryPresentation_Patch
		{
			static bool Prefix(bool fromCancel)
			{
				InventoryState activeInventoryState = InventoryScreenHelper.GetActiveInventoryState();
				InventoryLogic inventoryLogic = ((activeInventoryState != null) ? activeInventoryState.InventoryLogic : null);

				if (inventoryLogic != null && MustCancel == inventoryLogic)
				{

					XElement troop_transmogs = TroopTransmogsToXML();
					//RestoreCustomBackup();
					if (cached_favorites_roster.Count > 0) // Don't remove this check, causes CTD's otherwise
						cached_favorites_roster = new ItemRoster(cached_favorites_roster);
					MustCancel.Reset(true);
					foreach (CharacterObject variant_char in variants_list)
					{
						//MBObjectManager.Instance.UnregisterObject(variant_char.HeroObject);
						MBObjectManager.Instance.UnregisterObject(variant_char);
						variants_list = new List<CharacterObject>();
					}
					//    MobileParty.MainParty.MemberRoster.AddToCounts(variant_char, -1);
					//

					if (!fromCancel)
					{
						if (PlayerClanTroops)
							ApplyTroopTransmog(troop_transmogs, true, true);
						else
						{
							ApplyTroopTransmog(troop_transmogs, false, true);
							SaveTroopTransmogs(troop_transmogs, "troop_transmogs", false);
						}
					}
					Game.Current.GameStateManager.PopState(0);
					activeInventoryState.DoneLogicExtrasDelegate?.Invoke();
					activeInventoryState.DoneLogicExtrasDelegate = null;
					return false;
				}
				return true;
			}
		}


		private static XElement TroopTransmogsToXML()
		{
			XElement character_element = new XElement("NPCCharacter");
			character_element.SetAttributeValue("id", TransmogTroop.StringId);
			for (int i = 0; i < variants_list.Count; i++)
			{
				XElement roster_element = new XElement("EquipmentRoster");
				roster_element.SetAttributeValue("index", i);
				Equipment transmog_equipment = variants_list[i].HeroObject.BattleEquipment;
				Equipment original_equipment = TransmogTroop.BattleEquipments.ElementAt(i);
				for (EquipmentIndex j = EquipmentIndex.ArmorItemBeginSlot; j < EquipmentIndex.HorseHarness; j++)
				{
					if (j == EquipmentIndex.ArmorItemEndSlot)
						j = EquipmentIndex.HorseHarness;
					var transmog_item = transmog_equipment[j].Item;
					var original_item = original_equipment[j].Item;
					if ((original_item != null && original_item != transmog_item) || transmog_item?.StringId.StartsWith("TMOG_") == true)
					{
						if (original_item.StringId.StartsWith("TMOG_") && TransmogBehavior.Instance.transmogs_stat[original_item] == transmog_item)
							continue;
						XElement equipment_element = new XElement("Equipment");
						equipment_element.SetAttributeValue("type", original_item.ItemType);
						if (transmog_item == null || (transmog_item.StringId.StartsWith("TMOG_") && TransmogBehavior.Instance.transmogs_mesh[transmog_item] == TransmogBehavior.Instance.transmogs_stat[transmog_item]))
							equipment_element.SetAttributeValue("mesh_item", "hidden");
						else if (transmog_item != null)
							equipment_element.SetAttributeValue("mesh_item", transmog_item.StringId.StartsWith("TMOG_") ? TransmogBehavior.Instance.transmogs_mesh[transmog_item].StringId : transmog_item.StringId);
						roster_element.Add(equipment_element);
					}
				}
				if (roster_element.Descendants().Count() > 0)
					character_element.Add(roster_element);
			}
			return character_element;
		}

		private static void SaveTroopTransmogs(XElement troop_transmogs, string file_name, bool player_only)
		{
			string path;
			if (player_only)
				path = Path.Combine(BasePath.Name, "Modules", "Transmog", "ModuleData", "TroopTransmogs", "PlayerOnly", file_name + ".xml");
			else
				path = Path.Combine(BasePath.Name, "Modules", "Transmog", "ModuleData", "TroopTransmogs", file_name + ".xml");

			XDocument doc;
			if (File.Exists(path))
				try
				{
					doc = XDocument.Load(path);
				}
				catch (XmlException ex)
				{
					XElement root_el = new XElement("base");
					doc = new XDocument(root_el);
				}
			else
			{
				XElement root_el = new XElement("base");
				doc = new XDocument(root_el);
			}
			var root = doc.Root;
			var new_id = troop_transmogs.Attribute("id").Value;
			var old = root.Elements().Where(e => e.Attribute("id").Value == new_id);
			if (old.Count() > 0)
				if (troop_transmogs.Elements().Count() > 0)
					old.First().ReplaceWith(troop_transmogs);
				else
					old.Remove();
			else if (troop_transmogs.Elements().Count() > 0)
				root.Add(troop_transmogs);
			doc.Save(path);
		}

		public static void ExportPlayerFactionTroopTransmogs(string file_name)
		{
			foreach (var pair in TransmogBehavior.Instance.player_troop_transmogs)
			{
				XElement character_element = new XElement("NPCCharacter");
				character_element.SetAttributeValue("id", pair.Key.StringId);
				for (int i = 0; i < pair.Value.Count; i++)
				{
					XElement roster_element = new XElement("EquipmentRoster");
					roster_element.SetAttributeValue("index", i);
					Equipment transmog_equipment = pair.Value[i];
					if (transmog_equipment != null)
					{
						for (EquipmentIndex j = EquipmentIndex.ArmorItemBeginSlot; j < EquipmentIndex.HorseHarness; j++)
						{
							if (j == EquipmentIndex.ArmorItemEndSlot)
								j = EquipmentIndex.HorseHarness;
							var transmog_item = transmog_equipment[j].Item;
							if (transmog_item != null)
							{
								XElement equipment_element = new XElement("Equipment");
								equipment_element.SetAttributeValue("type", transmog_item.ItemType);
								if (transmog_item.StringId.StartsWith("TMOG_") && TransmogBehavior.Instance.transmogs_mesh[transmog_item] == TransmogBehavior.Instance.transmogs_stat[transmog_item])
									equipment_element.SetAttributeValue("mesh_item", "hidden");
								else if (transmog_item.StringId.StartsWith("TMOG_"))
									equipment_element.SetAttributeValue("mesh_item", TransmogBehavior.Instance.transmogs_mesh[transmog_item].StringId);
								else
									equipment_element.SetAttributeValue("mesh_item", transmog_item.StringId); // Should never run?
								roster_element.Add(equipment_element);
							}
						}
					}
					if (roster_element.Descendants().Count() > 0)
						character_element.Add(roster_element);
					SaveTroopTransmogs(character_element, file_name, true);
				}
			}
			if (TransmogBehavior.Instance.player_troop_transmogs.Count > 0)
				InformationManager.DisplayMessage(new InformationMessage("Exported " + TransmogBehavior.Instance.player_troop_transmogs.Count + " player-faction-only transmog troops to:\n'Modules\\Transmog\\ModuleData\\TroopTransmogs\\PlayerOnly\\" + file_name + ".xml'"));
			else
				InformationManager.DisplayMessage(new InformationMessage("There are no player-faction-only transmog troops to export!"));
		}

		public static void LoadTroopTransmogs(string file_path_name, bool player_clan_only = false)
		{
			int i = 0;
			if (File.Exists(file_path_name))
			{
				try
				{
					XDocument doc = XDocument.Load(file_path_name);

					var root = doc.Root;
					foreach (XElement character_element in root.Elements().Where(e => e.Name == "NPCCharacter"))
					{
						i++;
						ApplyTroopTransmog(character_element, player_clan_only);
					}
				}
				catch (XmlException ex)
				{
					// if root is missing, just do not load anything
				}
			}
			if (player_clan_only)
				if (i > 0)
					InformationManager.DisplayMessage(new InformationMessage("Imported " + i + " player-faction-only transmog troops!"));
				else
					InformationManager.DisplayMessage(new InformationMessage("There are no player-faction-only transmog troops to import!"));
		}

		public static void ApplyTroopTransmog(XElement character_element, bool player_clan_only = false, bool reset_existing = false)
		{
			CharacterObject character = MBObjectManager.Instance.GetObject<CharacterObject>(character_element.Attribute("id").Value);
			if (character != null)
			{
				if (reset_existing)
					if (PlayerClanTroops)
						TransmogBehavior.Instance.player_troop_transmogs.Remove(character);
					else
						ResetExistingTransmogs(character);
				foreach (XElement roster_element in character_element.Descendants("EquipmentRoster"))
				{
					int index = int.Parse(roster_element.Attribute("index").Value);
					if (index < character.BattleEquipments.Count())
					{
						Equipment equipment = character.BattleEquipments.ElementAt(index);
						foreach (XElement equipment_element in roster_element.Descendants("Equipment"))
						{
							ItemObject.ItemTypeEnum item_type = (ItemObject.ItemTypeEnum)Enum.Parse(typeof(ItemObject.ItemTypeEnum), equipment_element.Attribute("type").Value, true);
							string mesh_item_id = equipment_element.Attribute("mesh_item").Value;
							ItemObject mesh_item = MBObjectManager.Instance.GetObject<ItemObject>(mesh_item_id);
							if (mesh_item_id == "hidden" || mesh_item != null)
							{
								EquipmentIndex equipmentIndex = ConvertTypeToIndex(item_type);
								EquipmentElement equipmentElement = equipment.GetEquipmentFromSlot(equipmentIndex);
								ItemObject stats_item = equipmentElement.Item;
								if (stats_item.StringId == mesh_item?.StringId)
									continue;
								ItemObject transmog_item;
								if (mesh_item_id != "hidden")
									transmog_item = Transmogrifier.TransmogItem(stats_item, mesh_item, false, true);
								else
									transmog_item = Transmogrifier.TransmogItem(stats_item, stats_item, true, true);
								if (transmog_item != null)
									if (player_clan_only)
									{
										List<Equipment> transmog_equipments;
										if (TransmogBehavior.Instance.player_troop_transmogs.TryGetValue(character, out transmog_equipments))
										{
											while (index >= transmog_equipments.Count)
												transmog_equipments.Add(null);
											if (transmog_equipments[index] == null)
												transmog_equipments[index] = new Equipment(); // Do we need to set EquipmentType to Battle? Constr Parameter was false before
											transmog_equipments[index][equipmentIndex] = new EquipmentElement(transmog_item, equipmentElement.ItemModifier);
										}
										else
										{
											transmog_equipments = new List<Equipment>(index + 1);
											while (index > transmog_equipments.Count)
												transmog_equipments.Add(null);
											transmog_equipments.Add(new Equipment()); // Do we need to set EquipmentType to Battle? Constr Parameter was false before
											transmog_equipments[index][equipmentIndex] = new EquipmentElement(transmog_item, equipmentElement.ItemModifier);
											TransmogBehavior.Instance.player_troop_transmogs.Add(character, transmog_equipments);
										}
									}
									else
										equipment[equipmentIndex] = new EquipmentElement(transmog_item, equipmentElement.ItemModifier);
							}
						}
					}
				}
			}
		}

		private static void ResetExistingTransmogs(CharacterObject character)
		{
			var equipments = character.BattleEquipments.ToList();
			for (int i = 0; i < equipments.Count; i++)
				for (var e = EquipmentIndex.ArmorItemBeginSlot; e < EquipmentIndex.HorseHarness; e++)
				{
					if (e == EquipmentIndex.ArmorItemEndSlot)
						e = EquipmentIndex.HorseHarness;
					if (equipments[i][e].Item?.StringId.StartsWith("TMOG_") == true)
						equipments[i][e] = new EquipmentElement(TransmogBehavior.Instance.transmogs_stat[equipments[i][e].Item], equipments[i][e].ItemModifier, equipments[i][e].CosmeticItem, equipments[i][e].IsQuestItem);
				}
		}

		public static EquipmentIndex ConvertTypeToIndex(ItemObject.ItemTypeEnum item_type)
		{
			EquipmentIndex equipment_index = EquipmentIndex.None;
			if (item_type == ItemObject.ItemTypeEnum.HeadArmor)
				equipment_index = EquipmentIndex.Head;
			else if (item_type == ItemObject.ItemTypeEnum.Cape)
				equipment_index = EquipmentIndex.Cape;
			else if (item_type == ItemObject.ItemTypeEnum.BodyArmor)
				equipment_index = EquipmentIndex.Body;
			else if (item_type == ItemObject.ItemTypeEnum.HandArmor)
				equipment_index = EquipmentIndex.Gloves;
			else if (item_type == ItemObject.ItemTypeEnum.LegArmor)
				equipment_index = EquipmentIndex.Leg;
			else if (item_type == ItemObject.ItemTypeEnum.HorseHarness)
				equipment_index = EquipmentIndex.HorseHarness;
			return equipment_index;
		}

		//[HarmonyPatch(typeof(Agent), "InitializeSpawnEquipment")]
		//public class set_Equipment_Patch
		//{
		//    public static void Prefix(Agent __instance, ref Equipment spawnEquipment)
		//    {
		//        if (!__instance?.Character?.IsHero == true && __instance?.Origin is PartyGroupAgentOrigin)
		//        {
		//            if ((__instance.Origin as PartyGroupAgentOrigin).Party?.Owner?.Clan == Clan.PlayerClan)
		//            {
		//                List<Equipment> transmog_equipments;
		//                if (!TransmogBehavior.Instance.player_troop_transmogs.TryGetValue(__instance.Character, out transmog_equipments))
		//                    return;
		//                List<Equipment> battle_equipments = __instance.Character.AllEquipments.Where(e => !e.IsCivilian).ToList();
		//                // Compare equipment with transmogged equipment sets to get match
		//                int index;
		//                bool match = false;
		//                for (index = 0; index < battle_equipments.Count; index++)
		//                {
		//                    match = true;
		//                    for (var e = EquipmentIndex.ArmorItemBeginSlot; e < EquipmentIndex.HorseHarness; e++)
		//                    {
		//                        if (e == EquipmentIndex.ArmorItemEndSlot)
		//                            e = EquipmentIndex.HorseHarness;
		//                        if (battle_equipments[index][e].Item != spawnEquipment[e].Item)
		//                        {
		//                            match = false;
		//                            break;
		//                        }
		//                    }
		//                    if (match)
		//                        break;
		//                }
		//                if (!match)
		//                    return;
		//                if (index >= transmog_equipments.Count || transmog_equipments[index] == null)
		//                    return;
		//                // Override with the transmogged elements
		//                Equipment equipment = transmog_equipments[index];
		//                for (var e = EquipmentIndex.ArmorItemBeginSlot; e < EquipmentIndex.HorseHarness; e++)
		//                {
		//                    if (e == EquipmentIndex.ArmorItemEndSlot)
		//                        e = EquipmentIndex.HorseHarness;
		//                    if (!equipment[e].IsEmpty)
		//                        spawnEquipment[e] = new EquipmentElement(equipment[e].Item, spawnEquipment[e].ItemModifier, spawnEquipment[e].CosmeticItem, spawnEquipment[e].IsQuestItem);
		//                }
		//            }
		//        }
		//    }
		//}

		public static bool GetIsClanOfPlayerFaction(this Clan clan)
		{
			return clan == Clan.PlayerClan || (MCMUISettings.PlayerKingdomTroopTransmogs && clan?.Kingdom?.RulingClan == Clan.PlayerClan);
		}

		[HarmonyPatch(typeof(Mission), "SpawnAgent")]
		public class SpawnAgent_Patch
		{
			public static bool IsOfPlayerFaction;
			public static void Prefix(AgentBuildData agentBuildData)
			{
				if ((agentBuildData.AgentOrigin as PartyGroupAgentOrigin)?.Party?.Owner?.Clan.GetIsClanOfPlayerFaction() == true
					|| (agentBuildData.AgentOrigin as PartyAgentOrigin)?.Party?.Owner?.Clan.GetIsClanOfPlayerFaction() == true
					|| (agentBuildData.AgentOrigin as SimpleAgentOrigin)?.Party?.Owner?.Clan.GetIsClanOfPlayerFaction() == true)
					IsOfPlayerFaction = true;
			}

			public static void Postfix()
			{
				IsOfPlayerFaction = false;
			}
		}

		[HarmonyPatch(typeof(GuardsCampaignBehavior), "PrepareGuardAgentDataFromGarrison")]
		public class PrepareGuardAgentDataFromGarrison_Patch
		{
			public static void Prefix()
			{
				if (Campaign.Current.GameMode == CampaignGameMode.Campaign)
					if (PlayerEncounter.LocationEncounter.Settlement.OwnerClan.GetIsClanOfPlayerFaction())
						SpawnAgent_Patch.IsOfPlayerFaction = true;
			}

			public static void Postfix()
			{
				SpawnAgent_Patch.IsOfPlayerFaction = false;
			}
		}

		[HarmonyPatch(typeof(PartyVM), "RefreshCurrentCharacterInformation")]
		public class RefreshCurrentCharacterInformation_Patch
		{
			public static void Prefix(PartyVM __instance)
			{
				if (__instance?.CurrentCharacter?.IsPrisoner == false && (
				__instance.CurrentCharacter.Side == PartyScreenLogic.PartyRosterSide.Right && __instance.PartyScreenLogic?.RightOwnerParty?.Owner?.Clan.GetIsClanOfPlayerFaction() == true ||
				__instance.CurrentCharacter.Side == PartyScreenLogic.PartyRosterSide.Left && __instance.PartyScreenLogic?.LeftOwnerParty?.Owner?.Clan.GetIsClanOfPlayerFaction() == true))
					SpawnAgent_Patch.IsOfPlayerFaction = true;
			}

			public static void Postfix()
			{
				SpawnAgent_Patch.IsOfPlayerFaction = false;
			}
		}

		[HarmonyPatch(typeof(PartyCharacterVM), "GetCharacterCode")]
		public class GetCharacterCode_Patch
		{
			public static void Prefix(PartyScreenLogic.TroopType type, PartyScreenLogic.PartyRosterSide side, PartyScreenLogic ____partyScreenLogic)
			{
				if (type != PartyScreenLogic.TroopType.Member)
					return;
				if ((side == PartyScreenLogic.PartyRosterSide.Left && ____partyScreenLogic.LeftPartyLeader?.HeroObject?.Clan?.GetIsClanOfPlayerFaction() == true) ||
					(side == PartyScreenLogic.PartyRosterSide.Right && ____partyScreenLogic.RightPartyLeader?.HeroObject?.Clan?.GetIsClanOfPlayerFaction() == true))
					SpawnAgent_Patch.IsOfPlayerFaction = true;
			}

			public static void Postfix()
			{
				SpawnAgent_Patch.IsOfPlayerFaction = false;
			}
		}

		[HarmonyPatch(typeof(RecruitVolunteerTroopVM), MethodType.Constructor)]
		[HarmonyPatch(new Type[] { typeof(RecruitVolunteerVM), typeof(CharacterObject), typeof(int), typeof(Action<RecruitVolunteerTroopVM>), typeof(Action<RecruitVolunteerTroopVM>) })]
		public class RecruitVolunteerTroopVM_Patch
		{
			public static void Prefix(RecruitVolunteerVM owner)
			{
				SpawnAgent_Patch.IsOfPlayerFaction = true;
			}

			public static void Postfix()
			{
				SpawnAgent_Patch.IsOfPlayerFaction = false;
			}
		}






		[HarmonyPatch(typeof(Equipment), "GetRandomEquipmentElements")]
		public class GetRandomEquipmentElements_Patch
		{
			private static List<Equipment> original_equipments;
			// Temporarily replace equipment list with transmog list if this agent is of player faction
			public static void Prefix(BasicCharacterObject character)
			{
				List<Equipment> transmog_equipments;
				if (SpawnAgent_Patch.IsOfPlayerFaction && !character.IsHero && TransmogBehavior.Instance.player_troop_transmogs.TryGetValue(character, out transmog_equipments))
				{
					original_equipments = Refs._equipments(Refs._equipmentRoster(character));
					List<Equipment> new_equipments = new List<Equipment>(original_equipments.Count);
					for (int i = 0; i < original_equipments.Count; i++)
					{
						new_equipments.Add(original_equipments[i].Clone());
						if (i < transmog_equipments.Count && transmog_equipments[i] != null)
						{
							for (var e = EquipmentIndex.ArmorItemBeginSlot; e < EquipmentIndex.HorseHarness; e++)
							{
								if (e == EquipmentIndex.ArmorItemEndSlot)
									e = EquipmentIndex.HorseHarness;
								if (!transmog_equipments[i][e].IsEmpty)
									new_equipments[i][e] = new EquipmentElement(transmog_equipments[i][e].Item, new_equipments[i][e].ItemModifier, new_equipments[i][e].CosmeticItem, new_equipments[i][e].IsQuestItem);
							}
						}
					}
					Refs._equipments(Refs._equipmentRoster(character)) = new_equipments;
				}
			}
			// Revert to original equipments
			public static void Postfix(BasicCharacterObject character)
			{
				if (original_equipments != null)
				{
					Refs._equipments(Refs._equipmentRoster(character)) = original_equipments;
					original_equipments = null;
				}
			}
		}

		[HarmonyPatch(typeof(BasicCharacterObject), "GetFirstEquipment")]
		public class GetFirstEquipment_Patch
		{
			public static void Postfix(BasicCharacterObject __instance, ref Equipment __result)
			{
				if (SpawnAgent_Patch.IsOfPlayerFaction && !__instance.IsHero && __result != null)
				{
					List<Equipment> transmog_equipments;
					if (TransmogBehavior.Instance.player_troop_transmogs.TryGetValue(__instance, out transmog_equipments))
					{
						__result = __result.Clone();
						for (var e = EquipmentIndex.ArmorItemBeginSlot; e < EquipmentIndex.HorseHarness; e++)
						{
							if (e == EquipmentIndex.ArmorItemEndSlot)
								e = EquipmentIndex.HorseHarness;
							if (!transmog_equipments[0][e].IsEmpty)
								__result[e] = new EquipmentElement(transmog_equipments[0][e].Item, __result[e].ItemModifier, __result[e].CosmeticItem, __result[e].IsQuestItem);
						}
					}
				}
			}
		}

		[HarmonyPatch(typeof(BasicCharacterObject), "get_Equipment")]
		public class get_Equipment_Patch
		{
			public static void Postfix(BasicCharacterObject __instance, ref Equipment __result)
			{
				if (SpawnAgent_Patch.IsOfPlayerFaction && __result != null)
				{
					List<Equipment> transmog_equipments;
					if (TransmogBehavior.Instance.player_troop_transmogs.TryGetValue(__instance, out transmog_equipments))
					{
						__result = __result.Clone();
						for (var e = EquipmentIndex.ArmorItemBeginSlot; e < EquipmentIndex.HorseHarness; e++)
						{
							if (e == EquipmentIndex.ArmorItemEndSlot)
								e = EquipmentIndex.HorseHarness;
							if (transmog_equipments[0]?[e].IsEmpty == false)
								__result[e] = new EquipmentElement(transmog_equipments[0][e].Item, __result[e].ItemModifier, __result[e].CosmeticItem, __result[e].IsQuestItem);
						}
					}
				}
			}
		}

		[HarmonyPatch(typeof(CharacterObject), "FirstBattleEquipment", MethodType.Getter)]
		public class get_FirstBattleEquipment_Patch
		{
			public static void Postfix(CharacterObject __instance, ref Equipment __result)
			{
				if (SpawnAgent_Patch.IsOfPlayerFaction && __result != null)
				{
					List<Equipment> transmog_equipments;
					if (TransmogBehavior.Instance.player_troop_transmogs.TryGetValue(__instance, out transmog_equipments))
					{
						__result = __result.Clone();
						for (var e = EquipmentIndex.ArmorItemBeginSlot; e < EquipmentIndex.HorseHarness; e++)
						{
							if (e == EquipmentIndex.ArmorItemEndSlot)
								e = EquipmentIndex.HorseHarness;
							if (transmog_equipments[0]?[e].IsEmpty == false)
								__result[e] = new EquipmentElement(transmog_equipments[0][e].Item, __result[e].ItemModifier, __result[e].CosmeticItem, __result[e].IsQuestItem);
						}
					}
				}
			}
		}

	}
}
