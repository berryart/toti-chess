using NUnit.Framework;
using Client;


namespace Tests {
    public class Tests {
        [Test]
        public void run() {
            // Assert client runs
            var s = new MockServer();
            var sm = new MockSceneManager();
            var c = new CLI(s, sm);
            c.Run();
            Assert.IsFalse(true);
        }
    }
}