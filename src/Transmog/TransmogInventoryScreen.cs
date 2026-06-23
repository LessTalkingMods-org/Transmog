using HarmonyLib;
using SandBox.GauntletUI;
using SandBox.GauntletUI.Map;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.ViewModelCollection.Inventory;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.ScreenSystem;
using TextCopy;

namespace Transmog
{
	class TransmogInventoryScreen
	{
		public static ItemObject clipboard_item;

		[HarmonyPatch(typeof(GauntletMapBarGlobalLayer), "HandlePanelSwitching")]
		class HandlePanelSwitching_Patch
		{
			static bool Prefix()
			{
				if (InputKey.LeftControl.IsDown() &&
					(InputKey.C.IsReleased() || InputKey.V.IsReleased() || InputKey.H.IsReleased() || InputKey.R.IsReleased()))
					return false;
				return true;
			}
		}

		[HarmonyPatch(typeof(GauntletInventoryScreen), "OnFrameTick")]
		class GauntletInventoryScreen_Patch
		{
			static bool Prefix()
			{
				if (InputKey.LeftControl.IsDown() &&
					(InputKey.C.IsReleased() || InputKey.V.IsReleased() || InputKey.H.IsReleased() || InputKey.R.IsReleased()))
					return false;
				return true;
			}
			static void Postfix(GauntletInventoryScreen __instance)
			{
				if (InputKey.C.IsPressed() && InputKey.LeftControl.IsDown())
				{
					SPItemVM selected_SPItemVM = GetSelectedItemVM(GetSPInventoryVM(__instance));
					if (selected_SPItemVM != null)
						TransmogCopy.SelectedItemCopy(selected_SPItemVM.ItemRosterElement.EquipmentElement.Item);
					else
						TransmogCopy.EquipmentInventoryCopy();
				}
				else if (InputKey.V.IsPressed() && InputKey.LeftControl.IsDown())
				{
					SPItemVM selected_SPItemVM = GetSelectedItemVM(GetSPInventoryVM(__instance));
					if (selected_SPItemVM != null)
					{
						if (selected_SPItemVM.InventorySide == InventoryLogic.InventorySide.PlayerInventory)
							TransmogPaste.SelectedItemPaste(selected_SPItemVM);
						else if (selected_SPItemVM.InventorySide > InventoryLogic.InventorySide.PlayerInventory) // TODO: Was "InventorySide.Equipment", so test if this works for all new equipment sets
							TransmogPaste.SelectedEquipmentPaste(selected_SPItemVM);
					}
					else
						TransmogPaste.EquipmentPaste(ClipboardService.GetText());
				}
				else if (InputKey.H.IsPressed() && InputKey.LeftControl.IsDown())
				{
					SPItemVM selected_SPItemVM = GetSelectedItemVM(GetSPInventoryVM(__instance));
					if (selected_SPItemVM != null)
					{
						if (selected_SPItemVM.InventorySide == InventoryLogic.InventorySide.PlayerInventory)
							TransmogReset.SelectedItemHide(selected_SPItemVM);
						else if (selected_SPItemVM.InventorySide > InventoryLogic.InventorySide.PlayerInventory) // TODO: Was "InventorySide.Equipment", so test if this works for all new equipment sets
							TransmogReset.SelectedEquipmentHide(selected_SPItemVM);
					}
				}
				else if (InputKey.R.IsPressed())
				{
					if (InputKey.LeftControl.IsDown() && !InputKey.LeftShift.IsDown())
					{
						SPItemVM selected_SPItemVM = GetSelectedItemVM(GetSPInventoryVM(__instance));
						if (selected_SPItemVM != null)
						{
							if (selected_SPItemVM.InventorySide == InventoryLogic.InventorySide.PlayerInventory)
								TransmogReset.SelectedItemReset(selected_SPItemVM);
							else if (selected_SPItemVM.InventorySide > InventoryLogic.InventorySide.PlayerInventory) // TODO: Was "InventorySide.Equipment", so test if this works for all new equipment sets
								TransmogReset.SelectedEquipmentReset(selected_SPItemVM);
						}
						else
							TransmogReset.EquipmentReset();
					}
					//else if (InputKey.LeftControl.IsDown() && InputKey.LeftShift.IsDown())
					//{
					//    TransmogReset.ResetAllTransmogs();
					//    InventoryManager im = Traverse.Create(Campaign.Current).Field<InventoryManager>("_inventoryManager").Value;
					//    im.CloseInventoryPresentation();
					//}
				}
			}
		}

