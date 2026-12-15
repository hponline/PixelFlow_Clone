using System.Threading.Tasks;
using Firebase.Database;
using UnityEngine;

[System.Serializable]
public class PlayerData
{
    public int level;
    public int coins;
}

public class PlayerDataRepository
{    
    private DatabaseReference Root => FirebaseDatabase.DefaultInstance.RootReference;

    public async Task Save(string userId, PlayerData data)
    {
        string json = JsonUtility.ToJson(data);
        await Root.Child("users").Child(userId).SetRawJsonValueAsync(json);
    }

    public async Task<PlayerData> Load(string userId)
    {
        DataSnapshot snap = await Root.Child("users").Child(userId).GetValueAsync();
        if (!snap.Exists) return null;
        return JsonUtility.FromJson<PlayerData>(snap.GetRawJsonValue());
    }
}