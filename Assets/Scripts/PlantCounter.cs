using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlantCounter : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI counterText;

    private readonly Dictionary<string, int> _counts = new();
    private int _total = 0;

    public void RegisterPlant(string plantName)
    {
        _total++;
        if (!_counts.ContainsKey(plantName)) _counts[plantName] = 0;
        _counts[plantName]++;
        UpdateUI();
    }

    public void UnregisterPlant(string plantName)
    {
        if (!_counts.ContainsKey(plantName)) return;
        _counts[plantName]--;
        if (_counts[plantName] <= 0) _counts.Remove(plantName);
        _total = Mathf.Max(0, _total - 1);
        UpdateUI();
    }

    private void UpdateUI()
    {
        counterText.text = $"Plantadas: {_total}";
    }
}