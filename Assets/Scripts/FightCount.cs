using TMPro;
using UnityEngine;
using System.Collections;
using NUnit.Framework.Constraints;

public class FightCount : MonoBehaviour
{
    public GameObject countdownPanel;
    public TextMeshProUGUI countdownText;
    public bool fightCount { get; private set; }

    void Start()
    {
        StartCoroutine(Countdown());
    }

    IEnumerator Countdown()
    {
        countdownPanel.SetActive(true);

        countdownText.text = "3...";
        yield return new WaitForSeconds(1);

        countdownText.text = "2...";
        yield return new WaitForSeconds(1);

        countdownText.text = "1...";
        yield return new WaitForSeconds(1);

        countdownText.text = "GO!";
        fightCount = true;
        yield return new WaitForSeconds(1);

        countdownPanel.SetActive(false);
    }
}
