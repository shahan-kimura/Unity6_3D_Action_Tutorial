using UnityEngine;

// 「ダメージの発生源」として、攻撃の威力を計算するクラス
public class DamageSource : MonoBehaviour
{
    // 持ち主のStatusManagerを保持する変数
    private StatusManager ownerStatus;

    [Header("Attack Specs")]
    [SerializeField] private float damageMultiplier = 1.0f;

    void Start()
    {
        if (ownerStatus == null)
        {
            ownerStatus = GetComponentInParent<StatusManager>();
        }
    }

    // 外部から動的に持ち主をセットする場合のメソッド
    public void Initialize(StatusManager owner)
    {
        this.ownerStatus = owner;
    }

    // 💡 メソッドで持ち主の現在攻撃力からダメージを計算する
    // 基礎攻撃力に攻撃ごとの倍率を掛ける
    public int CalculateDamage()
    {
        // 持ち主がいない場合の安全策
        if (ownerStatus == null) return 0;

        // 💡 1. 持ち主から「今の攻撃力」をもらう
        // ここでアクセスしている CurrentAttack は、
        // StatusManagerで「変数の値を返す」ように修正されたプロパティです。
        int baseAttack = ownerStatus.CurrentAttack;

        // 倍率を掛けた結果を整数に直して返す
        return Mathf.RoundToInt(baseAttack * damageMultiplier);
    }
}