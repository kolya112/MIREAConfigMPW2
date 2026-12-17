using System;

namespace MIREAConfigMPW2.Models
{
    internal class PackageModel
    {
        /// <summary>
        /// Наименование пакета
        /// </summary>
        internal string Name { get; init; } = "";

        /// <summary>
        /// Версия пакета
        /// </summary>
        internal string Version { get; init; } = "";

        /// <summary>
        /// Прямые зависимости пакета
        /// </summary>
        internal List<string> Dependencies { get; init; } = new();

        internal List<PackageModel> ResolvedDependencies { get; } = new();
        
        /// <summary>
        /// Объекты, которые представляет пакет
        /// </summary>
        internal List<string> Provides { get; init; } = new();

        /// <summary>
        /// Пакеты, которые напрямую зависят от данного пакета
        /// </summary>
        internal List<PackageModel> Dependents { get; } = new();
    }
}
