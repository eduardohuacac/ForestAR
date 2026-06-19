using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("Catalogo")]
    [SerializeField] private PlantCatalog catalog;
    [SerializeField] private PlantSpawner spawner;
    [SerializeField] private ARPlantManager arManager;

    [Header("Menu plantas")]
    [SerializeField] private Transform menuContainer;
    [SerializeField] private GameObject plantButtonPrefab;
    [SerializeField] private Button deleteModeButton;
    [SerializeField] private Color normalModeColor = Color.white;
    [SerializeField] private Color deleteModeColor = Color.red;

    [Header("Confirmacion eliminar")]
    [SerializeField] private GameObject confirmPanel;
    [SerializeField] private TextMeshProUGUI confirmText;
    [SerializeField] private Button confirmYesButton;
    [SerializeField] private Button confirmNoButton;

    [Header("Hint escaneo")]
    [SerializeField] private GameObject scanningHint;

    private PlantInstance _pendingDelete;

    void Start()
    {
        BuildMenu();
        SetScanningHint(true);
        confirmPanel.SetActive(false);

        deleteModeButton.onClick.AddListener(ToggleDeleteMode);
        confirmYesButton.onClick.AddListener(ConfirmDelete);
        confirmNoButton.onClick.AddListener(CancelDelete);
    }

    private void BuildMenu()
    {
        for (int i = 0; i < catalog.plants.Length; i++)
        {
            int index = i;
            var go = Instantiate(plantButtonPrefab, menuContainer);
            go.transform.Find("Icon").GetComponent<Image>().sprite = catalog.plants[i].icon;
            go.transform.Find("Label").GetComponent<TextMeshProUGUI>().text = catalog.plants[i].plantName;
            Debug.Log("Creando boton: " + catalog.plants[i].plantName + " index: " + index);
            go.GetComponent<Button>().onClick.AddListener(() =>
            {
                Debug.Log("Boton presionado, seleccionando index: " + index);
                spawner.SelectPlant(index);
                arManager.SetMode(AppMode.Planting);
            });
        }
    }

    public void ToggleDeleteMode()
    {
        var newMode = arManager.GetMode() == AppMode.Planting
            ? AppMode.Deleting
            : AppMode.Planting;
        arManager.SetMode(newMode);
    }

    public void UpdateModeVisual(AppMode mode)
    {
        var colors = deleteModeButton.colors;
        colors.normalColor = mode == AppMode.Deleting ? deleteModeColor : normalModeColor;
        deleteModeButton.colors = colors;
    }

    public void ShowDeleteConfirmation(PlantInstance plant)
    {
        _pendingDelete = plant;
        plant.SetHighlight(true);
        confirmText.text = $"Eliminar {plant.plantName}?";
        confirmPanel.SetActive(true);
    }

    private void ConfirmDelete()
    {
        if (_pendingDelete != null)
        {
            spawner.RemovePlant(_pendingDelete);
            _pendingDelete = null;
        }
        confirmPanel.SetActive(false);
    }

    private void CancelDelete()
    {
        if (_pendingDelete != null)
        {
            _pendingDelete.SetHighlight(false);
            _pendingDelete = null;
        }
        confirmPanel.SetActive(false);
    }

    public void SetScanningHint(bool visible) => scanningHint.SetActive(visible);
}