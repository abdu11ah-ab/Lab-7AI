using UnityEngine;
using System.Collections.Generic;

// The custom class for individual needs (Eat, Sleep, etc.)

[System.Serializable] 
public class AttributeEntryClass
{
    public string resourceName;
    public float currentValue = 0f;
    public float reduceBy = 0f;
    public float criticalValue = 0f;
    public float fullValue = 0f; 
}

[CreateAssetMenu(fileName = "PlayerProfile", menuName = "Scriptable Objects/Player Profile", order = 1)]
public class PlayerProfileScriptableObject : ScriptableObject
{
    public List<AttributeEntryClass> attributes; 
}