using MIREAConfigMPW2.Models;

namespace MIREAConfigMPW2.Tests
{
    public class Step4
    {
        [Fact]
        public void FindsDirectAndTransitiveDependents()
        {
            PackageModel a = CreatePackage("A", "B");
            PackageModel b = CreatePackage("B", "C");
            PackageModel c = CreatePackage("C");
            PackageModel d = CreatePackage("D");

            List<PackageModel> dependents = GraphManager.BackTraversal(c, [a, b, c, d]);

            Assert.Equal(new[] { b, a }, dependents);
        }

        [Fact]
        public void DoesNotRepeatPackagesInCycle()
        {
            PackageModel a = CreatePackage("A", "B", "C", "D");
            PackageModel b = CreatePackage("B", "A");
            PackageModel c = CreatePackage("C", "B");
            PackageModel d = CreatePackage("D", "B");

            List<PackageModel> dependents = GraphManager.BackTraversal(b, [a, b, c, d]);

            Assert.Equal(new[] { "A", "C", "D" }, dependents.Select(package => package.Name).Order());
        }

        [Fact]
        public void FindsDependentByProvidedName()
        {
            PackageModel a = CreatePackage("A", "so:libdemo.so.1");
            PackageModel b = new() { Name = "B", Provides = ["so:libdemo.so.1=1.0"] };

            List<PackageModel> dependents = GraphManager.BackTraversal(b, [a, b]);

            Assert.Same(a, Assert.Single(dependents));
        }

        [Fact]
        public void ReturnsEmptyListForPackageWithoutDependents()
        {
            PackageModel a = CreatePackage("A", "B");
            PackageModel b = CreatePackage("B");

            Assert.Empty(GraphManager.BackTraversal(a, [a, b]));
        }

        private static PackageModel CreatePackage(string name, params string[] dependencies)
        {
            return new PackageModel { Name = name, Dependencies = new List<string>(dependencies) };
        }
    }
}
