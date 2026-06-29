using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// 死亡结算面板 — 显示分数/金币/碎片 + 看广告翻倍。
/// 挂在 GameOverPanel 上。
/// </summary>
public class SettlementPanel : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText;       // "倒下了…"
    [SerializeField] private TMP_Text scoreText;       // 本次分数
    [SerializeField] private TMP_Text highScoreText;   // 最高分
    [SerializeField] private TMP_Text waveText;        // 存活波次
    [SerializeField] private TMP_Text goldText;        // 金币
    [SerializeField] private TMP_Text fragmentText;    // 碎片
    [SerializeField] private Button restartButton;
    [SerializeField] private Button homeButton;
    [SerializeField] private Button doubleButton;  // "看广告翻倍"
    [Header("可选：标题装饰图标")]
    [SerializeField] private Image titleIcon;       // 可选装饰

    // 暂存，翻倍用
    private int displayGold;
    private int displayFragment;
    private int displayWave;
    private int displayScore;
    private int displayHighScore;
    private bool alreadyDoubled;

    void Start()
    {
        if (restartButton != null)
            restartButton.onClick.AddListener(Restart);
        if (homeButton != null)
            homeButton.onClick.AddListener(GoHome);
        if (doubleButton != null)
            doubleButton.onClick.AddListener(OnDoubleClicked);
    }

    /// <summary>PlayerController.FinalSettlement() 调用这里</summary>
    public void Show(int score, int highScore, int wave, int gold, int fragment)
    {
        displayScore     = score;
        displayHighScore = highScore;
        displayWave      = wave;
        displayGold      = gold;
        displayFragment  = fragment;
        alreadyDoubled   = false;

        if (doubleButton != null)
            doubleButton.gameObject.SetActive(true);

        gameObject.SetActive(true);
        RefreshDisplay();
    }

    void RefreshDisplay()
    {
        if (titleText != null)
            titleText.text = displayWave < 5  ? "Beaten at the door..."
                           : displayWave < 15 ? "Not bad. Not enough."
                           : displayWave < 30 ? "The block knows your name."
                           :                    "She just shrugged.";

        if (scoreText != null)
            scoreText.text = "Score  " + displayScore;

        if (highScoreText != null)
            highScoreText.text = displayScore >= displayHighScore
                ? "<color=#FFD700>NEW BEST! " + displayHighScore + "</color>"
                : "Best  " + displayHighScore;

        if (waveText != null)
            waveText.text = "Survived  " + displayWave + " waves";

        if (goldText != null)
            goldText.text = alreadyDoubled
                ? "<color=#FFD700>Gold  +" + displayGold + "  x2!</color>"
                : "Gold  +" + displayGold;

        if (fragmentText != null)
            fragmentText.text = alreadyDoubled
                ? "<color=#00D4FF>Shards  +" + displayFragment + "  x2!</color>"
                : "Shards  +" + displayFragment;
    }

    void OnDoubleClicked()
    {
        if (alreadyDoubled) return;

        AdManager.ShowRewardedAd(success =>
        {
            if (!success) return;

            alreadyDoubled = true;

            int savedGold = PlayerPrefs.GetInt("Gold", 0);
            int savedFragment = PlayerPrefs.GetInt("Fragment", 0);
            PlayerPrefs.SetInt("Gold", savedGold + displayGold);
            PlayerPrefs.SetInt("Fragment", savedFragment + displayFragment);

            displayGold     *= 2;
            displayFragment *= 2;

            if (doubleButton != null)
                doubleButton.gameObject.SetActive(false);

            RefreshDisplay();
        });
    }

    void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("ShotGame");
    }

    void GoHome()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("home");
    }

    public void GoToMain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
