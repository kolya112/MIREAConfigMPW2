using MIREAConfigMPW2.Models;
using Rubjerg.Graphviz;

namespace MIREAConfigMPW2
{
    internal class GraphVisualizer
    {
        internal static void SaveGraph(List<PackageModel> packages, string svgPath)
        {
            if (!string.Equals(Path.GetExtension(svgPath), ".svg", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Для GraphPath требуется расширение .svg");

            RootGraph graph = CreateGraph(packages);
            graph.ToDotFile(Path.ChangeExtension(svgPath, ".dot"));
            graph.ToSvgFile(svgPath);
        }

        private static RootGraph CreateGraph(List<PackageModel> packages)
        {
            RootGraph graph = RootGraph.CreateNew(GraphType.StrictDirected, "Dependencies");

            foreach (PackageModel package in packages)
            {
                Node node = GetNode(graph, package);
                foreach (PackageModel dependency in package.ResolvedDependencies)
                    graph.GetOrAddEdge(node, GetNode(graph, dependency));
            }

            return graph;
        }

        private static Node GetNode(RootGraph graph, PackageModel package)
        {
            return graph.GetOrAddNode($"{package.Name} {package.Version}");
        }
    }
}
