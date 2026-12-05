//====================================================================================================================//
//=================================== By NoT-Difficult! ==============================================================//
//====================================================================================================================//
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using System.Reflection;
using SPTarkov.Server.Core.Helpers.Server;
using WTTServerCommonLib.Models;
//====================================================================================================================//
namespace MiyukiPropsDealer
{
    [Injectable(TypePriority = OnLoadOrder.TraderRegistration + 3)]
    public class CommonLibTrader
    (
        WTTServerCommonLib.WTTServerCommonLib wtt,
        ModHelper modHelper
    ) : IOnLoad
//====================================================================================================================//    
    {      
        //public const string _MiyukiTraderId = "6a2b2d6fce04bf77dbda0df2";
        public  async Task OnLoadAsync(CancellationToken cancellationToken)
        {
            var assembly = Assembly.GetExecutingAssembly();                                                             // Get your current assembly
            var pathToMod = modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());                // mod helper add db path
            //var modRoot = System.IO.Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            
            TraderIds.Add("Miyuki", "6a2b2d6fce04bf77dbda0df2");                                  // trader add
           
            //await wtt.CustomAssortSchemeService.CreateCustomAssortSchemes(assembly);
            //await wtt.CustomDialogueService.CreateCustomDialogues(assembly);
            
            //string CustomLocalesDirectory = Path.Combine("db", "CustomLocales");                                      // CustomLocal
            await wtt.CustomLocaleService.CreateCustomLocales(assembly);                                                // CustomLocal
            //await wtt.CustomLocaleService.CreateCustomLocales(assembly, CustomLocalesDirectory);                      // CustomLocal
            
            //string miyukiQuestsDirectory = Path.Combine("db", "Miyuki");                                              // QuestService
            await wtt.CustomQuestService.CreateCustomQuests(assembly);                                                  // QuestService 
            //await wtt.CustomQuestService.CreateCustomQuests(assembly, miyukiQuestsDirectory);                         // QuestService 
            
            //string questZonesDirectory = Path.Combine("db", "QuestZones");                                            // QuestZones
            await wtt.CustomQuestZoneService.CreateCustomQuestZones(assembly);                                          // QuestZones
            //await wtt.CustomQuestZoneService.CreateCustomQuestZones(assembly, questZonesDirectory);                   // QuestZones


            await Task.CompletedTask;
        }
    }
}
//====================================================================================================================//