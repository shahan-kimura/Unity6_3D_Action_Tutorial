using UnityEngine;
using TMPro; // 💡 TextMeshProを使うために必要

public class DamagePopup : MonoBehaviour
{
    // TextMeshProコンポーネントへの参照
    [SerializeField] private TextMeshPro textMesh;

    // 💡 生成時に呼ばれる初期化メソッド
    public void Setup(int damageAmount)
    {
        // 数値をテキストに反映
        textMesh.text = damageAmount.ToString();

    }

}