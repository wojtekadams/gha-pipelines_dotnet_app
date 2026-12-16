using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace HelloWorld.Tests
{
    [TestClass]
    public class ProgramTests
    {
        [TestMethod]
        public void GreetsByName()
        {
            Assert.AreEqual("Hello, World!", Program.Greeting("World"));
        }
    }
}
