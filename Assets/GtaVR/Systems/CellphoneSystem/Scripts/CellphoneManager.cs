using UnityEngine;
using System.Collections.Generic;
using Fusion;
using TMPro;
using Core.Networking;

public class CellphoneManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI moneyText;
    [SerializeField] private AudioSource audioSource;

    [SerializeField] private PlayerEconomy playerEconomy;
    public TextMeshProUGUI sessionNameText;
    [SerializeField] TextMeshProUGUI versionText;



    // Start is called before the first frame update
    void Start()
    {
        if (playerEconomy != null)
        {
            // Subscribe to money changes
            playerEconomy.OnMoneyChanged += HandleMoneyChanged;

            //Set the money initially
            UpdateMoneyDisplay(playerEconomy.Money);
        }

        UpdateVersionDisplay(Application.version);
        UpdateSessionDisplay(FindObjectOfType<BasicConnection>().currentSessionName);

    }

    private void OnDestroy()
    {
        if (playerEconomy != null)
        {
            // Unsubscribe from money changes
            playerEconomy.OnMoneyChanged -= HandleMoneyChanged;
        }
    }

    private void HandleMoneyChanged(float money)
    {
        UpdateMoneyDisplay(money);
        audioSource.Play();
    }

    public void UpdateMoneyDisplay(float amount)
    {
        if (moneyText != null)
        {
            moneyText.text = $"${amount:F0}";
        }
    }

    public void UpdateVersionDisplay(string version)
    {
        if (versionText != null)
        {
            versionText.text = version;
        }
    }

    public void UpdateSessionDisplay(string version)
    {
        if (sessionNameText != null)
        {
            sessionNameText.text = version;
        }
    }
}
