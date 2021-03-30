using Stater;
using System.Linq;


namespace Client {
    public class ChallengeStateBuilder {
        string heroListPath, mapPath;
        State myHeroSet, enemyHeroSet;

        public ChallengeStateBuilder(
            string heroListPath,
            string mapPath,
            State myHeroSet = null,
            State enemyHeroSet = null
        ) {
            this.heroListPath = heroListPath;
            this.myHeroSet = myHeroSet;
            this.enemyHeroSet = enemyHeroSet;
        }

        State GetHeroCleanState(int c, int r, State state, int color) {
            var res = new State();
            res["color"] = color;
            res["c"] = c;
            res["r"] = r;
            res["type"] = state["type"];
            res["move"] = state["move"];
            res["capture"] = state["capture"];
            if (state.HasKey("talent"))
                res["talent"] = state["talent"];
            return res;
        }

        (int, int) GetBaseSlotIndexes(int color, int slot) {
            if (slot == 0)
                return color == 1 ? (0, 0) : (8, 8);
            if (slot == 1)
                return color == 1 ? (1, 0) : (7, 8);
            if (slot == 2)
                return color == 1 ? (0, 1) : (8, 7);
            if (slot == 3)
                return color == 1 ? (2, 0) : (6, 8);
            if (slot == 4)
                return color == 1 ? (0, 2) : (8, 6);
            return (-1, -1);
        }

        public State GetRandomSet(int color) {
            var rawHeroesString = System.IO.File.ReadAllText(heroListPath);
            var rawState = State.Parse(rawHeroesString);

            if (!rawState.HasKey("heroes"))
                throw new System.Exception($"Unable to read heroes list: heroes key not found!");

            var rawHeroesState = rawState["heroes"];

            var rnd = new System.Random();
            var queens = rawHeroesState.Dict.Values.Where(i => i["type"] == 6).ToList();
            if (queens.Count == 0)
                throw new System.Exception($"Unable to get random heroes set: no queens found in database!");

            var index = rnd.Next(queens.Count);
            var queen = queens[index];

            var alltypes = rawHeroesState.Dict.Values.Where(i => i["type"] != 6).ToList();
            var shuffled = alltypes.OrderBy(a => rnd.Next()).ToList();

            var rawCreepsState = rawState["creeps"];
            var bishop = rawCreepsState["Bishop"];
            var knight = rawCreepsState["Knight"];

            var res = new State();
            
            var inds = GetBaseSlotIndexes(1, 0);
            res["slot0"] = GetHeroCleanState(inds.Item1, inds.Item2, queen, color);
            inds = GetBaseSlotIndexes(1, 1);
            res["slot1"] = GetHeroCleanState(inds.Item1, inds.Item2, shuffled[0], color);
            inds = GetBaseSlotIndexes(1, 2);
            res["slot2"] = GetHeroCleanState(inds.Item1, inds.Item2, shuffled[1], color);
            inds = GetBaseSlotIndexes(1, 3);
            res["slot3"] = GetHeroCleanState(inds.Item1, inds.Item2, bishop, color);
            inds = GetBaseSlotIndexes(1, 4);
            res["slot4"] = GetHeroCleanState(inds.Item1, inds.Item2, knight, color);

            return res;
        }

        public State Build() {
            var state = new State();
            state["white"] = GetRandomSet(1);
            state["white"]["color"] = 1;
            state["black"] = GetRandomSet(0);
            state["white"]["color"] = 0;
            return state;
        }
    }
}