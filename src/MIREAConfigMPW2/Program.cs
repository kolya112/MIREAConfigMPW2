using System;
using System.Runtime.CompilerServices;
using INIManager;
using MIREAConfigMPW2.Models;

[assembly: InternalsVisibleTo("MIREAConfigMPW2.Tests")]

namespace MIREAConfigMPW2
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            if (!InitConfig(Directory.GetCurrentDirectory() + "\\config.ini"))
                return;

            string apkIndexContent;
            if (Global.Repository.TestMode)
            {
                string? testContent = await RepositoryManager.InitLocalRepository();
                if (testContent != null)
                    apkIndexContent = testContent;
                else return;
            }
            else
            {
                if (!await RepositoryManager.InitRemoteRepository()) return;

                string? testContent = await RepositoryManager.DecompressArchive();
                if (testContent != null)
                    apkIndexContent = testContent;
                else return;
            }

            RepositoryManager.ParsePackages(apkIndexContent);

            PackageModel? userPickedPackage = Global.Packages
                .Where(x => x.Name == Global.Package.Name && x.Version == Global.Package.Version).FirstOrDefault();
            if (userPickedPackage == null)
            {
                Console.Error.WriteLine("Пакета с указанным названием и версией не существует");
                return;
            }

            SaveDependencyGraph(userPickedPackage);
        }

        private static void SaveDependencyGraph(PackageModel package)
        {
            try
            {
                List<PackageModel> packages = GraphManager.Traversal(package);
                GraphVisualizer.SaveGraph(packages, Global.GraphPath);
                Console.WriteLine($"Граф зависимостей сохранен в {Global.GraphPath}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Не удалось сохранить граф зависимостей: {ex.Message}");
                Environment.ExitCode = 1;
            }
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
                Console.Error.WriteLine("Файл конфигурации config.ini отсутствует");
                return false;
            }

            var iniManager = new HubManager(pathToConfig);

            if (!HasRequiredKeys(iniManager))
            {
                Console.Error.WriteLine("Файл конфигурации имеет некорректную структуру");
                return false;
            }

            Global.Repository.Source = iniManager.GetString("Repository", "Source");

            if (!bool.TryParse(iniManager.GetString("Repository", "TestMode"), out bool testMode))
            {
                Console.Error.WriteLine("Ключ TestMode содержит некорректное значение");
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
