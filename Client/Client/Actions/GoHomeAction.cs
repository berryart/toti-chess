using System;
using Stater;


namespace Client {
    public class GoHomeAction : Stater.Action {
        public override bool IsValid => true;

        ISceneManager sceneManager;
        public GoHomeAction(ISceneManager sceneManager) {
            this.sceneManager = sceneManager;
        }

        public override State Apply(State state) {
            sceneManager.LoadScene("HomeScene");
            return state;
        }
    }
}