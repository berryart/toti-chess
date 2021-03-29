

namespace Client {
    public interface ISceneManager {
        void LoadScene(string scene);
    }

    public class MockSceneManager : ISceneManager {
        public void LoadScene(string scene) {
            
        }
    }
}