using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EquipmentMng : MonoBehaviour
{
    public rafaga weapon1;
    public shoot1 weapon2;
    public lasergun weapon3;
    public yonduShot weapon4;

    private void Awake()
    {
        weapon1 = GameObject.Find("player").GetComponent<rafaga>();
        weapon2 = GameObject.Find("player").GetComponent<shoot1>();
        weapon3 = GameObject.Find("player").GetComponent<lasergun>();
        weapon4 = GameObject.Find("player").GetComponent<yonduShot>();
    }

    private void Start()
    {

    }
    public void SelectWeapon1()
    {

        bool isUnlocked = PlayerPrefs.GetInt("weapon01_unlocked") == 1;
        if (isUnlocked)
        {
            PlayerPrefs.SetString("SelectedWeapon", "Weapon1");

            weapon1.enabled = true;
            weapon2.enabled = false;
            weapon3.enabled = false;
            weapon4.enabled = false;

            Debug.Log("Weapon Selected: Weapon 01");
        }
        else
        {
            Debug.Log("No en el inventario. Desbloquea el arma primero.");
        }
    }

    public void SelectWeapon2()
    {

        bool isUnlocked = PlayerPrefs.GetInt("weapon02_unlocked") == 1;
        if (isUnlocked)
        {
            PlayerPrefs.SetString("SelectedWeapon", "Weapon2");

            weapon1.enabled = false;
            weapon2.enabled = true;
            weapon3.enabled = false;
            weapon4.enabled = false;
            Debug.Log("Weapon Selected: Weapon 02");
        }
        else
        {
            Debug.Log("No en el inventario. Desbloquea el arma primero.");
        }
    }

    public void SelectWeapon3()
    {
        bool isUnlocked = PlayerPrefs.GetInt("weapon03_unlocked", 0) == 1;
        if (isUnlocked)
        {
            PlayerPrefs.SetString("SelectedWeapon", "Weapon3");

            weapon1.enabled = false;
            weapon2.enabled = false;
            weapon3.enabled = true;
            weapon4.enabled = false;
            Debug.Log("Weapon Selected: Weapon 03");
        }
        else
        {
            Debug.Log("No en el inventario. Desbloquea el arma primero.");
        }
    }

    public void SelectWeapon4()
    {
        bool isUnlocked = PlayerPrefs.GetInt("weapon04_unlocked") == 1;
        if (isUnlocked)
        {
            PlayerPrefs.SetString("SelectedWeapon", "Weapon4");

            weapon1.enabled = false;
            weapon2.enabled = false;
            weapon3.enabled = false;
            weapon4.enabled = true;
            Debug.Log("Weapon Selected: Weapon 04");
        }
        else
        {
            Debug.Log("No en el inventario. Desbloquea el arma primero.");
        }
    }






}
