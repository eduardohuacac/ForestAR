using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlantInstance : MonoBehaviour
{
    public string plantName;
    private bool _isHighlighted = false;
    private Renderer[] _renderers;

    void Awake()
    {
        _renderers = GetComponentsInChildren<Renderer>();
    }

    public void SetHighlight(bool active)
    {
        if (_isHighlighted == active) return;
        _isHighlighted = active;

        foreach (var r in _renderers)
        {
            foreach (var mat in r.materials)
            {
                // Tinte rojizo al seleccionar
                mat.color = active
                    ? Color.Lerp(mat.color, Color.red, 0.4f)
                    : Color.white;
            }
        }
    }
}