using System;
using NUnit.Framework;
using Client;


namespace Tests {
    public class ChallengeStateBuilderTest {
        [Test]
        public void build_random() {
            var path = "C:/Users/Artem/Desktop/toti-chess/Client/Client/Heroes.json";
            var b = new ChallengeStateBuilder(path);
            var res = b.Build();
            
            Console.WriteLine(res.ToJson());

            Assert.AreEqual(6, (int)res["white"]["slot0"]["type"]);
            Assert.AreEqual(6, (int)res["black"]["slot0"]["type"]);
        }
    }
}