using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlantData", menuName = "AR Plants/Plant Data")]
public class PlantData : ScriptableObject
{
    public string plantName;
    public Sprite icon;
    public GameObject prefab;
    [TextArea] public string description;
}
