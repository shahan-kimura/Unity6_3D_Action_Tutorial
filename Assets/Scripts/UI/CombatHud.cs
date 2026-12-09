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

    private void LateUpdate()
    {
        if (player == null)
            return;

        ShowHp(player, playerHpFill, playerHpText);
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
