using System;
using MIREAConfigMPW2.Models;

namespace MIREAConfigMPW2
{
    internal class GraphManager
    {
        internal static void Traversal(PackageModel root)
        {
            HashSet<PackageModel> visitedPackages = new();

            Stack<PackageModel> packagesStack = new();
            packagesStack.Push(root);
            while (packagesStack.Count > 0)
            {
                PackageModel currentPackage = packagesStack.Pop();
                if (!visitedPackages.Add(currentPackage))
                    continue;

                foreach (string dep in currentPackage.Dependencies)
                {
                    PackageModel? depPackage = Global.Packages.Find(x => x.Name == dep);
                    if (depPackage == null)
                    {
                        depPackage = Global.Packages.Find(x => x.Provides.Any(provided =>
                            provided == dep || provided.StartsWith(dep + "=", StringComparison.Ordinal)));
                        if (depPackage == null)
                        {
                            Console.WriteLine($"Для зависимости {dep} пакета {currentPackage.Name} не найден пакет");
                            continue;
                        }
                    }

                    currentPackage.ResolvedDependencies.Add(depPackage);
                    packagesStack.Push(depPackage);
                }
            }
        }

        internal static void BackTraversal(PackageModel root)
        {
            HashSet<PackageModel> visitedPackages = new();

            foreach (PackageModel package in Global.Packages)
            {
                foreach (string dep in package.Dependencies)
                {
                    PackageModel? depPackage = Global.Packages.Find(x => x.Name == dep);
                    if (depPackage == null)
                    {
                        depPackage = Global.Packages.Find(x => x.Provides.Any(provided =>
                            provided == dep || provided.StartsWith(dep + "=", StringComparison.Ordinal)));
                        if (depPackage == null)
                        {
                            Console.WriteLine($"Для зависимости {dep} пакета {package.Name} не найден пакет");
                            continue;
                        }
                    }

                    depPackage.ResolvedProvides.Add(package);
                }
            }

            Stack<PackageModel> packagesStack = new();
            packagesStack.Push(root);
            while (packagesStack.Count > 0)
            {
                PackageModel currentPackage = packagesStack.Pop();
                if (!visitedPackages.Add(currentPackage))
                    continue;

                foreach (string dep in currentPackage.Dependencies)
                {
                    PackageModel? depPackage = Global.Packages.Find(x => x.Name == dep);
                    if (depPackage == null)
                    {
                        depPackage = Global.Packages.Find(x => x.Provides.Any(provided =>
                            provided == dep || provided.StartsWith(dep + "=", StringComparison.Ordinal)));
                        if (depPackage == null)
                        {
                            Console.WriteLine($"Для зависимости {dep} пакета {currentPackage.Name} не найден пакет");
                            continue;
                        }
                    }

                    depPackage.ResolvedProvides.Add(currentPackage);
                    packagesStack.Push(depPackage);
                }
            }
        }
    }
}
