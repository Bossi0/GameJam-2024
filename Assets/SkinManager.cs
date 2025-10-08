using UnityEngine;
using System.Collections.Generic;

public class SkinManager : MonoBehaviour

{
    public GameObject skin1, skin2, skin3, skin4;

    private void Awake()
    {
        PlayerPrefs.SetInt("Skin4Unlocked", 1);
    }
    public void SelectSkin1()
    {
        bool isUnlocked = PlayerPrefs.GetInt("Skin1Unlocked", 0) == 1;
        if (isUnlocked)
        {
            PlayerPrefs.SetString("SelectedSkin", "Skin1");

            skin1.SetActive(true);
            skin2.SetActive(false);
            skin3.SetActive(false);
            skin4.SetActive(false);

            Debug.Log("Skin seleccionada: Skin1");
        }
        else
        {
            Debug.Log("Nave aún no encontrada. Desbloquea la nave primero.");
        }
    }

    public void SelectSkin2()
    {
        bool isUnlocked = PlayerPrefs.GetInt("Skin2Unlocked", 0) == 1;
        if (isUnlocked)
        {
            PlayerPrefs.SetString("SelectedSkin", "Skin2");

            skin1.SetActive(false);
            skin2.SetActive(true);
            skin3.SetActive(false);
            skin4.SetActive(false);

            Debug.Log("Skin seleccionada: Skin2");
        }
        else
        {
            Debug.Log("Nave aún no encontrada. Desbloquea la nave primero.");
        }
    }

    public void SelectSkin3()
    {
        bool isUnlocked = PlayerPrefs.GetInt("Skin3Unlocked", 0) == 1;
        if (isUnlocked)
        {
            PlayerPrefs.SetString("SelectedSkin", "Skin3");

            skin1.SetActive(false);
            skin2.SetActive(false);
            skin3.SetActive(true);
            skin4.SetActive(false);

            Debug.Log("Skin seleccionada: Skin3");
        }
        else
        {
            Debug.Log("Nave aún no encontrada. Desbloquea la nave primero.");
        }
    }

    public void SelectSkin4()
    {
        bool isUnlocked = PlayerPrefs.GetInt("Skin4Unlocked", 0) == 1;
        if (isUnlocked)
        {
            PlayerPrefs.SetString("SelectedSkin", "Skin4");

            skin1.SetActive(false);
            skin2.SetActive(false);
            skin3.SetActive(false);
            skin4.SetActive(true);

            Debug.Log("Skin seleccionada: Skin4");
        }
        else
        {
            Debug.Log("Nave aún no encontrada. Desbloquea la nave primero.");
        }
    }

}
