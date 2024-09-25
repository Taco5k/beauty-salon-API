using System.Globalization;
using System.Resources;
using System.Reflection;

namespace Stage.Core.Translations
{
    public static class Localizer
    {
        private static readonly ResourceManager ResourceManager;

        static Localizer()
        {
            ResourceManager = new ResourceManager("Stage.Core.Translations.Translation", Assembly.GetExecutingAssembly());
        }

        public static string GetLocalized(string key, string culture = null)
        {
            try
            {
                CultureInfo cultureInfo = string.IsNullOrEmpty(culture) ? CultureInfo.CurrentCulture : new CultureInfo(culture);

                return ResourceManager.GetString(key, cultureInfo) ?? key;
            }
            catch
            {
                return key;
            }
        }
    }
}