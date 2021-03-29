using System;
using Stater;


namespace Client {
    public class CLI : ISubscrier {
        IServer server;
        ISceneManager sceneManager;
        public Store Store {
            get; private set;
        } = new Store();

        public CLI(IServer server, ISceneManager sceneManager) {
            this.server = server;
            this.sceneManager = sceneManager;
            Store.Subscribe(this);
        }

        public async void Run() {
            await Store.DispatchAsync(new GetProfileAction(server));
        }

        public void Render(Stater.Action action) {
            if (action.GetType() == typeof(GetProfileAction) && Store.State.HasKey("profile")) {
                Store.Dispatch(new GoHomeAction(sceneManager));
            }
        }
    }
}
