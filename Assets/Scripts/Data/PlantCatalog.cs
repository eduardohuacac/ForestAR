using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlantCatalog", menuName = "AR Plants/Plant Catalog")]
public class PlantCatalog : ScriptableObject
{
    public PlantData[] plants;
}