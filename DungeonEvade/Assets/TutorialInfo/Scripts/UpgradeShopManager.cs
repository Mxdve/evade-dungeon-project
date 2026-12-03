
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UpgradeShopManager : MonoBehaviour
{
    [Header("References")]
    public MoneyManager moneyManager;
    public StarterAssets.FirstPersonController playerController;
    public PlayerInteraction playerInteraction;

    [Header("X-Ray")]
    public KeyXRayManager keyXRayManager;

    [Header("Upgrade Buttons")]
    public Button speedUpgradeButton;
    public Button reachUpgradeButton;
    public Button xrayUpgradeButton;

    [Header("Speed Text")]
    public TMP_Text speedUpgradeCountText;
    public TMP_Text speedPriceText;

    [Header("Reach Text")]
    public TMP_Text reachUpgradeCountText;
    public TMP_Text reachPriceText;

    [Header("X-ray Text")]
    public TMP_Text xrayPriceText;

    [Header("Button Colors")]
    public Color affordableColor = Color.green;
    public Color unaffordableColor = Color.gray;
    public Color maxedColor = new Color(1f, 0.75f, 0.1f);

    private int speedUpgrades = 0;
    private int reachUpgrades = 0;
    private bool xrayPurchasedThisFloor = false;

    private int speedPrice = 150;
    private int reachPrice = 100;
    private int xrayPrice = 250;

    private const int MAX_UPGRADES = 10;

    private void Start()
    {
        UpdateShopUI();
    }

    public void UpdateShopUI()
    {
        // Speed
        speedUpgradeCountText.text =
            "Upgraded (" + speedUpgrades + "/10)";

        speedPriceText.text = speedUpgrades >= MAX_UPGRADES
            ? "Fully Upgraded"
            : "Cost: $" + speedPrice;

        UpdateButtonColor(
            speedUpgradeButton,
            speedPrice,
            speedUpgrades >= MAX_UPGRADES
        );

        // Reach
        reachUpgradeCountText.text =
            "Upgraded (" + reachUpgrades + "/10)";

        reachPriceText.text = reachUpgrades >= MAX_UPGRADES
            ? "Fully Upgraded"
            : "Cost: $" + reachPrice;

        UpdateButtonColor(
            reachUpgradeButton,
            reachPrice,
            reachUpgrades >= MAX_UPGRADES
        );

        // X-ray
        xrayPriceText.text = xrayPurchasedThisFloor
            ? "Fully Upgraded"
            : "Cost: $" + xrayPrice;

        UpdateButtonColor(xrayUpgradeButton, xrayPrice, xrayPurchasedThisFloor);
    }

    private void UpdateButtonColor(Button button, int price, bool isMaxed)
    {
        if (isMaxed)
        {
            button.image.color = maxedColor;
            button.interactable = false;
        }
        else if (moneyManager.CurrentMoney >= price)
        {
            button.image.color = affordableColor;
            button.interactable = true;
        }
        else
        {
            button.image.color = unaffordableColor;
            button.interactable = false;
        }
    }

    public void BuySpeedUpgrade()
    {
        if (speedUpgrades >= MAX_UPGRADES) return;
        if (moneyManager.CurrentMoney < speedPrice) return;

        moneyManager.AddMoney(-speedPrice, "Speed Upgrade");

        playerController.ApplyPermanentSpeedUpgrade(1f);

        speedUpgrades++;
        speedPrice += 150;

        UpdateShopUI();
    }

    public void BuyReachUpgrade()
    {
        if (reachUpgrades >= MAX_UPGRADES) return;
        if (moneyManager.CurrentMoney < reachPrice) return;

        moneyManager.AddMoney(-reachPrice, "Reach Upgrade");

        playerInteraction.ApplyPermanentReachUpgrade(2f);

        reachUpgrades++;
        reachPrice += 100;

        UpdateShopUI();
    }

    public void BuyXrayUpgrade()
    {
        if (xrayPurchasedThisFloor) return;
        if (moneyManager.CurrentMoney < xrayPrice) return;

        moneyManager.AddMoney(-xrayPrice, "X-ray Ability");

        if (keyXRayManager != null)
        {
            keyXRayManager.ActivateXRay();
        }

        xrayPurchasedThisFloor = true;

        UpdateShopUI();
    }

    public void ResetXrayForNewFloor()
    {
        xrayPurchasedThisFloor = false;
        UpdateShopUI();
    }

    public void CloseShop()
    {
        gameObject.SetActive(false);
    }
}
