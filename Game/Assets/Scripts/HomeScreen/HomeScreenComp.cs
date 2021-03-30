using UnityEngine;
using Stater;


public class HomeScreenComp : MonoBehaviour, ISubscrier {
    void Start() {
        Starter.Client.Store.Subscribe(this);
        Render(null);
    }

    public void Play() {
        Starter.Client.Store.Unsubscribe(this);
        Starter.Client.Play();
    }

    public void Render(Action action) {
        Debug.Log($"Home screen loaeded: {Starter.Client.Store.State["profile"].ToJson()}.");
    }
}
