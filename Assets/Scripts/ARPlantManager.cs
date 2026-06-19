using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public enum AppMode { Planting, Deleting }

[RequireComponent(typeof(ARRaycastManager))]
public class ARPlantManager : MonoBehaviour
{
    [Header("AR")]
    [SerializeField] private ARRaycastManager raycastManager;
    [SerializeField] private ARPlaneManager planeManager;

    [Header("Referencias")]
    [SerializeField] private PlantSpawner plantSpawner;
    [SerializeField] private UIManager uiManager;

    private static readonly List<ARRaycastHit> hits = new();
    private AppMode _currentMode = AppMode.Planting;

    void Start()
    {
        planeManager.planesChanged += OnPlanesChanged;
    }

    void OnDestroy()
    {
        planeManager.planesChanged -= OnPlanesChanged;
    }

    void Update()
    {
        if (UnityEngine.InputSystem.Touchscreen.current == null) return;

        var touch = UnityEngine.InputSystem.Touchscreen.current.primaryTouch;
        if (!touch.press.wasPressedThisFrame) return;

        Vector2 screenPos = touch.position.ReadValue();

        // Verificar si el toque está sobre la UI
        var pointerEventData = new UnityEngine.EventSystems.PointerEventData(
            UnityEngine.EventSystems.EventSystem.current);
        pointerEventData.position = screenPos;
        var results = new System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>();
        UnityEngine.EventSystems.EventSystem.current.RaycastAll(pointerEventData, results);

        if (results.Count > 0)
        {
            Debug.Log("Toque sobre UI: " + results[0].gameObject.name);
            return;
        }

        Debug.Log("Toque en mundo: " + screenPos);

        if (_currentMode == AppMode.Planting)
            HandlePlanting(screenPos);
        else
            HandleDeleting(screenPos);
    }

    private void HandlePlanting(Vector2 screenPos)
    {
        Debug.Log("Intentando plantar en: " + screenPos);

        if (raycastManager.Raycast(screenPos, hits, TrackableType.PlaneWithinBounds))
        {
            Debug.Log("Plano detectado, spawneando planta");
            var hitPose = hits[0].pose;
            plantSpawner.SpawnPlant(hitPose.position, hitPose.rotation);
        }
        else
        {
            Debug.Log("No se detecto plano");
        }
    }

    private void HandleDeleting(Vector2 screenPos)
    {
        Ray ray = Camera.main.ScreenPointToRay(screenPos);
        Debug.Log("Intentando eliminar con raycast");
        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            Debug.Log("Hit: " + hit.collider.gameObject.name);
            PlantInstance plant = hit.collider.GetComponentInParent<PlantInstance>();
            if (plant != null)
            {
                uiManager.ShowDeleteConfirmation(plant);
            }
            else
            {
                Debug.Log("No se encontro PlantInstance");
            }
        }
        else
        {
            Debug.Log("Raycast no golpeo nada");
        }
    }

    private void OnPlanesChanged(ARPlanesChangedEventArgs args)
    {
        bool hasPlanes = planeManager.trackables.count > 0;
        uiManager.SetScanningHint(!hasPlanes);
    }

    public void SetMode(AppMode mode)
    {
        _currentMode = mode;
        uiManager.UpdateModeVisual(mode);
    }

    public AppMode GetMode() => _currentMode;
}
