using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using MobileRacing.Core;
using MobileRacing.Cricket;

namespace MobileRacing.UI
{
    public enum MenuScreenState
    {
        Home,
        MatchSetup,
        SelectXI,
        CoinToss,
        ProShop
    }

    /// <summary>
    /// Clean, resolution-independent (1280x720 scaled) "BOUNDARY LIVE" Sports Broadcast Main Menu.
    /// </summary>
    public class MainMenuUI : MonoBehaviour
    {
        private MenuScreenState currentScreen = MenuScreenState.Home;

        private bool isTossing;
        private bool tossResolved;
        private bool playerWonToss;
        private string playerCall = "";
        private string tossResultText = "";
        private float coinFlipAngle;
        private int selectedSquadIndex = 0;
        private int swapSourceIndex = -1;

        private GUIStyle brandWhiteStyle;
        private GUIStyle brandLimeStyle;
        private GUIStyle cardTitleStyle;
        private GUIStyle cardSubStyle;
        private GUIStyle labelMutedStyle;
        private GUIStyle labelWhiteStyle;
        private GUIStyle labelRightStyle;
        private GUIStyle badgeCodeStyle;
        private GUIStyle centerStyle;
        private GUIStyle jerseyNumStyle;
        private bool stylesInit;

        private void Start()
        {
            _ = MatchConfig.Instance;
        }

