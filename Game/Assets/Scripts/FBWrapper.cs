using System.Threading.Tasks;
using System.Collections.Generic;
using Firebase.Database;
using UnityEngine;
using Client;
using Stater;


public class FBWrapper : IServer {
    DatabaseReference RootRef, RoomRef;
    // public event TurnTakenDelegate TurnTaken, HeroPlayed;
    public bool Listen {
        get; set;
    }

    public FBWrapper() {
        FirebaseDatabase.DefaultInstance.SetPersistenceEnabled(false);
        RootRef = FirebaseDatabase.DefaultInstance.RootReference;
    }

    public async Task<State> GetProfile() {
        var snap = await FirebaseDatabase.DefaultInstance.RootReference.Child("users").Child("user1").GetValueAsync();
        Debug.Log($"Snap: {snap}.");
        var dict = snap.Value as Dictionary<string, object>;
        Debug.Log($"Dict: {dict}.");
        var state = State.FromDict(dict);
        Debug.Log($"State: {state.ToJson()}.");
        return state;
    }
}

