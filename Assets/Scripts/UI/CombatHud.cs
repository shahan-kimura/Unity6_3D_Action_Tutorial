using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CombatHud : MonoBehaviour
{
    // InspectorでプレイヤーのStatusManagerと、Canvasのバー・数字を指定する。
    [SerializeField] private StatusManager player;
    [SerializeField] private Image playerHpFill;
    [SerializeField] private TMP_Text playerHpText;

    // LevelはLvの文字、Exp Fillは経験値バーの色が付く部分。
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private Image expFill;

    // ペイロードのStatusManagerと、任務欄のバー・数字を指定する。
    [SerializeField] private StatusManager payload;
    [SerializeField] private GameObject payloadGroup;
    [SerializeField] private Image payloadHpFill;
    [SerializeField] private TMP_Text payloadHpText;

    private void Update()
    {
        // シーンに割り当てたプレイヤーの情報を表示する。
        if (player == null) return;

        // プレイヤーのHPを左下の自分用ゲージに表示する。
        ShowHp(player, playerHpFill, playerHpText);

        // Lvを表示し、次のLvに必要な経験値のうち何割集まったかをバーに表示する。
        levelText.text = $"Lv.{player.Level:00}";
        if (player.ExpToNextLevel > 0)
        {
            expFill.fillAmount = (float)player.CurrentExp / player.ExpToNextLevel;
        }

        // ペイロードがシーンにあるときだけ任務欄を表示する。
        bool hasPayload = payload != null;
        payloadGroup.SetActive(hasPayload);
        if (hasPayload)
        {
            // 同じ表示手順で、護衛対象のHPを護衛用のバーに入れる。
            ShowHp(payload, payloadHpFill, payloadHpText);
        }
    }

    private void ShowHp(StatusManager target, Image fill, TMP_Text hpText)
    {
        // 表示したいキャラクターの現在HPと最大HPを取得する。
        float hp = target.CurrentHp;
        float maxHp = target.MaxHp;
        if (maxHp <= 0) return;

        // たとえば75 / 100なら、バーを75%塗って「75 / 100」と表示する。
        fill.fillAmount = hp / maxHp;
        hpText.text = $"{hp} / {maxHp}";
    }
}