		// Quick-transmog when equiping item
		[HarmonyPatch(typeof(SPInventoryVM), "EquipEquipment")]
		class EquipEquipment_Patch
		{
			static void Prefix(SPInventoryVM __instance, SPItemVM itemVM, SPInventoryVM.EquipmentModes ____equipmentMode, ref ItemObject __state)
			{
				if (!Input.IsKeyDown(InputKey.LeftAlt))
					return;
				// Begin copy original method


				if (itemVM == null || string.IsNullOrEmpty(itemVM.StringId))
					return;
				SPItemVM spitemVM = new SPItemVM();
				spitemVM.RefreshWith(itemVM, Utils.GetEquipmentToInventorySide(____equipmentMode));
				if (!__instance.IsItemEquipmentPossible(spitemVM))
					return;
				SPItemVM itemFromIndex = Refs.GetItemFromIndex.Invoke(__instance, __instance.TargetEquipmentType);
				if (itemFromIndex != null && itemFromIndex.ItemRosterElement.EquipmentElement.Item == spitemVM.ItemRosterElement.EquipmentElement.Item && itemFromIndex.ItemRosterElement.EquipmentElement.ItemModifier == spitemVM.ItemRosterElement.EquipmentElement.ItemModifier)
					return;
				bool flag = itemFromIndex != null && itemFromIndex.ItemType != EquipmentIndex.None && InventoryLogic.IsEquipmentSide(itemVM.InventorySide);


				// End copy original method
				var existing_item = itemFromIndex.ItemRosterElement.EquipmentElement.Item;
				if (!flag)// && existing_item.StringId.StartsWith("TMOG_")) // && !new_item.StringId.StartsWith("TMOG_"))
					__state = existing_item;
			}

			static void Postfix(SPInventoryVM __instance, SPItemVM itemVM, ref ItemObject __state)
			{
				if (__state != null)
				{
					string item_type = itemVM.ItemRosterElement.EquipmentElement.Item.ItemType.ToString();
					XElement element = new XElement("TransmogData");
					element.SetAttributeValue(item_type, __state.StringId);
					TransmogPaste.EquipmentPaste(element.ToString());
					if (__state.StringId.StartsWith("TMOG_"))
						for (int i = __instance.RightItemListVM.Count - 1; i >= 0; i--)
							if (__instance.RightItemListVM[i].ItemRosterElement.EquipmentElement.Item == __state)
							{
								TransmogReset.SelectedItemReset(__instance.RightItemListVM[i]);
								return;
							}
				}
			}
		}

		[HarmonyPatch(typeof(SPInventoryVM), "ProcessSellItem")]
		class ProcessSellItem_Patch
		{
			static bool Prefix(SPInventoryVM __instance, SPItemVM item, bool cameFromTradeData)
			{
				if (__instance.IsTrading && item.ItemRosterElement.EquipmentElement.Item.StringId.StartsWith("TMOG_"))
				{
					var element = TransmogReset.SelectedItemReset(item, false);
					if (!element.IsInvalid())
						for (int i = __instance.RightItemListVM.Count - 1; i >= 0; i--)
							if (__instance.RightItemListVM[i].ItemRosterElement.EquipmentElement.IsEqualTo(element))
								Refs.ProcessSellItem(__instance, __instance.RightItemListVM[i], cameFromTradeData);
					return false;
				}
				return true;
			}
		}

		public static SPItemVM GetEquipmentSPItemVM(ItemObject.ItemTypeEnum item_type)
		{
			SPInventoryVM vm = GetSPInventoryVM();
			SPItemVM equipped_itemVM = null;
			if (item_type == ItemObject.ItemTypeEnum.HeadArmor)
				equipped_itemVM = vm.CharacterHelmSlot;
			else if (item_type == ItemObject.ItemTypeEnum.Cape)
				equipped_itemVM = vm.CharacterCloakSlot;
			else if (item_type == ItemObject.ItemTypeEnum.BodyArmor)
				equipped_itemVM = vm.CharacterTorsoSlot;
			else if (item_type == ItemObject.ItemTypeEnum.HandArmor)
				equipped_itemVM = vm.CharacterGloveSlot;
			else if (item_type == ItemObject.ItemTypeEnum.LegArmor)
				equipped_itemVM = vm.CharacterBootSlot;
			else if (item_type == ItemObject.ItemTypeEnum.HorseHarness)
				equipped_itemVM = vm.CharacterMountArmorSlot;
			return equipped_itemVM;
		}

