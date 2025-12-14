using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CombatHud : MonoBehaviour
{
    // InspectorでプレイヤーのStatusManagerと、Canvasのバー・数字を指定する。
    [SerializeField] private StatusManager player;
    [SerializeField] private Image playerHpFill;
    [SerializeField] private TMP_Text playerHpText;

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
    }
}
