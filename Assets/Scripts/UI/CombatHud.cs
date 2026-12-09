using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Step12: ステータスを読むだけ。ダメージや経験値の処理は StatusManager が担当する。
public sealed class CombatHud : MonoBehaviour
{
    [Header("Step12.1: プレイヤーのHP")]
    [SerializeField] private StatusManager player;
    [SerializeField] private Image playerHpFill;
    [SerializeField] private TMP_Text playerHpText;

    [Header("Step12.4: レベルと経験値")]
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private Image expFill;

    [Header("Step13: 護衛対象（未配置なら空欄）")]
    [SerializeField] private StatusManager payload;
    [SerializeField] private GameObject payloadGroup;
    [SerializeField] private Image payloadHpFill;
    [SerializeField] private TMP_Text payloadHpText;

    private void LateUpdate()
    {
        bool showPayload = payload != null;
        if (payloadGroup != null && payloadGroup.activeSelf != showPayload)
            payloadGroup.SetActive(showPayload);

        if (showPayload)
            ShowHp(payload, payloadHpFill, payloadHpText);
        if (player == null)
            return;

        ShowHp(player, playerHpFill, playerHpText);
        if (expFill != null)
            expFill.fillAmount = Ratio(player.CurrentExp, player.ExpToNextLevel);
        if (levelText != null)
            levelText.SetText("Lv.{0:00}", player.Level);
    }

    private static void ShowHp(StatusManager status, Image fill, TMP_Text text)
    {
        float maximum = Mathf.Max(0, status.MaxHp);
        float current = Mathf.Clamp(status.CurrentHp, 0, maximum);
        if (fill != null)
            fill.fillAmount = Ratio(current, maximum);
        if (text != null)
            text.SetText("{0:0} / {1:0}", current, maximum);
    }

    private static float Ratio(float current, float maximum)
    {
        return maximum > 0 ? Mathf.Clamp01(current / maximum) : 0;
    }
}
