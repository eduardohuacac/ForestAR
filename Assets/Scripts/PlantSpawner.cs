using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlantSpawner : MonoBehaviour
{
    [SerializeField] private PlantCatalog catalog;
    [SerializeField] private PlantCounter counter;

    private int _selectedIndex = 0;
    private readonly List<PlantInstance> _spawnedPlants = new();

    public void SelectPlant(int index)
    {
        if (index >= 0 && index < catalog.plants.Length)
            _selectedIndex = index;
    }

    public void SpawnPlant(Vector3 position, Quaternion rotation)
    {
        var data = catalog.plants[_selectedIndex];
        if (data.prefab == null) return;

        var go = Instantiate(data.prefab, position, rotation);
        go.transform.localScale = Vector3.zero;

        // Agregar PlantInstance para poder seleccionarla luego
        var instance = go.AddComponent<PlantInstance>();
        instance.plantName = data.plantName;

        // Agregar collider si no tiene
        if (go.GetComponent<Collider>() == null)
            go.AddComponent<BoxCollider>();

        _spawnedPlants.Add(instance);
        counter.RegisterPlant(data.plantName);
        StartCoroutine(ScaleIn(go.transform));
    }

    public void RemovePlant(PlantInstance plant)
    {
        if (_spawnedPlants.Contains(plant))
        {
            _spawnedPlants.Remove(plant);
            counter.UnregisterPlant(plant.plantName);
            StartCoroutine(ScaleOutAndDestroy(plant.gameObject));
        }
    }

    private IEnumerator ScaleIn(Transform t)
    {
        float duration = 0.3f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            t.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, elapsed / duration);
            yield return null;
        }
        t.localScale = Vector3.one;
    }

    private IEnumerator ScaleOutAndDestroy(GameObject go)
    {
        float duration = 0.25f;
        float elapsed = 0f;
        Vector3 startScale = go.transform.localScale;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            go.transform.localScale = Vector3.Lerp(startScale, Vector3.zero, elapsed / duration);
            yield return null;
        }
        Destroy(go);
    }
}