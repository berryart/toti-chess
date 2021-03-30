using System;
using Stater;


namespace Client {
    public class GoPlayAction : Stater.Action {
        public override bool IsValid => true;

        IServer server;
        ISceneManager sceneManager;
        public GoPlayAction(IServer server, ISceneManager sceneManager) {
            this.server = server;
            this.sceneManager = sceneManager;
        }

        public override State Apply(State state) {
            
            sceneManager.LoadScene("PlayScene");
            return state;
        }
    }
}