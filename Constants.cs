using System.Linq;

namespace externallol
{
    public abstract class PluginInfo
    {
        public const string GUID = "sharpz.externallol";
        public const string Name = "external.lol";
        public const string Description = "a skid menu";
        public const string Version = "1.8.1";
        public const string SimpleVersion = "v18";

		public const string ExternalVersion = "1.4.3";

        public static string UseSimpleVersion()
        {
            if (Menu.Main.showSimpleVersion)
                return SimpleVersion;
            else
                return string.Empty;
        }
    }
}
