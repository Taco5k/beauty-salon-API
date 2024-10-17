using System.Globalization;
using System.Resources;
using System.Reflection;
using Hangfire.Dashboard.Resources;

namespace Stage.Core.Translations
{
    public static class Localizer
    {
        private static readonly ResourceManager ResourceManager;

        static Localizer()
        {
            ResourceManager = new ResourceManager("Stage.Core.Translations.Translation", Assembly.GetExecutingAssembly());
        }

        public static string GetLocalized(string key, string culture = null, params object[] args)
        {
            try
            {
                CultureInfo cultureInfo = string.IsNullOrEmpty(culture) ? CultureInfo.CurrentCulture : new CultureInfo(culture);

                string localizedString = ResourceManager.GetString(key, cultureInfo) ?? key;

                if (String.IsNullOrEmpty(localizedString))
                    localizedString = key;

                localizedString = String.Format(localizedString, args);

                return localizedString;
            }
            catch
            {
                return key;
            }
        }
    }
}