using System.Threading.Tasks;
using Stater;


namespace Client {
    public interface IServer {
        Task<State> GetProfile();
    }

    public class MockServer : IServer {
        State database;

        public MockServer() {
            var rawState = System.IO.File.ReadAllText("C:/Users/Artem/Desktop/toti-chess/Client/Client/Database.json");
            database = State.Parse(rawState);
        }

        public Task<State> GetProfile() {
            return Task.FromResult<State>(database["users"]["user1"]);
        }
    }
}
