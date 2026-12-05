//====================================================================================================================//
//=================================== By NoT-Difficult! ==============================================================//
//====================================================================================================================//
using Path = System.IO.Path;
//====================================================================================================================//
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Routers;
using SPTarkov.Server.Core.Utils;
using System.Reflection;
using SPTarkov.Common.Models.Logging;
//====================================================================================================================//
namespace MiyukiPropsDealer;
//====================================================================================================================//
[Injectable(TypePriority = OnLoadOrder.TraderRegistration + 1)]//[Injectable(TypePriority = OnLoadOrder.PostLoad + 1)]
//public class MpdBasicModInfo(
public class AddTraderWithAssortJson(
    ModHelper modHelper,
    ImageRouter imageRouter,
    //ISptLogger<MpdBasicModInfo> logger,
    TraderConfig traderConfig,
    RagfairConfig ragfairConfig,
    TimeUtil timeUtil,
    AddCustomTraderHelper addCth                                                                                        // This is a custom class we add for this mod, we made it injectable so it can be accessed like other classes here
) : IOnLoad
{
    //private readonly TraderConfig _traderConfig = cfgServer.GetConfig<TraderConfig>();
    //private readonly RagfairConfig _ragfairConfig = cfgServer.GetConfig<RagfairConfig>();
    //private ItemConfig itemConfig = configServer.GetConfig<ItemConfig>();                                             // soon
    
    //public Task OnLoad()
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        //var assembly = Assembly.GetExecutingAssembly();                                                               // Get your current assembly (WTT)
        var pathToMod = modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());                    // A path to the mods files we use below
        var traderImagePath = Path.Combine(pathToMod, "db/Miyuki/images/Miyuki2027.png");                               // A relative path to the trader icon to show
        var traderBase = modHelper.GetJsonDataFromFile<TraderBase>(pathToMod, "db/Miyuki/base.json");          // The base j son containing trader settings we will add to the server
        
        imageRouter.AddRoute(traderBase.Avatar!.Replace(".png", ""), traderImagePath);                                  // Create a helper class and use it to register our traders image/icon + set its stock refresh time
        addCth.SetTraderUpdateTime(traderConfig, traderBase, timeUtil.GetHoursAsSeconds(1), timeUtil.GetHoursAsSeconds(2));
        
        ragfairConfig.Traders.TryAdd(traderBase.Id, true);                                                              // Add our trader to the config file, this lets it be seen by the flea market
        //{ logger.Warning($"Trader {traderBase.Id} already in Rag fair config.");}
        addCth.AddTraderWithEmptyAssortToDb(traderBase);
        
        //addCth.AddTraderToLocales(traderBase, "Miyuki", "Secret experiment number C416. developed at TerraGroup Labs.");
        
        var assort = modHelper.GetJsonDataFromFile<TraderAssort>(pathToMod, "db/Miyuki/assort.json");          // Get the assort data from JSON
        addCth.OverwriteTraderAssort(traderBase.Id, assort);                                                         // Save the data we loaded above into the trader we've made
        //logger.Info($"Trader {traderBase.Nickname} loaded successfully.");                                              // log 
        
        return Task.CompletedTask;                                                                                      // Send back a success to the server to say our trader is good to go
    }
}
//====================================================================================================================// end