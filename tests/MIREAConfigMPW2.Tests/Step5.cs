using System.Xml.Linq;
using MIREAConfigMPW2.Models;

namespace MIREAConfigMPW2.Tests
{
    public class Step5
    {
        [Fact]
        public void SavesDotAndSvgWithCycleAndLeaf()
        {
            PackageModel a = new() { Name = "A", Version = "1" };
            PackageModel b = new() { Name = "B", Version = "1" };
            PackageModel c = new() { Name = "C", Version = "1" };
            a.ResolvedDependencies.Add(b);
            b.ResolvedDependencies.Add(a);

            DirectoryInfo directory = Directory.CreateTempSubdirectory("stage5 test ");
            string svgPath = Path.Combine(directory.FullName, "graph test.svg");
            try
            {
                GraphVisualizer.SaveGraph([a, b, c], svgPath);

                string dot = File.ReadAllText(Path.ChangeExtension(svgPath, ".dot"));
                Assert.Contains("\"A 1\" -> \"B 1\"", dot);
                Assert.Contains("\"B 1\" -> \"A 1\"", dot);
                Assert.Contains("\"C 1\"", dot);

                XElement svg = XElement.Load(svgPath);
                Assert.Equal("svg", svg.Name.LocalName);
                Assert.Contains(svg.Descendants(), node => node.Name.LocalName == "title" && node.Value == "C 1");
            }
            finally
            {
                directory.Delete(true);
            }
        }
    }
}
