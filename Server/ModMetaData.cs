//====================================================================================================================//
//=================================== By NoT-Difficult! ==============================================================//
//====================================================================================================================//
namespace MiyukiPropsDealer;
//====================================================================================================================//
using SPTarkov.Server.Core.Models.Spt.Mod;
//====================================================================================================================//
public record ModMetadata : IModMetadata //AbstractModMetadata
{
    public string ModGuid { get; init; } = "com.NoTDifficult.MiyukiPropsDealer";
    public string Name { get; init; } = "MiyukiPropsDealer";
    public string Author { get; init; } = "NoTDifficult";
    public List<string>? Contributors { get; init; } = [];
    public SemanticVersioning.Version Version { get; init; } = new("3.0.0");
    public SemanticVersioning.Range SptVersion { get; init; } = new("~4.1.6");
    public bool HasPrepatcher { get; init; } = false;
    public List<string>? Incompatibilities { get; init; } = null;
    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; } = new()
    {
        {
            "com.wtt.commonlib", new SemanticVersioning.Range("~3.0.6") 
        }
    };
    public string? Url { get; init; } = "https://github.com/notdifficult/SPT-Miyuki-props-dealer";
    //public bool? IsBundleMod { get; init; } = true;
    public string License { get; init; } = "MIT";
}
//====================================================================================================================//