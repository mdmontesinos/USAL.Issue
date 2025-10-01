using Oqtane.Models;
using Oqtane.Modules;

namespace USAL.Issue.MyModule
{
    public class ModuleInfo : IModule
    {
        public ModuleDefinition ModuleDefinition => new ModuleDefinition
        {
            Name = "MyModule",
            Description = "Example module",
            Version = "1.0.0",
            ServerManagerType = "USAL.Issue.Manager.MyModuleManager, USAL.Issue.Server.Oqtane",
            ReleaseVersions = "1.0.0",
            Dependencies = "USAL.Issue.Shared.Oqtane",
            PackageName = "USAL.Issue" 
        };
    }
}
