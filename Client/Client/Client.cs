using System;
using Stater;


namespace Client {
    public class CLI : ISubscrier {
        public string PieceList = "C:/Users/Artem/Desktop/toti-chess/Client/Client/Pieces.json";
        public string DefaultMap = "C:/Users/Artem/Desktop/toti-chess/Client/Client/DefaultMap.json";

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

        public void Play() {

            Store.Dispatch(new GoPlayAction(server, sceneManager));
        }

        public void Render(Stater.Action action) {
            if (action.GetType() == typeof(GetProfileAction) && Store.State.HasKey("profile")) {
                Store.Dispatch(new GoHomeAction(sceneManager));
            }
        }
    }
}
