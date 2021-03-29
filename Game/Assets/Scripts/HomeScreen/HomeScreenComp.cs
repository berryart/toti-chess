using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HomeScreenComp : MonoBehaviour {
    void Start() {
        Debug.Log($"Home screen loaeded: {Starter.Client.Store.State["profile"].ToJson()}.");
    }

}
