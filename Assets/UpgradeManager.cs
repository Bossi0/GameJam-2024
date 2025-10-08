using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    public int upgradeCost = 50; // Costo de la mejora

    public void BuyUpgrade()
    {
        // Verificar si el arma correspondiente ya está desbloqueada
        if (IsWeaponUnlocked())
        {
            Debug.Log("You already have this upgrade.");
            return; // Salir del método sin realizar ninguna acción adicional
        }

        // Intentar gastar dinero para comprar el upgrade
        else if (MoneyManager.instance.SpendMoney(upgradeCost))
        {
            // Solo aplicar la mejora si se pudo gastar el dinero
            UnlockWeapon();
            Debug.Log("Upgrade purchased!");
        }
        else
        {
            Debug.Log("Not enough money to purchase upgrade.");
        }
    }

    private bool IsWeaponUnlocked()
    {
        // Determinar qué arma verificar según el costo de la mejora
        if (upgradeCost == 50)
        {
            return PlayerPrefs.GetInt("weapon01_unlocked") == 1; // Retorna true si weapon01 está desbloqueada
        }
        else if (upgradeCost == 70)
        {
            return PlayerPrefs.GetInt("weapon02_unlocked") == 1; // Retorna true si weapon02 está desbloqueada
        }
        else if (upgradeCost == 100)
        {
            return PlayerPrefs.GetInt("weapon03_unlocked") == 1; // Retorna true si weapon03 está desbloqueada
        }
        else if (upgradeCost == 200)
        {
            return PlayerPrefs.GetInt("weapon04_unlocked") == 1; // Retorna true si weapon04 está desbloqueada
        }

        return false; // Por defecto, retornar false si no se encuentra ningún arma desbloqueada
    }

    private void UnlockWeapon()
    {
        // Determinar qué arma desbloquear según el costo de la mejora
        if (upgradeCost == 50)
        {
            PlayerPrefs.SetInt("weapon01_unlocked", 1); // Guardar como desbloqueada en PlayerPrefs
        }
        else if (upgradeCost == 70)
        {
            PlayerPrefs.SetInt("weapon02_unlocked", 1); // Guardar como desbloqueada en PlayerPrefs
        }
        else if (upgradeCost == 100)
        {
            PlayerPrefs.SetInt("weapon03_unlocked", 1); // Guardar como desbloqueada en PlayerPrefs
        }
        else if (upgradeCost == 200)
        {
            PlayerPrefs.SetInt("weapon04_unlocked", 1); // Guardar como desbloqueada en PlayerPrefs
        }

        
    }
}
