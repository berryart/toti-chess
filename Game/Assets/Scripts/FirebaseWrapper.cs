using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Firebase.Database;


public class FirebaseWrapper : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        GetUsers();
    }

    async void GetUsers() {
        var root = FirebaseDatabase.DefaultInstance.RootReference;
        var snap = await root.Child("users").GetValueAsync();
        Debug.Log($"Snap is {snap.GetRawJsonValue()}");
    }
}
