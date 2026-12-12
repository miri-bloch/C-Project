
namespace DalApi;

using System.Xml.Linq;

static class DalConfig
{
    internal static string s_dalName;
    internal static Dictionary<string, string> s_dalPackages;

    static DalConfig()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        string? configPath = null;

        while (directory is not null)
        {
            string candidate = Path.Combine(directory.FullName, "xml", "dal-config.xml.txt");
            if (File.Exists(candidate))
            {
                configPath = candidate;
                break;
            }

            directory = directory.Parent;
        }

        XElement dalConfig = configPath is not null
            ? XElement.Load(configPath)
            : throw new DalConfigException("dal-config.xml file is not found");

        s_dalName =
           dalConfig.Element("dal")?.Value ?? throw new DalConfigException("<dal> element is missing");

        var packages = dalConfig.Element("dal-packages")?.Elements() ??
  throw new DalConfigException("<dal-packages> element is missing");
        s_dalPackages = packages.ToDictionary(p => "" + p.Name, p => p.Value);
    }
}
[Serializable]
public class DalConfigException : Exception
{
    public DalConfigException(string msg) : base(msg) { }
    public DalConfigException(string msg, Exception ex) : base(msg, ex) { }
}
