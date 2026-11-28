using System;
using UnityEngine;

namespace MobileRacing.Core
{
    /// <summary>
    /// Manages player currency (Cash/Coins), vehicle performance upgrade levels,
    /// and persistent data saving via PlayerPrefs for mobile progression.
    /// </summary>
    public class EconomyManager : MonoBehaviour
    {
        public static EconomyManager Instance { get; private set; }

        private const string PrefsCoinsKey = "RealDrive_PlayerCoins";
        private const string PrefsEngineLevelKey = "RealDrive_Upgrade_Engine";
        private const string PrefsBrakesLevelKey = "RealDrive_Upgrade_Brakes";
        private const string PrefsHandlingLevelKey = "RealDrive_Upgrade_Handling";
        private const string PrefsNitroLevelKey = "RealDrive_Upgrade_Nitro";
        private const string PrefsColorRKey = "RealDrive_CarColor_R";
        private const string PrefsColorGKey = "RealDrive_CarColor_G";
        private const string PrefsColorBKey = "RealDrive_CarColor_B";

        [Header("Starting Balance")]
        [SerializeField] private int startingCoins = 2500;
        [SerializeField] private int upgradeBaseCost = 1500;

        public int CurrentCoins { get; private set; }
        public int EngineLevel { get; private set; }
        public int BrakesLevel { get; private set; }
        public int HandlingLevel { get; private set; }
        public int NitroLevel { get; private set; }

        public event Action<int> OnCoinsChanged;
        public event Action<string, int> OnUpgradePurchased;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            LoadEconomyData();
        }

        private void LoadEconomyData()
        {
            CurrentCoins = PlayerPrefs.GetInt(PrefsCoinsKey, startingCoins);
            EngineLevel = PlayerPrefs.GetInt(PrefsEngineLevelKey, 1);
            BrakesLevel = PlayerPrefs.GetInt(PrefsBrakesLevelKey, 1);
            HandlingLevel = PlayerPrefs.GetInt(PrefsHandlingLevelKey, 1);
            NitroLevel = PlayerPrefs.GetInt(PrefsNitroLevelKey, 1);
        }

        public void AddCoins(int amount)
        {
            CurrentCoins += amount;
            PlayerPrefs.SetInt(PrefsCoinsKey, CurrentCoins);
            PlayerPrefs.Save();
            OnCoinsChanged?.Invoke(CurrentCoins);
            Debug.Log($"<color=gold>[EconomyManager]</color> +${amount} added. New Balance: ${CurrentCoins}");
        }

        public bool TryPurchaseUpgrade(string upgradeType)
        {
            int currentLevel = GetUpgradeLevel(upgradeType);
            int cost = CalculateUpgradeCost(currentLevel);

            if (CurrentCoins >= cost)
            {
                CurrentCoins -= cost;
                int newLevel = currentLevel + 1;
                SetUpgradeLevel(upgradeType, newLevel);

                PlayerPrefs.SetInt(PrefsCoinsKey, CurrentCoins);
                PlayerPrefs.Save();

                OnCoinsChanged?.Invoke(CurrentCoins);
                OnUpgradePurchased?.Invoke(upgradeType, newLevel);
                Debug.Log($"<color=green>[EconomyManager]</color> Upgraded {upgradeType} to Level {newLevel} for ${cost}!");
                return true;
            }

            Debug.LogWarning($"<color=red>[EconomyManager]</color> Insufficient coins for {upgradeType}! Needed: ${cost}, Had: ${CurrentCoins}");
            return false;
        }

        public int GetUpgradeLevel(string type)
        {
            switch (type.ToLower())
            {
                case "engine": return EngineLevel;
                case "brakes": return BrakesLevel;
                case "handling": return HandlingLevel;
                case "nitro": return NitroLevel;
                default: return 1;
            }
        }

        private void SetUpgradeLevel(string type, int level)
        {
            switch (type.ToLower())
            {
                case "engine":
                    EngineLevel = level;
                    PlayerPrefs.SetInt(PrefsEngineLevelKey, level);
                    break;
                case "brakes":
                    BrakesLevel = level;
                    PlayerPrefs.SetInt(PrefsBrakesLevelKey, level);
                    break;
                case "handling":
                    HandlingLevel = level;
                    PlayerPrefs.SetInt(PrefsHandlingLevelKey, level);
                    break;
                case "nitro":
                    NitroLevel = level;
                    PlayerPrefs.SetInt(PrefsNitroLevelKey, level);
                    break;
            }
        }

        public int CalculateUpgradeCost(int currentLevel)
        {
            return upgradeBaseCost * currentLevel;
        }

        public void SaveCarColor(Color color)
        {
            PlayerPrefs.SetFloat(PrefsColorRKey, color.r);
            PlayerPrefs.SetFloat(PrefsColorGKey, color.g);
            PlayerPrefs.SetFloat(PrefsColorBKey, color.b);
            PlayerPrefs.Save();
        }

        public Color LoadCarColor()
        {
            float r = PlayerPrefs.GetFloat(PrefsColorRKey, 0.85f);
            float g = PlayerPrefs.GetFloat(PrefsColorGKey, 0.15f);
            float b = PlayerPrefs.GetFloat(PrefsColorBKey, 0.15f);
            return new Color(r, g, b, 1f);
        }
    }
}
