using MIREAConfigMPW2.Models;
using System;
using System.Formats.Tar;
using System.IO.Compression;

namespace MIREAConfigMPW2
{
    internal class RepositoryManager
    {
        /// <summary>
        /// Инициализация удаленного репозитория
        /// </summary>
        /// <returns>true, если успешно, иначе false</returns>
        internal static async Task<bool> InitRemoteRepository()
        {
            try
            {
                using var http = new HttpClient();
                await using var fileStream = File.Create(Directory.GetCurrentDirectory() + "\\APKINDEX.tar.gz.cache");
                await using var httpStream = 
                    await http.GetStreamAsync(Global.Repository.Source.TrimEnd('/') + "/APKINDEX.tar.gz");
                await httpStream.CopyToAsync(fileStream);
                return true;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex);
                return false;
            }
        }

        /// <summary>
        /// Инициализация локального репозитория
        /// </summary>
        /// <returns>Содержимое APKINDEX или null</returns>
        internal static async Task<string?> InitLocalRepository()
        {
            if (!File.Exists(Global.Repository.Source))
            {
                Console.Error.WriteLine("Файл с репозиторием не найден");
                return null;
            }

            return await File.ReadAllTextAsync(Global.Repository.Source);
        }

        /// <summary>
        /// Распаковывает содержимое файла APKINDEX из tar.gz архива
        /// </summary>
        /// <returns>Содержимое файла APKINDEX или null</returns>
        internal static async Task<string?> DecompressArchive()
        {
            try
            {
                await using var fileStream = File.OpenRead(Directory.GetCurrentDirectory() + "\\APKINDEX.tar.gz.cache");
                await using var tarStream = new GZipStream(fileStream, CompressionMode.Decompress);
                await using var tarReader = new TarReader(tarStream);
                TarEntry? entry;
                while ((entry = await tarReader.GetNextEntryAsync()) != null)
                {
                    if (entry.Name != "APKINDEX" || entry.DataStream == null)
                        continue;

                    using var entryReader = new StreamReader(entry.DataStream);
                    return await entryReader.ReadToEndAsync();
                }

                Console.Error.WriteLine("Файл APKINDEX в удаленном архиве не обнаружен или он не имеет данных");
                return null;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex);
                return null;
            }
        }

        /// <summary>
        /// Парсинг APKINDEX и заполнение списка пакетов
        /// </summary>
        /// <param name="apkIndexContent">содержимое APKINDEX</param>
        /// <exception cref="Exception">Вызывается при ошибке структуры APKINDEX</exception>
        internal static void ParsePackages(string apkIndexContent)
        {
            string? name = null, version = null;
            List<string> dependencies = new(), provides = new();
            int currentIndex = 0;
            using var stringReader = new StringReader(apkIndexContent);
            string? line;
            while ((line = stringReader.ReadLine()) != null)
            {
                currentIndex++;
                if (line.StartsWith("P:"))
                    name = line.Substring(2);
                else if (line.StartsWith("V:"))
                    version = line.Substring(2);
                else if (line.StartsWith("D:"))
                    dependencies.AddRange(line.Substring(2).Split(' ', StringSplitOptions.RemoveEmptyEntries));
                else if (line.StartsWith("p:"))
                    provides.AddRange(line.Substring(2).Split(' ', StringSplitOptions.RemoveEmptyEntries));
                else if (line == "")
                {
                    if (!AddPackage(name, version, dependencies, provides))
                        throw new Exception("Ошибка структуры APKINDEX: промежуточная строка: " + currentIndex);
                    name = null;
                    version = null;
                    dependencies = new();
                    provides = new();
                }
            }
            AddPackage(name, version, dependencies, provides);
        }

        /// <summary>
        /// Проверка переданных аргументов и добавление пакета в спискок пакетов программы
        /// </summary>
        /// <param name="name"></param>
        /// <param name="version"></param>
        /// <param name="deps"></param>
        /// <param name="provides"></param>
        /// <returns></returns>
        private static bool AddPackage(string? name, string? version, List<string> deps, List<string> provides)
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(version))
                return false;

            Global.Packages.Add(new PackageModel
            {
                Name = name,
                Version = version,
                Dependencies = deps,
                Provides = provides
            });

            return true;
        }
    }
}
