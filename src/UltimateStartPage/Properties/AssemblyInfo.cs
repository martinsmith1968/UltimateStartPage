using System.Reflection;
using System.Runtime.InteropServices;
using UltimateStartPage;

[assembly: AssemblyTitle(Vsix.Name)]
[assembly: AssemblyDescription(Vsix.Description)]
[assembly: AssemblyCompany(Vsix.Author)]
[assembly: AssemblyProduct(Vsix.Name)]
[assembly: AssemblyCopyright(Vsix.Author)]
[assembly: ComVisible(false)]

// Assembly and file versions stay fixed: each segment is limited to 65534, which the date/run based build version can exceed.
// The full version (the .vsix and Marketplace version) is the informational version.
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: AssemblyInformationalVersion(Vsix.Version)]
