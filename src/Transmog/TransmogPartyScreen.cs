using HarmonyLib;
using SandBox.GauntletUI;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.ViewModelCollection.Party;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;

namespace Transmog
{
	class TransmogPartyScreen
	{
		[HarmonyPatch(typeof(GauntletPartyScreen), "OnFrameTick")]
		class GauntletPartyScreen_Patch
		{
			static bool Prefix()
			{
				if (InputKey.LeftControl.IsDown() &&
					(InputKey.C.IsReleased() || InputKey.V.IsReleased() || InputKey.H.IsReleased() || InputKey.R.IsReleased()))
					return false;
				return true;
			}
			static CharacterObject last_character;
			static int equipment_index = 0;
			static List<Equipment> equipments;
			static void Postfix(GauntletPartyScreen __instance, PartyVM ____dataSource)
			{
				if (InputKey.C.IsPressed() && InputKey.LeftControl.IsDown() && (__instance.Layers.Count == 1 || !__instance.Layers.Last().IsFocusLayer))
				{
					CharacterObject current_character = ____dataSource.CurrentCharacter.Character;
					if (current_character == last_character)
					{
						if (equipment_index < equipments.Count() - 1)
							equipment_index++;
						else
							equipment_index = 0;
					}
					else
					{
						equipment_index = 0;
						last_character = current_character;
						equipments = current_character.BattleEquipments.ToList();
					}
					TransmogCopy.EquipmentPartyCopy(equipments[equipment_index]);
					InformationManager.DisplayMessage(new InformationMessage("Transmog equipment set " + (equipment_index + 1) + " copied!", Colors.Green));
				}
				else if (InputKey.T.IsPressed() && InputKey.LeftControl.IsDown() && (__instance.Layers.Count == 1 || !__instance.Layers.Last().IsFocusLayer))
				{
					if (!____dataSource.CurrentCharacter.Character.IsHero)
					{
						TransmogTroops.OpenInventoryScreenTransmogVariants(MobileParty.MainParty, ____dataSource.CurrentCharacter.Character);
					}
				}
			}
		}
	}
}
