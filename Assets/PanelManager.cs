using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PanelManager : MonoBehaviour
{
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject panel1;
    [SerializeField] private GameObject panel2;
    [SerializeField] private GameObject panel3;

    private GameObject[] panels;

    void Start()
    {
        panels = new GameObject[] { panel1, panel2, panel3 };
    }

    // Método para activar un panel específico y desactivar los demás
    public void ActivatePanel(GameObject panelToActivate)
    {
        // Desactiva el menú
        menuPanel.SetActive(false);

        // Desactiva todos los paneles
        foreach (GameObject panel in panels)
        {
            panel.SetActive(false);
        }

        // Activa el panel especificado
        panelToActivate.SetActive(true);
    }

    // Método para volver al menú y desactivar todos los otros paneles
    public void BackToMenu()
    {
        // Activa el menú
        menuPanel.SetActive(true);

        // Desactiva todos los paneles
        foreach (GameObject panel in panels)
        {
            panel.SetActive(false);
        }
    }
}
