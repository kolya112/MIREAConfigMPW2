using System.IO;

namespace MIREAConfigMPW2.Tests
{
    public class Step1
    {
        [Fact]
        public void InitMissingConfigTest()
        {
            string path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.ini");

            bool result = Program.InitConfig(path);

            Assert.False(result);
        }
    }
}
