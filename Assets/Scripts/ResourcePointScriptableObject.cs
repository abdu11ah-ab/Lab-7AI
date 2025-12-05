using UnityEngine;

[CreateAssetMenu(fileName = "ResourcePoint", menuName = "Scriptable Objects/Resource Point", order = 2)]
public class ResourcePointScriptableObject : ScriptableObject
{
    public string resourceName; 
    public float pointsPerCycle = 1.0f; 
    public float cycleDuration = 1.0f; 
}