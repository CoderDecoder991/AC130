using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

/// <summary>
/// Handles all monetization features including in-app purchases, ads, and monetization progression.
/// Integrated with Unity IAP for Android Mi Pad 8 deployment.
/// </summary>
public class MonetizationManager : MonoBehaviour, IStoreListener
{
    [Header("IAP Configuration")]
    [Tooltip("Unity Purchasing subsystem")]
    public InitializationBuilder initializer;

    [Tooltip("Product IDs for in-app purchases")]
    public List<string> productIds = new List<string>();

    // Singleton instance
    public static MonetizationManager instance;

    // Product references
    private IStoreController storeController;
    private IExtensionProvider extensionProvider;

    // Purchase events
    public System.Action<string> OnPurchaseSuccessful;
    public System.Action<string> OnPurchaseFailed;
    public System.Action OnRestoreComplete;

    // Current mission-related purchases
    private Dictionary<string, bool> purchasedItems = new Dictionary<string, bool>();

    void Awake()
    {
        // Singleton setup
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        // Initialize Purchasing
        InitializePurchasing();
    }

    void InitializePurchasing()
    {
        if (UnityPurchasing.IsInitialized())
        {
            storeController = UnityPurchasing.Provider;
            return;
        }

        var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());

        // Define all purchasable items
        AddProductIDs(builder);

