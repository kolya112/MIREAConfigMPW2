using INIManager;
using System;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("MIREAConfigMPW2.Tests")]

namespace MIREAConfigMPW2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            if (!InitConfig(Directory.GetCurrentDirectory() + "\\config.ini"))
                return;

            Console.WriteLine("Repository.Source: " + Global.Repository.Source);
            Console.WriteLine("Repository.TestMode: " + Global.Repository.TestMode);
            Console.WriteLine("Package.Name: " + Global.Package.Name);
            Console.WriteLine("Package.Version: " + Global.Package.Version);
            Console.WriteLine("Output.GraphPath: " + Global.GraphPath);
        }

        /// <summary>
        /// Загружает настройки из INI-файла.
        /// </summary>
        /// <param name="pathToConfig">Путь к файлу конфигурации.</param>
        /// <returns>True при успешной загрузке, иначе false.</returns>
        internal static bool InitConfig(string pathToConfig)
        {
            if (!File.Exists(pathToConfig))
            {
                Console.WriteLine("Файл конфигурации config.ini отсутствует");
                return false;
            }

            var iniManager = new HubManager(pathToConfig);

            if (!HasRequiredKeys(iniManager))
            {
                Console.WriteLine("Файл конфигурации имеет некорректную структуру");
                return false;
            }

            Global.Repository.Source = iniManager.GetString("Repository", "Source");

            if (!bool.TryParse(iniManager.GetString("Repository", "TestMode"), out bool testMode))
            {
                Console.WriteLine("Ключ TestMode содержит некорректное значение");
                return false;
            }

            Global.Repository.TestMode = testMode;
            Global.Package.Name = iniManager.GetString("Package", "Name");
            Global.Package.Version = iniManager.GetString("Package", "Version");
            Global.GraphPath = iniManager.GetString("Output", "GraphPath");

            return true;
        }

        /// <summary>
        /// Проверяет, что обязательные ключи имеют непустые значения.
        /// </summary>
        /// <param name="iniManager">Объект для чтения INI-файла.</param>
        /// <returns>True, если заполнены все обязательные ключи, иначе false.</returns>
        private static bool HasRequiredKeys(HubManager iniManager)
        {
            return iniManager.KeyExists("Repository", "Source")
                && iniManager.KeyExists("Repository", "TestMode")
                && iniManager.KeyExists("Package", "Name")
                && iniManager.KeyExists("Package", "Version")
                && iniManager.KeyExists("Output", "GraphPath");
        }
    }
}