        private void InitStyles()
        {
            if (stylesInit) return;

            brandWhiteStyle = new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
            brandWhiteStyle.normal.textColor = Color.white;

            brandLimeStyle = new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
            brandLimeStyle.normal.textColor = CricketUITheme.AccentLime;

            cardTitleStyle = new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
            cardTitleStyle.normal.textColor = Color.white;

            cardSubStyle = new GUIStyle(GUI.skin.label) { fontSize = 13, fontStyle = FontStyle.Normal, alignment = TextAnchor.MiddleLeft };
            cardSubStyle.normal.textColor = CricketUITheme.TextMuted;

            labelMutedStyle = new GUIStyle(GUI.skin.label) { fontSize = 12, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
            labelMutedStyle.normal.textColor = CricketUITheme.TextMuted;

            labelWhiteStyle = new GUIStyle(GUI.skin.label) { fontSize = 15, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
            labelWhiteStyle.normal.textColor = Color.white;

            labelRightStyle = new GUIStyle(GUI.skin.label) { fontSize = 14, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleRight };
            labelRightStyle.normal.textColor = Color.white;

            badgeCodeStyle = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            badgeCodeStyle.normal.textColor = CricketUITheme.AccentLime;

            centerStyle = new GUIStyle(GUI.skin.label) { fontSize = 15, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            centerStyle.normal.textColor = Color.white;

            jerseyNumStyle = new GUIStyle(GUI.skin.label) { fontSize = 34, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            jerseyNumStyle.normal.textColor = CricketUITheme.AccentLime;

            stylesInit = true;
        }

        private void OnGUI()
        {
            if (SceneManager.GetActiveScene().name != SceneNavigation.SceneMainMenu) return;
            InitStyles();

            CricketUITheme.BeginScaledUI(out float w, out float h);

            // Clean opaque dark-obsidian & subtle emerald backdrop (hides any leftover scene geometry)
            GUI.color = new Color(0.04f, 0.07f, 0.08f, 1f);
            GUI.DrawTexture(new Rect(0, 0, w, h), CricketUITheme.SolidTex);
            GUI.color = new Color(0.07f, 0.18f, 0.11f, 0.35f);
            GUI.DrawTexture(new Rect(w * 0.35f, h * 0.25f, w * 0.65f, h * 0.75f), CricketUITheme.CircleTex);
            GUI.color = Color.white;

            DrawTopHeader(w);

            switch (currentScreen)
            {
                case MenuScreenState.Home:
                    DrawHomeScreen(w, h);
                    break;
                case MenuScreenState.MatchSetup:
                    DrawMatchSetupScreen(w, h);
                    break;
                case MenuScreenState.SelectXI:
                    DrawSelectXIScreen(w, h);
                    break;
                case MenuScreenState.CoinToss:
                    DrawCoinTossScreen(w, h);
                    break;
                case MenuScreenState.ProShop:
                    DrawProShopScreen(w, h);
                    break;
            }

            CricketUITheme.EndScaledUI();
        }

        private void DrawTopHeader(float w)
        {
            GUI.color = CricketUITheme.AccentRed;
            GUI.DrawTexture(new Rect(42f, 28f, 20f, 20f), CricketUITheme.CircleTex);
            GUI.color = Color.white;

            GUI.Label(new Rect(72f, 22f, 145f, 32f), "BOUNDARY", brandWhiteStyle);
            GUI.Label(new Rect(206f, 22f, 90f, 32f), "LIVE", brandLimeStyle);

            int coins = EconomyManager.Instance != null ? EconomyManager.Instance.CurrentCoins : 2500;
            Rect coinsRect = new Rect(w - 320f, 20f, 148f, 38f);
            CricketUITheme.DrawCard(coinsRect);
            GUI.Label(new Rect(coinsRect.x + 14f, coinsRect.y, 60f, 38f), "COINS", labelMutedStyle);
            GUI.Label(new Rect(coinsRect.x + 62f, coinsRect.y, 74f, 38f), $"{coins:N0}", labelRightStyle);

            Rect profRect = new Rect(w - 162f, 20f, 122f, 38f);
            CricketUITheme.DrawCard(profRect);
            GUI.Label(new Rect(profRect.x + 12f, profRect.y + 4f, 90f, 18f), "Skipper", labelWhiteStyle);
            GUI.Label(new Rect(profRect.x + 12f, profRect.y + 20f, 90f, 14f), "Pro Tour", cardSubStyle);
        }

        private void DrawHomeScreen(float w, float h)
        {
            MatchConfig cfg = MatchConfig.Instance;
            float leftX = 42f;
            float colW = 360f;
            float y = 130f;

            GUI.Label(new Rect(leftX, y, 120f, 22f), "PLAY", labelMutedStyle);
            y += 30f;

            // 1. QUICK MATCH
            Rect qmRect = new Rect(leftX, y, colW, 76f);
            CricketUITheme.DrawCard(qmRect, highlighted: true);
            GUI.Label(new Rect(qmRect.x + 20f, qmRect.y + 12f, colW - 50f, 28f), "QUICK MATCH", cardTitleStyle);
            GUI.Label(new Rect(qmRect.x + 20f, qmRect.y + 42f, colW - 50f, 22f), $"{cfg.SelectedOvers} Overs • {(cfg.IsNightMatch ? "Night" : "Day")}", cardSubStyle);
            GUI.Label(new Rect(qmRect.x + colW - 32f, qmRect.y + 22f, 24f, 32f), ">", brandLimeStyle);
            if (GUI.Button(qmRect, GUIContent.none, GUIStyle.none))
            {
                cfg.IsWorldCupMode = false;
                currentScreen = MenuScreenState.MatchSetup;
            }
            y += 88f;

            // 2. TOURNAMENT
            Rect wcRect = new Rect(leftX, y, colW, 60f);
            CricketUITheme.DrawCard(wcRect);
            GUI.Label(new Rect(wcRect.x + 20f, wcRect.y + 16f, 150f, 28f), "TOURNAMENT", labelWhiteStyle);
            GUI.Label(new Rect(wcRect.x + 160f, wcRect.y + 16f, colW - 180f, 28f), cfg.IsWorldCupMode ? cfg.WorldCupRoundLabel : "World Cup", labelRightStyle);
            if (GUI.Button(wcRect, GUIContent.none, GUIStyle.none))
            {
                cfg.IsWorldCupMode = true;
                cfg.SelectedOvers = 5;
                currentScreen = MenuScreenState.MatchSetup;
            }
            y += 70f;

            // 3. PRO SHOP
            Rect shopRect = new Rect(leftX, y, colW, 60f);
            CricketUITheme.DrawCard(shopRect);
            GUI.Label(new Rect(shopRect.x + 20f, shopRect.y + 16f, 150f, 28f), "PRO SHOP", labelWhiteStyle);
            GUI.Label(new Rect(shopRect.x + 160f, shopRect.y + 16f, colW - 180f, 28f), "Bat & Pace Upgrades", labelRightStyle);
            if (GUI.Button(shopRect, GUIContent.none, GUIStyle.none))
            {
                currentScreen = MenuScreenState.ProShop;
            }
            y += 70f;

            // 4. CONDITIONS
            Rect timeRect = new Rect(leftX, y, colW, 60f);
            CricketUITheme.DrawCard(timeRect);
            GUI.Label(new Rect(timeRect.x + 20f, timeRect.y + 16f, 150f, 28f), "CONDITIONS", labelWhiteStyle);
            GUI.Label(new Rect(timeRect.x + 160f, timeRect.y + 16f, colW - 180f, 28f), cfg.IsNightMatch ? "Night Floodlit" : "Day Golden Hour", labelRightStyle);
            if (GUI.Button(timeRect, GUIContent.none, GUIStyle.none))
            {
                cfg.IsNightMatch = !cfg.IsNightMatch;
            }
            y += 74f;

            // Bottom 2 buttons
            float halfW = (colW - 12f) * 0.5f;
            Rect setupBtn = new Rect(leftX, y, halfW, 46f);
            CricketUITheme.DrawCard(setupBtn);
            GUI.Label(setupBtn, "Select XI", centerStyle);
            if (GUI.Button(setupBtn, GUIContent.none, GUIStyle.none))
            {
                selectedSquadIndex = 0;
                swapSourceIndex = -1;
                currentScreen = MenuScreenState.SelectXI;
            }

            Rect exitBtn = new Rect(leftX + halfW + 12f, y, halfW, 46f);
            CricketUITheme.DrawCard(exitBtn);
            GUI.Label(exitBtn, "Exit", centerStyle);
            if (GUI.Button(exitBtn, GUIContent.none, GUIStyle.none))
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            }

            // CENTER: Stylized Cricketer Showcase (matches mockup silhouette)
            DrawCenterCricketerShowcase(w * 0.49f, 210f, cfg.PlayerTeam);

            // RIGHT: NEXT FIXTURE CARD
            float fixW = 420f;
            float fixX = w - fixW - 42f;
            float fixY = 175f;
            CricketUITheme.DrawCard(new Rect(fixX, fixY, fixW, 310f));

            GUI.Label(new Rect(fixX + 22f, fixY + 18f, 140f, 24f), "NEXT FIXTURE", labelMutedStyle);
            Rect pillR = new Rect(fixX + fixW - 138f, fixY + 16f, 116f, 26f);
            CricketUITheme.DrawLimePill(pillR);
            var darkPill = new GUIStyle(labelMutedStyle) { alignment = TextAnchor.MiddleCenter };
            darkPill.normal.textColor = Color.black;
            GUI.Label(pillR, cfg.IsNightMatch ? "TONIGHT 7:30" : "DAY 2:30 PM", darkPill);

            var pTeam = cfg.PlayerTeam;
            var oTeam = cfg.OpponentTeam;

            Rect pBadge = new Rect(fixX + 54f, fixY + 62f, 74f, 74f);
            CricketUITheme.DrawCard(pBadge, highlighted: true);
            GUI.Label(pBadge, pTeam.shortCode, badgeCodeStyle);
            GUI.Label(new Rect(fixX + 22f, fixY + 142f, 138f, 24f), pTeam.teamName, centerStyle);

            GUI.Label(new Rect(fixX + fixW * 0.5f - 20f, fixY + 86f, 40f, 30f), "VS", labelMutedStyle);

            Rect oBadge = new Rect(fixX + fixW - 128f, fixY + 62f, 74f, 74f);
            CricketUITheme.DrawCard(oBadge);
            GUI.Label(oBadge, oTeam.shortCode, badgeCodeStyle);
            GUI.Label(new Rect(fixX + fixW - 160f, fixY + 142f, 138f, 24f), oTeam.teamName, centerStyle);

            GUI.Label(new Rect(fixX + 22f, fixY + 182f, 100f, 20f), "Venue", cardSubStyle);
            GUI.Label(new Rect(fixX + 120f, fixY + 182f, fixW - 142f, 20f), "Floodlight Cricket Arena", labelRightStyle);

            GUI.Label(new Rect(fixX + 22f, fixY + 206f, 100f, 20f), "Conditions", cardSubStyle);
            GUI.Label(new Rect(fixX + 120f, fixY + 206f, fixW - 142f, 20f), cfg.IsNightMatch ? "Clear • 27°C • Dew likely" : "Sunny • 30°C • Hard Pitch", labelRightStyle);

            GUI.Label(new Rect(fixX + 22f, fixY + 236f, 120f, 18f), "Pitch: pace", cardSubStyle);
            GUI.Label(new Rect(fixX + fixW - 62f, fixY + 236f, 40f, 18f), "64%", labelRightStyle);
            CricketUITheme.DrawProgressBar(new Rect(fixX + 22f, fixY + 256f, fixW - 44f, 6f), 0.64f, CricketUITheme.AccentLime);

            GUI.Label(new Rect(fixX + 22f, fixY + 270f, 120f, 18f), "Pitch: spin", cardSubStyle);
            GUI.Label(new Rect(fixX + fixW - 62f, fixY + 270f, 40f, 18f), "52%", labelRightStyle);
            CricketUITheme.DrawProgressBar(new Rect(fixX + 22f, fixY + 290f, fixW - 44f, 6f), 0.52f, CricketUITheme.AccentAmber);
        }

        private void DrawCenterCricketerShowcase(float cx, float topY, TeamKitPreset kit)
        {
            // Helmet + Visor
            GUI.color = new Color(0.08f, 0.16f, 0.14f, 0.95f);
            GUI.DrawTexture(new Rect(cx - 26f, topY, 52f, 52f), CricketUITheme.CircleTex);
            GUI.color = CricketUITheme.AccentLime;
            GUI.DrawTexture(new Rect(cx - 18f, topY + 10f, 36f, 5f), CricketUITheme.SolidTex);

            // Jersey Torso
            GUI.color = kit.jerseyColor;
            GUI.DrawTexture(new Rect(cx - 46f, topY + 62f, 92f, 125f), CricketUITheme.SolidTex);
            GUI.color = Color.white;
            GUI.Label(new Rect(cx - 46f, topY + 80f, 92f, 60f), "14", jerseyNumStyle);

            // White Pads
            GUI.color = new Color(0.92f, 0.94f, 0.94f, 0.95f);
            GUI.DrawTexture(new Rect(cx - 38f, topY + 192f, 32f, 110f), CricketUITheme.SolidTex);
            GUI.DrawTexture(new Rect(cx + 6f, topY + 192f, 32f, 110f), CricketUITheme.SolidTex);

            // English Willow Bat
            GUI.color = new Color(0.86f, 0.72f, 0.48f, 1f);
            GUI.DrawTexture(new Rect(cx + 26f, topY + 148f, 22f, 155f), CricketUITheme.SolidTex);
            GUI.color = Color.white;
        }

        private void DrawMatchSetupScreen(float w, float h)
        {
            MatchConfig cfg = MatchConfig.Instance;
            float panelW = 860f;
            float startX = (w - panelW) * 0.5f;

            float colW = 415f;
            DrawTeamSelector(startX, 110f, colW, 290f, "YOUR TEAM", true, cfg);
            DrawTeamSelector(startX + panelW - colW, 110f, colW, 290f, "OPPONENT (AI)", false, cfg);

            GUI.Label(new Rect(startX, 420f, panelW, 24f), "MATCH FORMAT (OVERS)", labelMutedStyle);
            int[] overOptions = { 2, 5, 20 };
            float overBtnW = (panelW - 24f) / 3f;
            for (int i = 0; i < overOptions.Length; i++)
            {
                int ov = overOptions[i];
                Rect r = new Rect(startX + i * (overBtnW + 12f), 450f, overBtnW, 50f);
                CricketUITheme.DrawCard(r, cfg.SelectedOvers == ov);
                GUI.Label(r, $"{ov} OVERS", centerStyle);
                if (GUI.Button(r, GUIContent.none, GUIStyle.none)) cfg.SelectedOvers = ov;
            }

            Rect backR = new Rect(startX, 550f, 150f, 50f);
            CricketUITheme.DrawCard(backR);
            GUI.Label(backR, "◀ BACK", centerStyle);
            if (GUI.Button(backR, GUIContent.none, GUIStyle.none)) currentScreen = MenuScreenState.Home;

            Rect dayR = new Rect((w - 220f) * 0.5f - 105f, 550f, 195f, 50f);
            CricketUITheme.DrawCard(dayR, cfg.IsNightMatch);
            GUI.Label(dayR, cfg.IsNightMatch ? "🌙 NIGHT MATCH" : "☀️ DAY MATCH", centerStyle);
            if (GUI.Button(dayR, GUIContent.none, GUIStyle.none)) cfg.IsNightMatch = !cfg.IsNightMatch;

            Rect xiR = new Rect((w - 220f) * 0.5f + 105f, 550f, 185f, 50f);
            CricketUITheme.DrawCard(xiR);
            GUI.Label(xiR, "SELECT XI", centerStyle);
            if (GUI.Button(xiR, GUIContent.none, GUIStyle.none))
            {
                selectedSquadIndex = 0;
                swapSourceIndex = -1;
                currentScreen = MenuScreenState.SelectXI;
            }

            Rect tossR = new Rect(startX + panelW - 220f, 548f, 220f, 54f);
            CricketUITheme.DrawLimePill(tossR);
            var darkText = new GUIStyle(centerStyle); darkText.normal.textColor = Color.black;
            GUI.Label(tossR, "COIN TOSS ▶", darkText);
            if (GUI.Button(tossR, GUIContent.none, GUIStyle.none))
            {
                ResetTossState();
                currentScreen = MenuScreenState.CoinToss;
            }
        }

        private void DrawTeamSelector(float x, float y, float width, float height, string header, bool isPlayer, MatchConfig cfg)
        {
            CricketUITheme.DrawCard(new Rect(x, y, width, height));
            GUI.Label(new Rect(x + 18f, y + 12f, width - 36f, 24f), header, labelMutedStyle);

            CricketTeamId activeId = isPlayer ? cfg.PlayerTeamId : cfg.OpponentTeamId;
            TeamKitPreset activePreset = MatchConfig.GetPreset(activeId);

            GUI.color = activePreset.jerseyColor;
            GUI.DrawTexture(new Rect(x + 18f, y + 44f, 34f, 34f), CricketUITheme.SolidTex);
            GUI.color = Color.white;
            GUI.Label(new Rect(x + 62f, y + 44f, width - 80f, 34f), $"{activePreset.teamName} ({activePreset.shortCode})", cardTitleStyle);

            float btnW = (width - 48f) * 0.5f;
            float btnH = 54f;
            for (int i = 0; i < MatchConfig.AllTeams.Length; i++)
            {
                var team = MatchConfig.AllTeams[i];
                float bx = x + 18f + (i % 2) * (btnW + 12f);
                float by = y + 98f + (i / 2) * (btnH + 14f);
                Rect tr = new Rect(bx, by, btnW, btnH);
                CricketUITheme.DrawCard(tr, team.id == activeId);
                GUI.Label(tr, team.teamName, centerStyle);
                if (GUI.Button(tr, GUIContent.none, GUIStyle.none))
                {
                    if (isPlayer)
                    {
                        cfg.PlayerTeamId = team.id;
                        cfg.ResetPlayerXI();
                        if (cfg.OpponentTeamId == team.id)
                            cfg.OpponentTeamId = MatchConfig.AllTeams[(i + 1) % MatchConfig.AllTeams.Length].id;
                    }
                    else
                    {
                        cfg.OpponentTeamId = team.id;
                        if (cfg.PlayerTeamId == team.id)
                            cfg.PlayerTeamId = MatchConfig.AllTeams[(i + 1) % MatchConfig.AllTeams.Length].id;
                    }
                }
            }
        }

        private void DrawSelectXIScreen(float w, float h)
        {
            MatchConfig cfg = MatchConfig.Instance;
            CricketerProfile[] squad = cfg.GetActivePlayerXI();
            float leftX = 42f;
            float listW = 760f;

            // Header
            GUI.Label(new Rect(leftX, 74f, 400f, 20f), $"TEAM SETUP  •  {cfg.PlayerTeam.teamName}", labelMutedStyle);
            GUI.Label(new Rect(leftX, 94f, 400f, 36f), "SELECT YOUR XI", new GUIStyle(brandWhiteStyle) { fontSize = 28 });

            int totalOvr = 0;
            for (int i = 0; i < squad.Length; i++)
                totalOvr += Mathf.Max(squad[i].battingRating, squad[i].bowlingRating);
            int teamRating = Mathf.RoundToInt(totalOvr / (float)squad.Length);

            Rect trR = new Rect(w - 300f, 92f, 130f, 34f);
            CricketUITheme.DrawCard(trR);
            GUI.Label(new Rect(trR.x + 12f, trR.y, 90f, 34f), "Team rating", cardSubStyle);
            GUI.Label(new Rect(trR.x + 92f, trR.y, 30f, 34f), $"{teamRating}", brandLimeStyle);

            Rect sqR = new Rect(w - 160f, 92f, 118f, 34f);
            CricketUITheme.DrawCard(sqR);
            GUI.Label(sqR, "Squad  11 / 11", centerStyle);

            // Left 11-Player List Card
            CricketUITheme.DrawCard(new Rect(leftX, 142f, listW, 476f));
            for (int i = 0; i < squad.Length; i++)
            {
                var p = squad[i];
                int ovr = Mathf.Max(p.battingRating, p.bowlingRating);
                string roleStr = i < 2 ? "Opener" : (i < 4 ? "Top order" : (i == 4 ? "Middle order" : (i == 5 ? "Wicketkeeper" : (p.bowlingStyle == BowlingStyle.Fast ? "Fast bowler" : (p.bowlingStyle == BowlingStyle.Medium ? "All-rounder" : "Spinner")))));

                float rowY = 152f + i * 41f;
                Rect rowR = new Rect(leftX + 12f, rowY, listW - 24f, 38f);
                bool isSel = (i == selectedSquadIndex);
                bool isSwapSrc = (i == swapSourceIndex);
                if (isSel || isSwapSrc) CricketUITheme.DrawCard(rowR, true);

                GUI.Label(new Rect(rowR.x + 12f, rowR.y, 28f, 38f), $"{i + 1}", isSel ? brandLimeStyle : labelMutedStyle);
                GUI.Label(new Rect(rowR.x + 44f, rowR.y, 175f, 38f), p.name, labelWhiteStyle);
                GUI.Label(new Rect(rowR.x + 225f, rowR.y, 130f, 38f), roleStr, cardSubStyle);

                CricketUITheme.DrawProgressBar(new Rect(rowR.x + 365f, rowR.y + 16f, 285f, 6f), ovr / 100f, isSel ? CricketUITheme.AccentLime : new Color(0.55f, 0.62f, 0.60f));
                GUI.Label(new Rect(rowR.x + 665f, rowR.y, 50f, 38f), $"{ovr}", labelRightStyle);

                if (GUI.Button(rowR, GUIContent.none, GUIStyle.none))
                {
                    if (swapSourceIndex >= 0 && swapSourceIndex != i)
                    {
                        (squad[swapSourceIndex], squad[i]) = (squad[i], squad[swapSourceIndex]);
                        swapSourceIndex = -1;
                    }
                    selectedSquadIndex = i;
                }
            }

            // Right Selected Player Inspector Card
            float rightX = leftX + listW + 20f;
            float rightW = w - rightX - 42f;
            CricketUITheme.DrawCard(new Rect(rightX, 142f, rightW, 476f));

            var sp = squad[Mathf.Clamp(selectedSquadIndex, 0, squad.Length - 1)];
            int spOvr = Mathf.Max(sp.battingRating, sp.bowlingRating);
            string spRole = selectedSquadIndex < 2 ? "OPENER" : (sp.bowlingStyle == BowlingStyle.Fast ? "FAST BOWLER" : "BATTER / ALL-ROUNDER");

            Rect avatarR = new Rect(rightX + 20f, 162f, 128f, 165f);
            CricketUITheme.DrawCard(avatarR);
            GUI.color = cfg.PlayerTeam.jerseyColor;
            GUI.DrawTexture(new Rect(avatarR.x + 30f, avatarR.y + 24f, 68f, 76f), CricketUITheme.SolidTex);
            GUI.color = Color.white;
            GUI.Label(new Rect(avatarR.x + 30f, avatarR.y + 32f, 68f, 52f), $"{sp.jerseyNumber}", jerseyNumStyle);
            GUI.color = new Color(0.92f, 0.94f, 0.94f);
            GUI.DrawTexture(new Rect(avatarR.x + 36f, avatarR.y + 104f, 24f, 44f), CricketUITheme.SolidTex);
            GUI.DrawTexture(new Rect(avatarR.x + 68f, avatarR.y + 104f, 24f, 44f), CricketUITheme.SolidTex);
            GUI.color = Color.white;

            float infoX = rightX + 164f;
            GUI.Label(new Rect(infoX, 174f, rightW - 180f, 20f), spRole, labelMutedStyle);
            GUI.Label(new Rect(infoX, 198f, rightW - 180f, 32f), sp.name.ToUpper(), cardTitleStyle);
            GUI.Label(new Rect(infoX, 230f, rightW - 180f, 20f), sp.isLeftHanded ? "Left-hand bat" : "Right-hand bat", cardSubStyle);
            GUI.Label(new Rect(infoX, 264f, 65f, 44f), $"{spOvr}", new GUIStyle(jerseyNumStyle) { fontSize = 38, alignment = TextAnchor.MiddleLeft });
            GUI.Label(new Rect(infoX + 66f, 282f, 50f, 22f), "OVR", labelMutedStyle);

            // 4 Stat Bars
            DrawPlayerStatBar(rightX + 20f, 360f, rightW - 40f, "Power", sp.battingRating, CricketUITheme.AccentLime);
            DrawPlayerStatBar(rightX + 20f, 412f, rightW - 40f, "Timing", Mathf.Clamp(sp.battingRating + 3, 40, 99), CricketUITheme.AccentLime);
            DrawPlayerStatBar(rightX + 20f, 464f, rightW - 40f, "Running", 76, CricketUITheme.AccentAmber);
            DrawPlayerStatBar(rightX + 20f, 516f, rightW - 40f, "Bowling", Mathf.Max(45, sp.bowlingRating), CricketUITheme.AccentAmber);

            // Footer Buttons: Swap | Back | Auto pick | Confirm XI
            Rect swapR = new Rect(leftX, 636f, 130f, 44f);
            CricketUITheme.DrawCard(swapR, swapSourceIndex >= 0);
            GUI.Label(swapR, swapSourceIndex >= 0 ? "Select Target..." : "⇄ Swap", centerStyle);
            if (GUI.Button(swapR, GUIContent.none, GUIStyle.none))
                swapSourceIndex = (swapSourceIndex >= 0) ? -1 : selectedSquadIndex;

            Rect backR = new Rect(leftX + 144f, 636f, 110f, 44f);
            CricketUITheme.DrawCard(backR);
            GUI.Label(backR, "◀ Back", centerStyle);
            if (GUI.Button(backR, GUIContent.none, GUIStyle.none)) currentScreen = MenuScreenState.Home;

            Rect autoR = new Rect(w - 310f, 636f, 125f, 44f);
            CricketUITheme.DrawCard(autoR);
            GUI.Label(autoR, "Auto pick", centerStyle);
            if (GUI.Button(autoR, GUIContent.none, GUIStyle.none))
            {
                cfg.ResetPlayerXI();
                swapSourceIndex = -1;
            }

            Rect confirmR = new Rect(w - 172f, 634f, 130f, 48f);
            CricketUITheme.DrawLimePill(confirmR);
            var darkTxt = new GUIStyle(centerStyle); darkTxt.normal.textColor = Color.black;
            GUI.Label(confirmR, "Confirm XI", darkTxt);
            if (GUI.Button(confirmR, GUIContent.none, GUIStyle.none))
            {
                ResetTossState();
                currentScreen = MenuScreenState.CoinToss;
            }
        }

        private void DrawPlayerStatBar(float x, float y, float w, string label, int val, Color col)
        {
            GUI.Label(new Rect(x, y, 120f, 20f), label, cardSubStyle);
            GUI.Label(new Rect(x + w - 40f, y, 40f, 20f), $"{val}", labelRightStyle);
            CricketUITheme.DrawProgressBar(new Rect(x, y + 24f, w, 6f), val / 100f, col);
        }

        private void ResetTossState()
        {
            isTossing = false;
            tossResolved = false;
            playerWonToss = false;
            playerCall = "";
            tossResultText = "CALL HEADS OR TAILS";
            coinFlipAngle = 0f;
        }

        private void DrawCoinTossScreen(float w, float h)
        {
            MatchConfig cfg = MatchConfig.Instance;
            float panelW = 580f;
            float panelX = (w - panelW) * 0.5f;

            GUI.Label(new Rect(0, 120f, w, 34f), $"{cfg.PlayerTeam.teamName} VS {cfg.OpponentTeam.teamName} • {cfg.SelectedOvers} OVERS", centerStyle);

            float coinSize = 110f;
            float scaleX = isTossing ? Mathf.Max(0.15f, Mathf.Abs(Mathf.Cos(coinFlipAngle))) : 1f;
            Rect coinRect = new Rect((w - coinSize * scaleX) * 0.5f, 185f, coinSize * scaleX, coinSize);
            GUI.color = CricketUITheme.AccentAmber;
            GUI.DrawTexture(coinRect, CricketUITheme.CircleTex);
            GUI.color = Color.white;

            var darkText = new GUIStyle(centerStyle) { fontSize = 24 };
            darkText.normal.textColor = Color.black;
            string face = isTossing ? (Mathf.Sin(coinFlipAngle) >= 0 ? "H" : "T") : (tossResolved ? (playerWonToss ? playerCall[0].ToString() : "★") : "TOSS");
            GUI.Label(coinRect, face, darkText);

            Rect msgR = new Rect(panelX, 330f, panelW, 50f);
            CricketUITheme.DrawCard(msgR);
            GUI.Label(msgR, tossResultText, centerStyle);

            if (!isTossing && !tossResolved)
            {
                Rect hR = new Rect(w * 0.5f - 175f, 415f, 160f, 56f);
                CricketUITheme.DrawCard(hR, true);
                GUI.Label(hR, "HEADS", centerStyle);
                if (GUI.Button(hR, GUIContent.none, GUIStyle.none)) StartCoroutine(PerformCoinTossRoutine("HEADS"));

                Rect tR = new Rect(w * 0.5f + 15f, 415f, 160f, 56f);
                CricketUITheme.DrawCard(tR, true);
                GUI.Label(tR, "TAILS", centerStyle);
                if (GUI.Button(tR, GUIContent.none, GUIStyle.none)) StartCoroutine(PerformCoinTossRoutine("TAILS"));
            }
            else if (tossResolved)
            {
                if (playerWonToss)
                {
                    Rect batR = new Rect(w * 0.5f - 195f, 415f, 180f, 56f);
                    CricketUITheme.DrawLimePill(batR);
                    var bTxt = new GUIStyle(centerStyle); bTxt.normal.textColor = Color.black;
                    GUI.Label(batR, "BAT FIRST", bTxt);
                    if (GUI.Button(batR, GUIContent.none, GUIStyle.none)) LaunchMatch(true);

                    Rect bowlR = new Rect(w * 0.5f + 15f, 415f, 180f, 56f);
                    CricketUITheme.DrawCard(bowlR, true);
                    GUI.Label(bowlR, "BOWL FIRST", centerStyle);
                    if (GUI.Button(bowlR, GUIContent.none, GUIStyle.none)) LaunchMatch(false);
                }
                else
                {
                    Rect startR = new Rect(w * 0.5f - 130f, 415f, 260f, 56f);
                    CricketUITheme.DrawLimePill(startR);
                    var bTxt = new GUIStyle(centerStyle); bTxt.normal.textColor = Color.black;
                    GUI.Label(startR, "START MATCH ▶", bTxt);
                    if (GUI.Button(startR, GUIContent.none, GUIStyle.none)) LaunchMatch(cfg.PlayerBatsFirst);
                }
            }

            if (!isTossing)
            {
                Rect backR = new Rect(panelX, 550f, 140f, 46f);
                CricketUITheme.DrawCard(backR);
                GUI.Label(backR, "◀ BACK", centerStyle);
                if (GUI.Button(backR, GUIContent.none, GUIStyle.none)) currentScreen = MenuScreenState.MatchSetup;
            }
        }

        private void DrawProShopScreen(float w, float h)
        {
            var econ = EconomyManager.Instance;
            float panelW = 720f;
            float startX = (w - panelW) * 0.5f;

            GUI.Label(new Rect(startX, 115f, panelW, 28f), "PRO SHOP & SKILL UPGRADES", labelMutedStyle);

            if (econ != null)
            {
                DrawShopRow(startX, 165f, panelW, "WILLOW BAT POWER (+4% Exit Speed)", "engine", econ.EngineLevel, econ);
                DrawShopRow(startX, 255f, panelW, "TIMING SWEET-SPOT (+Timing Window)", "handling", econ.HandlingLevel, econ);
                DrawShopRow(startX, 345f, panelW, "FAST BOWLING PACE (+2.5 KM/H)", "nitro", econ.NitroLevel, econ);
            }

            Rect backR = new Rect(startX, 500f, 150f, 48f);
            CricketUITheme.DrawCard(backR);
            GUI.Label(backR, "◀ BACK", centerStyle);
            if (GUI.Button(backR, GUIContent.none, GUIStyle.none)) currentScreen = MenuScreenState.Home;
        }

        private void DrawShopRow(float x, float y, float w, string label, string key, int level, EconomyManager econ)
        {
            Rect cardR = new Rect(x, y, w * 0.70f, 68f);
            CricketUITheme.DrawCard(cardR);
            GUI.Label(new Rect(x + 18f, y + 12f, w * 0.65f, 24f), label, labelWhiteStyle);
            GUI.Label(new Rect(x + 18f, y + 38f, w * 0.65f, 20f), $"Current Level: {level}", cardSubStyle);

            int cost = econ.CalculateUpgradeCost(level);
            Rect buyR = new Rect(x + w * 0.72f, y, w * 0.28f, 68f);
            CricketUITheme.DrawCard(buyR, econ.CurrentCoins >= cost);
            GUI.Label(buyR, $"UPGRADE\n{cost} COINS", centerStyle);
            if (GUI.Button(buyR, GUIContent.none, GUIStyle.none)) econ.TryPurchaseUpgrade(key);
        }

        private IEnumerator PerformCoinTossRoutine(string call)
        {
            isTossing = true;
            playerCall = call;
            tossResultText = $"FLIPPING... YOU CALLED {call}";
            float elapsed = 0f;
            while (elapsed < 1.3f)
            {
                elapsed += Time.deltaTime;
                coinFlipAngle += Time.deltaTime * 22f;
                yield return null;
            }
            isTossing = false;
            tossResolved = true;
            string outcome = Random.value < 0.5f ? "HEADS" : "TAILS";
            playerWonToss = (outcome == call);
            MatchConfig cfg = MatchConfig.Instance;
            cfg.HasCompletedToss = true;
            if (playerWonToss)
            {
                tossResultText = $"IT'S {outcome}! {cfg.PlayerTeam.teamName} WON THE TOSS!";
            }
            else
            {
                bool aiBats = Random.value < 0.5f;
                cfg.PlayerBatsFirst = !aiBats;
                tossResultText = $"IT'S {outcome}! {cfg.OpponentTeam.teamName} CHOSE TO {(aiBats ? "BAT" : "BOWL")} FIRST";
            }
        }

        private void LaunchMatch(bool playerBatsFirst)
        {
            MatchConfig cfg = MatchConfig.Instance;
            cfg.PlayerBatsFirst = playerBatsFirst;
            cfg.HasCompletedToss = true;
            SceneNavigation.LoadScene(SceneNavigation.SceneCricketMatch);
        }
    }
}
