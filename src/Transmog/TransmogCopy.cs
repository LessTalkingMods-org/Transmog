using System.Xml.Linq;
using TaleWorlds.CampaignSystem.ViewModelCollection.Inventory;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TextCopy;

namespace Transmog
{
	class TransmogCopy
	{
		public static void SelectedItemCopy(ItemObject selected_item)
		{
			if (selected_item.HasWeaponComponent || selected_item.HasHorseComponent)
				return;
			string clipboard_string;
			if (selected_item.StringId.StartsWith("TMOG_") && TransmogBehavior.Instance.transmogs_mesh[selected_item] == TransmogBehavior.Instance.transmogs_stat[selected_item])
			{
				clipboard_string = "<TransmogData " + selected_item.ItemType.ToString() + "=\"" + "hidden" + "\" />";
				InformationManager.DisplayMessage(new InformationMessage("Transmog copy: Hidden", Colors.Yellow));
			}
			else
			{
				while (selected_item.StringId.StartsWith("TMOG_"))
					selected_item = TransmogBehavior.Instance.transmogs_mesh[selected_item]; // mesh_item is a transmogrified item, grab its original mesh_item
				clipboard_string = "<TransmogData " + selected_item.ItemType.ToString() + "=\"" + selected_item.StringId + "\" />";
				InformationManager.DisplayMessage(new InformationMessage("Transmog copy: " + selected_item.GetName(), Colors.Yellow));
			}
			ClipboardService.SetText(clipboard_string);
			TransmogInventoryScreen.clipboard_item = selected_item;
		}

		public static void EquipmentInventoryCopy()
		{
			SPInventoryVM vm = TransmogInventoryScreen.GetSPInventoryVM();
			XElement element = new XElement("TransmogData");
			XmlAddItemObject(element, vm.CharacterHelmSlot.ItemRosterElement.EquipmentElement.Item);
			XmlAddItemObject(element, vm.CharacterCloakSlot.ItemRosterElement.EquipmentElement.Item);
			XmlAddItemObject(element, vm.CharacterTorsoSlot.ItemRosterElement.EquipmentElement.Item);
			XmlAddItemObject(element, vm.CharacterGloveSlot.ItemRosterElement.EquipmentElement.Item);
			XmlAddItemObject(element, vm.CharacterBootSlot.ItemRosterElement.EquipmentElement.Item);
			XmlAddItemObject(element, vm.CharacterMountArmorSlot.ItemRosterElement.EquipmentElement.Item);
			ClipboardService.SetText(element.ToString());
			InformationManager.DisplayMessage(new InformationMessage("Transmog equipment copied!", Colors.Green));
		}

		public static void EquipmentPartyCopy(Equipment equipment)
		{
			XElement element = new XElement("TransmogData");
			XmlAddItemObject(element, equipment.GetEquipmentFromSlot(EquipmentIndex.Head).Item);
			XmlAddItemObject(element, equipment.GetEquipmentFromSlot(EquipmentIndex.Cape).Item);
			XmlAddItemObject(element, equipment.GetEquipmentFromSlot(EquipmentIndex.Body).Item);
			XmlAddItemObject(element, equipment.GetEquipmentFromSlot(EquipmentIndex.Gloves).Item);
			XmlAddItemObject(element, equipment.GetEquipmentFromSlot(EquipmentIndex.Leg).Item);
			XmlAddItemObject(element, equipment.GetEquipmentFromSlot(EquipmentIndex.HorseHarness).Item);
			ClipboardService.SetText(element.ToString());

		}

		static void XmlAddItemObject(XElement element, ItemObject item)
		{
			if (item != null)
			{
				if (item.StringId.StartsWith("TMOG_") && TransmogBehavior.Instance.transmogs_mesh[item] == TransmogBehavior.Instance.transmogs_stat[item])
					element.Add(new XAttribute(item.ItemType.ToString(), "hidden"));
				else
				{
					item = Transmogrifier.FindOriginal(item, ref TransmogBehavior.Instance.transmogs_mesh);
					element.Add(new XAttribute(item.ItemType.ToString(), item.StringId));
				}
			}
		}
	}
}
