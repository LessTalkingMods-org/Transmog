using System;
using System.Text;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.CampaignSystem.ViewModelCollection.Inventory;


namespace Transmog
{
	public static class Utils
	{
		public static string FlattenException(this Exception exception)
		{
			var stringBuilder = new StringBuilder();

			while (exception != null)
			{
				stringBuilder.AppendLine(exception.Message);
				stringBuilder.AppendLine(exception.StackTrace);

				exception = exception.InnerException;
			}

			return stringBuilder.ToString();
		}

		// Cloned private method from SPInventoryVM
		public static InventoryLogic.InventorySide GetEquipmentToInventorySide(SPInventoryVM.EquipmentModes equipmentMode)
		{
			switch (equipmentMode)
			{
				case SPInventoryVM.EquipmentModes.Civilian:
					return InventoryLogic.InventorySide.CivilianEquipment;
				case SPInventoryVM.EquipmentModes.Battle:
					return InventoryLogic.InventorySide.BattleEquipment;
				case SPInventoryVM.EquipmentModes.Stealth:
					return InventoryLogic.InventorySide.StealthEquipment;
				default:
					return InventoryLogic.InventorySide.None;
			}
		}
	}
}