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
        /// Инициализация конфига
        /// </summary>
        /// <returns>true - если успешно, иначе false</returns>
        internal static bool InitConfig(string pathToConfig)
        {
            if (File.Exists(pathToConfig))
            {
                var iniManager = new HubManager(pathToConfig);

                if (iniManager.KeyExists("Repository", "Source")
                    && iniManager.KeyExists("Repository", "TestMode")
                    && iniManager.KeyExists("Package", "Name")
                    && iniManager.KeyExists("Package", "Version")
                    && iniManager.KeyExists("Output", "GraphPath"))
                {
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
                else
                    Console.WriteLine("Файл конфигурации имеет некорректную структуру");
            }
            else
                Console.WriteLine("Файл конфигурации config.ini отсутствует");

            return false;
        }
    }
}
