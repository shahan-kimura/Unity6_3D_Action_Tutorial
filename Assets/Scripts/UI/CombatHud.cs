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

    private void Update()
    {
        // シーンに割り当てたプレイヤーの情報を表示する。
        if (player == null) return;

        // プレイヤーの現在HPと最大HPを取得する。
        float hp = player.CurrentHp;
        float maxHp = player.MaxHp;
        if (maxHp <= 0) return;

        // HPが75 / 100なら、バーの75%に色を付ける。
        playerHpFill.fillAmount = hp / maxHp;

        // バーの上に「75 / 100」のように表示する。
        playerHpText.text = $"{hp} / {maxHp}";

        // Lvを表示し、次のLvに必要な経験値のうち何割集まったかをバーに表示する。
        levelText.text = $"Lv.{player.Level:00}";
        if (player.ExpToNextLevel > 0)
        {
            expFill.fillAmount = (float)player.CurrentExp / player.ExpToNextLevel;
        }
    }
}
