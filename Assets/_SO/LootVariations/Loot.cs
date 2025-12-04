using UnityEngine;

[CreateAssetMenu(fileName = "Loot", menuName = "Scriptable Objects/Loot")]
public class Loot : ScriptableObject
{
    public int lootValue;
    public GameObject lootPrefab;
}
