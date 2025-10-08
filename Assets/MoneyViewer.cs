using UnityEngine;
using UnityEngine.UI;

public class MoneyViewer : MonoBehaviour
{
    public Text moneyText;  // Asignar en el Inspector el componente Text donde se mostrará el dinero
    public MoneyManager moneyManager;  // Asignar en el Inspector el MoneyManager que tiene la cantidad de dinero

    void Update()
    {
        if (moneyManager != null && moneyText != null)
        {
            moneyText.text = moneyManager.currentMoney.ToString();  // Actualiza el texto con la cantidad actual de dinero
        }
        else
        {
            Debug.LogWarning("MoneyManager o moneyText no está asignado en MoneyViewer.");
        }
    }
}
