using HarmonyLib;
using SandBox.GauntletUI.Encyclopedia;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Items;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Pages;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;

namespace Transmog
{
	public class TransmogEncyclopedia
	{
		[HarmonyPatch(typeof(EncyclopediaData), "OnTick")]
		class EncyclopediaData_Patch
		{
			static void Postfix(EncyclopediaData __instance, EncyclopediaPageVM ____activeDatasource, TutorialContexts ____prevContext)
			{
				if (____activeDatasource is EncyclopediaUnitPageVM && ____prevContext != TutorialContexts.InventoryScreen)
				{
					if (InputKey.T.IsPressed() && InputKey.LeftControl.IsDown())
					{
						var tree = (____activeDatasource as EncyclopediaUnitPageVM).Tree;
						var unit_vm = FindActiveTroop(tree);
						if (unit_vm != null)
						{
							CharacterObject unit = Traverse.Create(unit_vm).Field<CharacterObject>("_character").Value;
							if (unit?.IsHero == false)
							{
								TransmogTroops.OpenInventoryScreenTransmogVariants(MobileParty.MainParty, unit);
								____activeDatasource.Refresh();
							}
						}
					}
					else if (InputKey.C.IsPressed() && InputKey.LeftControl.IsDown())
					{
						var equipment = (____activeDatasource as EncyclopediaUnitPageVM).CurrentSelectedEquipmentSet.EquipmentSet;
						TransmogCopy.EquipmentPartyCopy(equipment);
						InformationManager.DisplayMessage(new InformationMessage("Transmog equipment set " + (____activeDatasource as EncyclopediaUnitPageVM).EquipmentSetText.Split('/')[0].ToCharArray().Last() + " copied!", Colors.Green));
					}
				}
			}
		}

		private static EncyclopediaUnitVM FindActiveTroop(EncyclopediaTroopTreeNodeVM tree_node)
		{
			if (tree_node.IsActiveUnit)
				return tree_node.Unit;
			else
			{
				foreach (EncyclopediaTroopTreeNodeVM branch in tree_node.Branch)
				{
					var unit = FindActiveTroop(branch);
					if (unit != null)
						return unit;
				}
			}
			return null;
		}


		//[HarmonyPatch(typeof(HeroViewModel), "FillFrom")]
		//    class HeroViewModel_Patch
		//{
		//    static bool Prefix(HeroViewModel __instance, Equipment ____equipment, Hero hero, int seed = -1, bool useCivilian = false)
		//    {
		//        if (FaceGen.GetMaturityTypeWithAge(hero.Age) > BodyMeshMaturityType.Child)
		//        {
		//            CharacterObject character = hero.CharacterObject;
		//            if (FaceGen.GetMaturityTypeWithAge(character.Age) > BodyMeshMaturityType.Child)
		//            {
		//                if (character.Culture != null)
		//                {
		//                    __instance.ArmorColor1 = character.Culture.Color;
		//                    __instance.ArmorColor2 = character.Culture.Color2;
		//                }
		//                __instance.CharStringId = character.StringId;
		//                __instance.IsFemale = character.IsFemale;
		//                __instance.BodyProperties = character.GetBodyProperties(character.Equipment, seed).ToString();
		//                Equipment equipment1 = character.Equipment;
		//                __instance.MountCreationKey = MountCreationKey.GetRandomMountKey((equipment1 != null) ? equipment1[10].Item : null, Common.GetDJB2(character.StringId)).ToString();
		//                Equipment equipment2a = character.Equipment;
		//                ____equipment = ((equipment2a != null) ? equipment2a.Clone(false) : null);
		//                Equipment equipment3a = ____equipment;
		//                __instance.HasMount = (((equipment3a != null) ? equipment3a[10].Item : null) != null);
		//                Equipment equipment4 = ____equipment;
		//                __instance.EquipmentCode = ((equipment4 != null) ? equipment4.CalculateEquipmentCode() : null);
		//            }
		//            //base.FillFrom(hero.CharacterObject, seed);
		//            __instance.MountCreationKey = MountCreationKey.GetRandomMountKey(hero.CharacterObject.Equipment[10].Item, hero.CharacterObject.GetMountKeySeed()).ToString();
		//            __instance.IsDead = hero.IsDead;
		//            if (hero.Noncombatant || useCivilian)
		//            {
		//                Equipment civilianEquipment = hero.CivilianEquipment;
		//                ____equipment = ((civilianEquipment != null) ? civilianEquipment.Clone(false) : null);
		//            }
		//            else
		//            {
		//                Equipment battleEquipment = hero.BattleEquipment;
		//                ____equipment = ((battleEquipment != null) ? battleEquipment.Clone(false) : null);
		//            }
		//            Equipment equipment = ____equipment;
		//            __instance.EquipmentCode = ((equipment != null) ? equipment.CalculateEquipmentCode() : null);
		//            Equipment equipment2 = ____equipment;
		//            __instance.HasMount = (((equipment2 != null) ? equipment2[10].Item : null) != null);
		//            if (((hero != null) ? hero.ClanBanner : null) != null)
		//            {
		//                __instance.BannerCodeText = BannerCode.CreateFrom(hero.ClanBanner).Code;
		//            }
		//            IFaction mapFaction = hero.MapFaction;
		//            __instance.ArmorColor1 = ((mapFaction != null) ? mapFaction.Color : 0U);
		//            IFaction mapFaction2 = hero.MapFaction;
		//            __instance.ArmorColor2 = ((mapFaction2 != null) ? mapFaction2.Color2 : 0U);
		//        }
		//        return false;
		//    }
		//}

	}
}
