using SandBox.GauntletUI;
using System;
using System.Collections.Generic;
using System.Reflection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.ViewModelCollection.Inventory;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;
using static HarmonyLib.AccessTools;

namespace Transmog
{
	public class Refs
	{
		public static void Test()
		{

		}
		//public static readonly FieldRef<InventoryManager, InventoryMode> _currentMode = FieldRefAccess<InventoryManager, InventoryMode>("_currentMode");
		//public static readonly FieldRef<InventoryManager, InventoryLogic> InventoryManager_inventoryLogic = FieldRefAccess<InventoryManager, InventoryLogic>("_inventoryLogic");
		public static readonly FieldRef<SPInventoryVM, InventoryLogic> SPInventoryVM_inventoryLogic = FieldRefAccess<SPInventoryVM, InventoryLogic>("_inventoryLogic");
		public static readonly FieldRef<SPInventoryVM, SPInventoryVM.EquipmentModes> SPInventoryVM__equipmentMode = FieldRefAccess<SPInventoryVM, SPInventoryVM.EquipmentModes>("_equipmentMode");

		public static readonly FieldRef<CharacterObject, Hero> _heroObject = FieldRefAccess<CharacterObject, Hero>("_heroObject");
		public static readonly FieldRef<SPInventoryVM, CharacterObject> _currentCharacter = FieldRefAccess<SPInventoryVM, CharacterObject>("_currentCharacter");

		public static readonly MethodInfo set__battleEquipment_Info = DeclaredPropertySetter(typeof(Hero), "_battleEquipment");
		public static readonly Action<Hero, Equipment> set__battleEquipment = MethodDelegate<Action<Hero, Equipment>>(set__battleEquipment_Info);


		public static readonly FieldRef<Hero, Clan> _clan = FieldRefAccess<Hero, Clan>("_clan");

		public static readonly FieldRef<BasicCharacterObject, MBEquipmentRoster> _equipmentRoster = FieldRefAccess<BasicCharacterObject, MBEquipmentRoster>("_equipmentRoster");
		public static readonly FieldRef<MBEquipmentRoster, List<Equipment>> _equipments = FieldRefAccess<MBEquipmentRoster, List<Equipment>>("_equipments");

		public static readonly MethodInfo GetItemFromIndex_Info = DeclaredMethod(typeof(SPInventoryVM), "GetItemFromIndex");
		public static readonly Func<SPInventoryVM, EquipmentIndex, SPItemVM> GetItemFromIndex = MethodDelegate<Func<SPInventoryVM, EquipmentIndex, SPItemVM>>(GetItemFromIndex_Info);

		public static readonly MethodInfo ProcessSellItem_Info = DeclaredMethod(typeof(SPInventoryVM), "ProcessSellItem");
		public static readonly Action<SPInventoryVM, SPItemVM, bool> ProcessSellItem = MethodDelegate<Action<SPInventoryVM, SPItemVM, bool>>(ProcessSellItem_Info);

		public static readonly MethodInfo ExecuteRemoveZeroCounts_Info = DeclaredMethod(typeof(SPInventoryVM), "ExecuteRemoveZeroCounts");
		public static readonly Action<SPInventoryVM> ExecuteRemoveZeroCounts = MethodDelegate<Action<SPInventoryVM>>(ExecuteRemoveZeroCounts_Info);

		public static readonly MethodInfo RefreshInformationValues_Info = DeclaredMethod(typeof(SPInventoryVM), "RefreshInformationValues");
		public static readonly Action<SPInventoryVM> RefreshInformationValues = MethodDelegate<Action<SPInventoryVM>>(RefreshInformationValues_Info);

		public static readonly MethodInfo GetCurrentMarketDataForPlayer_Info = DeclaredMethod(typeof(Helpers.InventoryScreenHelper), "GetCurrentMarketDataForPlayer");
		public static readonly Func<IMarketData> GetCurrentMarketDataForPlayer = MethodDelegate<Func<IMarketData>>(GetCurrentMarketDataForPlayer_Info);

		public static readonly MethodInfo SetCharacterObject_Info = DeclaredMethod(typeof(Hero), "SetCharacterObject");
		public static readonly Action<Hero, CharacterObject> SetCharacterObject = MethodDelegate<Action<Hero, CharacterObject>>(SetCharacterObject_Info);

		public static readonly MethodInfo BeforeLoad_Info = DeclaredMethod(typeof(MBObjectBase), "BeforeLoad");
		public static readonly Action<MBObjectBase> BeforeLoad = MethodDelegate<Action<MBObjectBase>>(BeforeLoad_Info);

		public static readonly MethodInfo get_IsRegistered_Info = DeclaredPropertyGetter(typeof(MBObjectBase), "IsRegistered");
		public static readonly Func<MBObjectBase, bool> get_IsRegistered = MethodDelegate<Func<MBObjectBase, bool>>(get_IsRegistered_Info);

		public static readonly FieldRef<GauntletInventoryScreen, SPInventoryVM> GauntletInventoryScreen_dataSource = FieldRefAccess<GauntletInventoryScreen, SPInventoryVM>("_dataSource");
		//public static readonly FieldRef<GauntletPartyScreen, PartyVM> GauntletPartyScreen_dataSource = FieldRefAccess<GauntletPartyScreen, PartyVM>("_dataSource");

		public static readonly FieldRef<SPInventoryVM, SPItemVM> _selectedItem = FieldRefAccess<SPInventoryVM, SPItemVM>("_selectedItem");

		public static readonly FieldRef<InventoryLogic, ItemRoster[]> _rosters = FieldRefAccess<InventoryLogic, ItemRoster[]>("_rosters");

		public static readonly MethodInfo OnAfterTransfer_Info = DeclaredMethod(typeof(InventoryLogic), "OnAfterTransfer");
		public static readonly Action<InventoryLogic, List<TransferCommandResult>> OnAfterTransfer = MethodDelegate<Action<InventoryLogic, List<TransferCommandResult>>>(OnAfterTransfer_Info);

		public static readonly MethodInfo RemoveZeroCountsFromRoster_Info = DeclaredMethod(typeof(ItemRoster), "RemoveZeroCountsFromRoster");
		public static readonly Action<ItemRoster> RemoveZeroCountsFromRoster = MethodDelegate<Action<ItemRoster>>(RemoveZeroCountsFromRoster_Info);


		//public static readonly MethodInfo set_Item_Info = DeclaredPropertySetter(typeof(EquipmentElement), "Item");
		//public static readonly Action<EquipmentElement, ItemObject> SetEquipmentElementItem = MethodDelegate<Action<EquipmentElement, ItemObject>>(set_Item_Info);


	}
}
