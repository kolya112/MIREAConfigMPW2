using System;
using MIREAConfigMPW2.Models;

namespace MIREAConfigMPW2
{
    internal class GraphManager
    {
        internal static List<PackageModel> Traversal(PackageModel root)
        {
            return Walk(root, ResolveDependencies);
        }

        internal static List<PackageModel> BackTraversal(PackageModel root, List<PackageModel> packages)
        {
            BuildReverseDependencies(packages);
            List<PackageModel> dependents = Walk(root, package => package.Dependents);
            dependents.Remove(root);
            return dependents;
        }

        private static List<PackageModel> Walk(
            PackageModel root, Func<PackageModel, List<PackageModel>> getNeighbors)
        {
            HashSet<PackageModel> visitedPackages = new();
            List<PackageModel> visitedInOrder = new();
            Stack<PackageModel> packagesStack = new();
            packagesStack.Push(root);

            while (packagesStack.TryPop(out PackageModel? currentPackage))
            {
                if (!visitedPackages.Add(currentPackage))
                    continue;

                visitedInOrder.Add(currentPackage);
                foreach (PackageModel package in getNeighbors(currentPackage))
                    packagesStack.Push(package);
            }

            return visitedInOrder;
        }

        private static List<PackageModel> ResolveDependencies(PackageModel package)
        {
            package.ResolvedDependencies.Clear();
            foreach (string dep in package.Dependencies)
            {
                PackageModel? depPackage = FindDependency(dep, Global.Packages);
                if (depPackage == null)
                {
                    Console.WriteLine($"Для зависимости {dep} пакета {package.Name} не найден пакет");
                    continue;
                }

                package.ResolvedDependencies.Add(depPackage);
            }

            return package.ResolvedDependencies;
        }

        private static void BuildReverseDependencies(List<PackageModel> packages)
        {
            foreach (PackageModel package in packages)
                package.Dependents.Clear();

            foreach (PackageModel package in packages)
            {
                foreach (string dep in package.Dependencies)
                {
                    PackageModel? depPackage = FindDependency(dep, packages);
                    depPackage?.Dependents.Add(package);
                }
            }
        }

        private static PackageModel? FindDependency(string dep, List<PackageModel> packages)
        {
            return packages.Find(package => package.Name == dep)
                ?? packages.Find(package => package.Provides.Any(provided =>
                    provided == dep || provided.StartsWith(dep + "=", StringComparison.Ordinal)));
        }
    }
}