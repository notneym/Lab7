using TMPro;
using UnityEngine;

public class KillCounterUI : MonoBehaviour
{
    [SerializeField] private TMP_Text killText;
    [SerializeField] private int killsToWin = 10;

    private int kills;

    private void Start()
    {
        UpdateText();
    }

    public void AddKill()
    {
        kills++;
        UpdateText();
    }

    private void UpdateText()
    {
        killText.text = $"Вбито ворогів: {kills}/{killsToWin}";
    }
}