        UnityPurchasing.Initialize(this, builder);
    }

    void AddProductIDs(ConfigurationBuilder builder)
    {
        // Mission packs - unlock missions
        builder.AddProduct("mission_pack_1_5", ProductType.Consumable, new Dictionary<string, object>
        {
            { "description", "Missions 1-5 unlock pack" }
        });

        builder.AddProduct("mission_pack_6_10", ProductType.Consumable, new Dictionary<string, object>
        {
            { "description", "Missions 6-10 unlock pack" }
        });

        builder.AddProduct("mission_pack_full", ProductType.Consumable, new Dictionary<string, object>
        {
            { "description", "All 10 missions unlock pack" }
        });

        // Cosmetic upgrades
        builder.AddProduct("skin_tactical", ProductType.Consumable, new Dictionary<string, object>
        {
            { "description", "Tactical skin for AC-130" }
        });

        builder.AddProduct("skin_classic", ProductType.Consumable, new Dictionary<string, object>
        {
            { "description", "Classic AC-130 skin (original livery)" }
        });

        builder.AddProduct("skin_stealth", ProductType.Consumable, new Dictionary<string, object>
        {
            { "description", "Stealth mode skin" }
        });

        // Weapon packs
        builder.AddProduct("weapon_pack_default", ProductType.Consumable, new Dictionary<string, object>
        {
            { "description", "Default weapon loadout" }
        });

        builder.AddProduct("weapon_pack_heavy", ProductType.Consumable, new Dictionary<string, object>
        {
            { "description", "Heavy weapons pack (extra missiles, howitzer)" }
        });

        builder.AddProduct("weapon_pack_premium", ProductType.Consumable, new Dictionary<string, object>
        {
            { "description", "Premium weapon pack (all weapons, unlimited ammo)" }
        });

        // Ad removal
        builder.AddProduct("remove_ads", ProductType.NonConsumable, new Dictionary<string, object>
        {
            { "description", "Remove all advertisements" }
        });

        // Bonus content
        builder.AddProduct("bonus_fuel", ProductType.Consumable, new Dictionary<string, object>
        {
            { "description", "Bonus fuel for extended missions" }
        });

        builder.AddProduct("bonus_credits", ProductType.Consumable, new Dictionary<string, object>
        {
            { "description", "Bonus in-game credits" }
        });

        productIds.AddRange(new string[]
        {
            "mission_pack_1_5",
            "mission_pack_6_10",
            "mission_pack_full",
            "skin_tactical",
            "skin_classic",
            "skin_stealth",
            "weapon_pack_default",
            "weapon_pack_heavy",
            "weapon_pack_premium",
            "remove_ads",
            "bonus_fuel",
            "bonus_credits"
        });
    }

    /// <summary>
    /// Called when Unity IAP is initialized
    /// </summary>
    public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
    {
        storeController = controller;
        extensionProvider = extensions;

        // Load previously purchased items
        LoadPurchasedItems();

        Debug.Log("AC-130 Gunship - IAP initialized successfully");
    }

    /// <summary>
    /// Called when purchase fails
    /// </summary>
    public void OnInitializeFailed(InitializationFailureReason error)
    {
        Debug.LogError($"AC-130 Gunship - IAP initialization failed: {error}");
    }

    /// <summary>
    /// Called when purchase succeeds
    /// </summary>
    public void OnPurchaseFailed(Product product, PurchaseFailureReason error)
    {
        Debug.LogError($"AC-130 Gunship - Purchase failed: {product.definition.id}, error: {error}");
        OnPurchaseFailed?.Invoke(error.ToString());
    }

    /// <summary>
    /// Called when purchase is successful
    /// </summary>
    public void OnPurchaseSuccess(Product product)
    {
        Debug.Log($"AC-130 Gunship - Purchase successful: {product.definition.id}");

        // Mark as purchased
        if (!purchasedItems.ContainsKey(product.definition.id))
        {
            purchasedItems.Add(product.definition.id, true);
        }

        // Handle specific products
        HandlePurchase(product.definition.id);

        OnPurchaseSuccessful?.Invoke(product.definition.id);
    }

    /// <summary>
    /// Handle specific purchase logic
    /// </summary>
    private void HandlePurchase(string productId)
    {
        switch (productId)
        {
            case "mission_pack_1_5":
                UnlockMissions(1, 5);
                break;
            case "mission_pack_6_10":
                UnlockMissions(6, 10);
                break;
            case "mission_pack_full":
                UnlockMissions(1, 10);
                break;
            case "skin_tactical":
                ApplySkin("tactical");
                break;
            case "skin_classic":
                ApplySkin("classic");
                break;
            case "skin_stealth":
                ApplySkin("stealth");
                break;
            case "weapon_pack_default":
                LoadDefaultWeapons();
                break;
            case "weapon_pack_heavy":
                LoadHeavyWeapons();
                break;
            case "weapon_pack_premium":
                LoadPremiumWeapons();
                break;
            case "remove_ads":
                RemoveAds();
                break;
            case "bonus_fuel":
                AddBonusFuel();
                break;
            case "bonus_credits":
                AddBonusCredits();
                break;
        }
    }

    /// <summary>
    /// Unlock a range of missions
    /// </summary>
    private void UnlockMissions(int startMission, int endMission)
    {
        // In full implementation, would unlock missions in MissionManager
        for (int i = startMission - 1; i < endMission; i++)
        {
            if (i >= 0 && i < 10)
            {
                // Mark missions as unlocked
                Debug.Log($"AC-130 Gunship - Mission {i + 1} unlocked via purchase");
            }
        }
    }

    /// <summary>
    /// Apply a skin to the AC-130
    /// </summary>
    private void ApplySkin(string skinType)
    {
        Debug.Log($"AC-130 Gunship - Skin applied: {skinType}");
        // Would change material/appearance of the gunship model
    }

    /// <summary>
    /// Load default weapon loadout
    /// </summary>
    private void LoadDefaultWeapons()
    {
        Debug.Log("AC-130 Gunship - Default weapons loaded");
    }

    /// <summary>
    /// Load heavy weapon pack
    /// </summary>
    private void LoadHeavyWeapons()
    {
        Debug.Log("AC-130 Gunship - Heavy weapons pack loaded");
        // Would add extra missile launchers, howitzer, etc.
    }

    /// <summary>
    /// Load premium weapon pack (all weapons)
    /// </summary>
    private void LoadPremiumWeapons()
    {
        Debug.Log("AC-130 Gunship - Premium weapons pack loaded");
        // Would unlock all weapons and unlimited ammo
    }

    /// <summary>
    /// Remove advertisements
    /// </summary>
    private void RemoveAds()
    {
        Debug.Log("AC-130 Gunship - Ads removed");
        // Would disable ad system
    }

    /// <summary>
    /// Add bonus fuel
    /// </summary>
    private void AddBonusFuel()
    {
        Debug.Log("AC-130 Gunship - Bonus fuel added");
    }

    /// <summary>
    /// Add bonus credits
    /// </summary>
    private void AddBonusCredits()
    {
        Debug.Log("AC-130 Gunship - Bonus credits added");
    }

    /// <summary>
    /// Load a specific mission via purchase
    /// </summary>
    public void PurchaseMission(int missionIndex)
    {
        if (missionIndex < 1 || missionIndex > 10) return;

        string productId = $"mission_{missionIndex}";
        if (CanPurchase(productId))
        {
            BuyProductID(productId);
        }
    }

    /// <summary>
    /// Check if a product can be purchased
    /// </summary>
    private bool CanPurchase(string productId)
    {
        if (storeController == null) return false;
        return storeController.HasProduct(productId);
    }

    /// <summary>
    /// Buy a product by ID
    /// </summary>
    private void BuyProductID(string productId)
    {
        if (storeController == null) return;

        // Check if already purchased
        if (purchasedItems.ContainsKey(productId) && !productId.Contains("mission_"))
        {
            Debug.Log($"AC-130 Gunship - {productId} already purchased");
            return;
        }

        // Purchase the product
        storeController.InitiatePurchase(productId);
    }

    /// <summary>
    /// Restore previous purchases (for iOS/Android restore)
    /// </summary>
    public void RestorePurchases()
    {
        if (extensionProvider != null)
        {
            extensionProvider.RestoreTransactions();
        }
    }

    /// <summary>
    /// Load purchased items from PlayerPrefs or local storage
    /// </summary>
    private void LoadPurchasedItems()
    {
        // Load from PlayerPrefs
        int purchaseCount = PlayerPrefs.GetInt("purchase_count", 0);

        for (int i = 0; i < purchaseCount; i++)
        {
            string id = PlayerPrefs.GetString($"purchased_{i}", "");
            if (!string.IsNullOrEmpty(id))
            {
                purchasedItems[id] = true;
            }
        }
    }

    /// <summary>
    /// Save purchased items to PlayerPrefs
    /// </summary>
    private void SavePurchasedItems()
    {
        PlayerPrefs.SetInt("purchase_count", purchasedItems.Count);

        int i = 0;
        foreach (var item in purchasedItems)
        {
            PlayerPrefs.SetString($"purchased_{i}", item.Key);
            i++;
        }

        PlayerPrefs.Save();
    }

    /// <summary>
    /// Check if a specific mission is unlocked
    /// </summary>
    public bool IsMissionUnlocked(int missionIndex)
    {
        if (missionIndex < 1 || missionIndex > 10) return false;

        // Check if purchased via IAP
        if (purchasedItems.ContainsKey($"mission_{missionIndex}"))
        {
            return true;
        }

        // Default: all missions unlocked in full version
        // In demo: only mission 1 unlocked
        return missionIndex == 1; // Demo: only first mission free
    }

    /// <summary>
    /// Check if ads should be shown
    /// </summary>
    public bool ShouldShowAds()
    {
        // Ads should not show if user purchased ad removal
        if (purchasedItems.ContainsKey("remove_ads"))
        {
            return false;
        }

        // Could also check if it's the first session, etc.
        return true;
    }

    /// <summary>
    /// Show rewarded ad (for bonus credits/fuel)
    /// </summary>
    public void ShowRewardedAd()
    {
        if (!ShouldShowAds()) return;

        // In full implementation, would show Unity Ads or AdMob rewarded video
        Debug.Log("AC-130 Gunship - Showing rewarded ad");
        // Would reward player after ad completes
    }

    /// <summary>
    /// Show interstitial ad between missions
    /// </summary>
    public void ShowInterstitialAd()
    {
        if (!ShouldShowAds()) return;

        // In full implementation, would show Unity Ads or AdMob interstitial
        Debug.Log("AC-130 Gunship - Showing interstitial ad between missions");
    }

    /// <summary>
    /// Purchase the full game (all missions)
    /// </summary>
    public void PurchaseFullGame()
    {
        BuyProductID("mission_pack_full");
    }

    /// <summary>
    /// Purchase mission pack 1-5
    ///