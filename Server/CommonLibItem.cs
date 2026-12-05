//====================================================================================================================//
//=================================== By NoT-Difficult! ==============================================================//
//====================================================================================================================//
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using System.Reflection;
//====================================================================================================================//
namespace MiyukiPropsDealer
{
    [Injectable(TypePriority = OnLoadOrder.Preload + 2)]
    public class CommonLibItem
    (
        WTTServerCommonLib.WTTServerCommonLib wtt
    ) : IOnLoad
//====================================================================================================================//    
    {      
        public  async Task OnLoadAsync(CancellationToken cancellationToken)
        {
            var assembly = Assembly.GetExecutingAssembly();                                                             // Get your current assembly
            //var pathToMod = modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());                // mod helper add db path
            //var modRoot = System.IO.Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            
            //==========================================================================================================//  soon 
            //await wttCommon.CustomBuffService.CreateCustomBuffs(assembly);
            //==========================================================================================================//  soon 
            //string hideoutRecipesDirectory = Path.Combine("db", "HideoutRecipes");
            //await wtt.CustomHideoutRecipeService.CreateHideoutRecipes(assembly, hideoutRecipesDirectory);
            //==========================================================================================================//  soon 
            //string lootSpawnDirectory = Path.Combine("db", "LootSpawns");
            //await wtt.CustomLootspawnService.CreateCustomLootSpawns(assembly, lootSpawnDirectory);
            //==========================================================================================================//  soon 
            //string lootSpawnQuestsDirectory = Path.Combine("db", "LootSpawnsQuests");
            //await wtt.CustomLootspawnService.CreateCustomLootSpawns(assembly);
            //await wtt.CustomLootspawnService.CreateCustomLootSpawns(assembly, lootSpawnQuestsDirectory);
            //==========================================================================================================//  soon 
            
            //string itemConfigsDirectory = Path.Combine("db", "Items");                                                // CustomItems
            await wtt.CustomItemServiceExtended.CreateCustomItems(assembly);                                            // CustomItems
            //await wtt.CustomItemServiceExtended.CreateCustomItems(assembly, itemConfigsDirectory);                    // CustomItems

            await Task.CompletedTask;
        }
    }
}
//====================================================================================================================//