		public static SPInventoryVM GetSPInventoryVM(GauntletInventoryScreen igs = null)
		{
			if (igs == null)
			{
				ScreenBase topScreen = ScreenManager.TopScreen;
				if (topScreen is GauntletInventoryScreen)
					return Refs.GauntletInventoryScreen_dataSource((GauntletInventoryScreen)topScreen);
				else
					return null;
			}
			return Refs.GauntletInventoryScreen_dataSource(igs);
		}

		public static SPItemVM GetSelectedItemVM(SPInventoryVM vm = null)
		{
			SPItemVM item = null;
			if (vm == null)
			{
				vm = GetSPInventoryVM();
				if (vm == null)
				{
					InformationManager.DisplayMessage(new InformationMessage("Transmog error: Cannot detect SPInventoryVM", Colors.Red));
					return item;
				}
			}
			item = Refs._selectedItem(vm);
			return item;
		}

		public static InventoryLogic GetInventoryLogic(SPInventoryVM vm = null)
		{
			if (vm == null)
			{
				vm = GetSPInventoryVM();
				if (vm == null)
					return null;
			}
			return Refs.SPInventoryVM_inventoryLogic(vm);
		}
	}

	public static class ExtensionMethods
	{

		public static void ReplaceSPItemVM(this SPItemVM clicked_itemVM, EquipmentElement new_element)
		{
			ScreenBase topScreen = ScreenManager.TopScreen;
			if (topScreen is GauntletInventoryScreen)
			{
				EquipmentElement remove_element = clicked_itemVM.ItemRosterElement.EquipmentElement;
				SPInventoryVM vm = Refs.GauntletInventoryScreen_dataSource((GauntletInventoryScreen)topScreen);
				InventoryLogic logic = Refs.SPInventoryVM_inventoryLogic(vm);
				ItemRoster[] rosters = Refs._rosters(logic);
				List<TransferCommandResult> list = new List<TransferCommandResult>();
				InventoryLogic.InventorySide inventorySide = InventoryLogic.InventorySide.PlayerInventory;

				ItemRosterElement elementCopyAtIndex = clicked_itemVM.ItemRosterElement;
				list.Add(new TransferCommandResult(InventoryLogic.InventorySide.PlayerInventory, elementCopyAtIndex, -1, elementCopyAtIndex.Amount - 1, EquipmentIndex.None, null));
				rosters[(int)inventorySide].AddToCounts(remove_element, -1);

				int add_index = rosters[(int)inventorySide].AddToCounts(new_element, 1);
				ItemRosterElement elementCopyAtIndex2 = rosters[(int)inventorySide].GetElementCopyAtIndex(add_index);
				list.Add(new TransferCommandResult(InventoryLogic.InventorySide.PlayerInventory, elementCopyAtIndex2, 1, elementCopyAtIndex2.Amount, EquipmentIndex.None, null));


				//Traverse.Create(logic).Method("SetCurrentStateAsInitial", new Type[] { }).GetValue();
				Refs.OnAfterTransfer(logic, list);

				List<SPItemVM> list2 = vm.RightItemListVM.ToList<SPItemVM>();
				if (list2[list2.Count - 1].ItemRosterElement.EquipmentElement.Item.Equals(new_element.Item))
				{
					for (int i = list2.Count - 1; i >= 0; i--)
					{
						if (list2[i].Equals(clicked_itemVM))
						{
							vm.RightItemListVM.Insert(i + 1, list2[list2.Count - 1]);
							vm.RightItemListVM.RemoveAt(list2.Count);
						}
					}
				}
				//rosters[(int)inventorySide].RemoveZeroCounts();
				Refs.RemoveZeroCountsFromRoster(rosters[(int)inventorySide]);
				//Traverse.Create<ItemRoster>().Method("RemoveZeroCountsFromRoster", new Type[] { typeof(ItemRoster), }).GetValue(rosters[(int)inventorySide]);
				Refs.ExecuteRemoveZeroCounts(vm);
			}
		}


	}
}
