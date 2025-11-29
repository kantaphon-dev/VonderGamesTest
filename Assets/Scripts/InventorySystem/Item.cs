using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Object/Item")]
public class Item : ScriptableObject
{
    public Sprite image;
    public bool stackable = true;
    public bool usable = false;
    public ItemType type;
    public ActionType actionType;

    public enum ItemType
    {
        BuildingBlock,
        Tool,
        Etc
    }

    public enum ActionType
    {
        Attack,
        Build,
        Useable
    }
}
