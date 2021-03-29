using UnityEngine.SceneManagement;
using Client;


public class ClientSceneManager : ISceneManager {
    public void LoadScene(string scene) {
        SceneManager.LoadScene("HomeScene");
    }
}