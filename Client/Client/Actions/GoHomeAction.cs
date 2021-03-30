using System;
using Stater;


namespace Client {
    public enum PlayMode { AI, UNRANKED, RANKED }

    public class GoHomeAction : Stater.Action {
        public override bool IsValid => true;

        ISceneManager sceneManager;
        public GoHomeAction(ISceneManager sceneManager) {
            this.sceneManager = sceneManager;
        }

        public override State Apply(State state) {
            state["playMode"] = (int)PlayMode.AI;
            state["playSet"] = "set1";

            sceneManager.LoadScene("HomeScene");
            
            return state;
        }
    }
}