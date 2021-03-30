using Stater;


namespace Client {
    public class BoardStateBuilder {
        State state;

        public BoardStateBuilder(State state) {
            this.state = state;
        }

        public State Build() {
            string boardMap = state["map"];
            
            var rawStateString = System.IO.File.ReadAllText(boardMap + ".json");
            var rawState = State.Parse(rawStateString);

            var rawHeroesString = System.IO.File.ReadAllText("Heroes.json");
            var rawHeroesState = State.Parse(rawHeroesString);

            string h0Key = state["set"]["slot0"];
            string h1Key = state["set"]["slot1"];
            string h2Key = state["set"]["slot2"];
            string h3Key = state["set"]["slot3"];
            string h4Key = state["set"]["slot4"];

            return null;
        }
    }
}