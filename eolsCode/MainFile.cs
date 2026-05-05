using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.ValueProps;

namespace eols.eolsCode;

//You're recommended but not required to keep all your code in this package and all your assets in the eols folder.
[ModInitializer(nameof(Initialize))]
public partial class MainFile : Node
{
    public const string ModId = "eols"; //At the moment, this is used only for the Logger and harmony names.

    public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } =
        new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);
    
    private static ulong _energyCount = 0;
    private static ulong _starCount = 0;
    private static ulong _playCount = 0;

    public static void Initialize()
    {
        Harmony harmony = new(ModId);

        harmony.PatchAll();

        MainFile.Logger.Info("Some useful information.-------------------------------------------------------------");
    }
    
    
    [HarmonyPatch(typeof(CardModel))]
    [HarmonyPatch("SpendEnergy")] // if possible use nameof() here
    class Patch01
    {

        static void Prefix(int amount)
        {
            _energyCount = _energyCount + (ulong) amount;
            MainFile.Logger.Info("Energy Spent, " + _energyCount);

        }
    }
    
    [HarmonyPatch(typeof(CardModel))]
    [HarmonyPatch("SpendStars")] // if possible use nameof() here
    class Patch02
    {

        static void Prefix(int amount)
        {
            _starCount = _starCount + (ulong) amount;
            MainFile.Logger.Info("Stars Spent, " + _starCount);

        }
    }
    
    [HarmonyPatch(typeof(CardModel))]
    [HarmonyPatch(nameof(CardModel.OnPlayWrapper))] // if possible use nameof() here
    class Patch03
    {

        static void Prefix(CardModel __instance, Creature target)
        {
            CombatState combatState = __instance.CombatState;
            int playCount =  __instance.GetEnchantedReplayCount() + 1;
            _playCount += (ulong) Hook.ModifyCardPlayCount(combatState, __instance, playCount, target, out List<AbstractModel> modifyingModels);
            
            MainFile.Logger.Info("Cards Played, " + _playCount);

        }
    }
    
    [HarmonyPatch(typeof(CardModel))]
    [HarmonyPatch(nameof(CardModel.OnPlayWrapper))] // if possible use nameof() here
    class Patch04
    {

        static void Prefix(CardModel __instance, Creature target)
        {
            CombatState combatState = __instance.CombatState;
            
            foreach (Creature c in combatState.Creatures)
            {
                MainFile.Logger.Info(c.Name + " Health: " + c.CurrentHp + " Block: " + c.Block);
            }
        }
        
        static void Postfix(CardModel __instance)
        {
            CombatState combatState = __instance.CombatState;

            foreach (Creature c in combatState.Creatures)
            {
                MainFile.Logger.Info(c.Name + " Health: " + c.CurrentHp + " Block: " + c.Block);
            }
            

        }
    }
    
    [HarmonyPatch(typeof(Creature))]
    [HarmonyPatch(nameof(Creature.LoseHpInternal))] // if possible use nameof() here
    class Patch05
    {
        static void Postfix(Creature __instance, DamageResult __result)
        {
            MainFile.Logger.Info(__instance.Name + " Lost Hp: " + __result.TotalDamage);
        }


        [HarmonyPatch(typeof(Creature))]
        [HarmonyPatch(nameof(Creature.DamageBlockInternal))] // if possible use nameof() here
        class Patch06
        {
            static void Postfix(Creature __instance, ValueProp props, decimal __result)
            {
                MainFile.Logger.Info(__instance.Name + " Blocked: " + __result);
                props.
            }
        }
    }
    
}