using UnityEngine;
using Client;

public class Starter : MonoBehaviour {

    public static CLI Client;

    void Start() {
        var server = new FBWrapper();
        var sceneManager = new ClientSceneManager();
        Client = new CLI(server, sceneManager);
        Client.Run();
    }
}
