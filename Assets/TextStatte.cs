using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TextStatte : MonoBehaviour
{
    [Space(15)]
    [TextArea(3, 10)]
    [SerializeField] private List<string> titles = new List<string>();
    [TextArea(3, 10)]
    [SerializeField] private List<string> descriptions = new List<string>();
    [TextArea(3, 10)]
    [SerializeField] private List<string> statistics = new List<string>();
    [Space(15)]
    [SerializeField] private List<Button> buttons = new List<Button>(); // List of buttons to control

    [SerializeField] private Text titleText;
    [SerializeField] private Text descriptionText;
    [SerializeField] private Text statisticsText;

    private int nextIndex = 0;

    void Start()
    {
        UpdateText(0);
    }

    public void NextText()
    {
        nextIndex = (nextIndex + 1) % titles.Count;
        UpdateText(nextIndex);
    }

    public void PreviousText()
    {
        nextIndex = (nextIndex - 1 + titles.Count) % titles.Count;
        UpdateText(nextIndex);
    }

    private void UpdateText(int index)
    {
        titleText.text = titles[index];
        descriptionText.text = descriptions[index];
        statisticsText.text = statistics[index];

        // Activate the button corresponding to currentIndex and deactivate others
        for (int i = 0; i < buttons.Count; i++)
        {
            buttons[i].gameObject.SetActive(i == index);
        }
    }
}
