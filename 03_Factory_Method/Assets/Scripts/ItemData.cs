using UnityEngine;

[CreateAssetMenu(fileName = "NewItemData", menuName = "Items/Item Data")]
public class ItemData : ScriptableObject
{
    public string ItemName;       // Точное имя класса: "Pebble", "CursedKnife", "Potion"
    public GameObject Model;      // Префаб 3D-модели
    public Vector3 SpawnPosition; // Начальная позиция в сцене
}