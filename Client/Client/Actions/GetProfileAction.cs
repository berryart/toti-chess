using System;
using System.Threading.Tasks;
using Stater;


namespace Client {
    public class GetProfileAction : Stater.AsyncAction {
        public override bool IsValid => true;

        IServer server;
        State profile;
        public GetProfileAction(IServer server) {
            this.server = server;
        }

        public override async Task CallAsync() {
            profile = await server.GetProfile();
        }

        public override State Apply(State state) {
            if (profile == null) {
                Console.WriteLine($"Unable to apply GetProfile action: given profile is null!");
                return state;
            }
            state["profile"] = profile;
            return state;
        }
    }
}