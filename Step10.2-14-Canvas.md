# Unity基礎II：Step10.2〜14（Canvas HUD版）

対象：`Assets/Scenes/SampleScene.unity`。Unity 6000.0.58f2。
地上の踏み込み・Proc、Step15以降のコードとレベルデザイン演習シーンは変更しない。

## Step10.2：撃破済みの敵への追撃を無視する
`StatusManager.Damage()` の先頭で `isDead` を確認する。死亡演出の待機中に攻撃が再度当たっても、HP・ダメージ数字・被弾通知を更新しない。
既存の `OnDead` の購読は維持し、撃破VFX・ドロップは1度ずつ起動する。Step10.3のターゲット解除、11.1のドロップは従来どおり。

## Step12.1：HPをCanvasに表示
1. `Canvas > Combat HUD > Player HP` の暗色Imageを土台にする。
2. 子の `Fill` に白一色のSpriteを設定し、TypeをFilled、Fill MethodをHorizontal、OriginをLeftにする。子の `Value` は白字のTextMeshProで、バーの中央に置く。
3. `CombatHud` の Player・Player Hp Fill・Player Hp Text に参照を指定する。現在HP÷最大HPを `fillAmount` に渡し、数字も更新する。最大値が0のときは空にする。
4. PlayerとPayloadの `StatusVisualizer` および子の `System_UI_VFX` のみを無効化。キャラクター本体の VFX と `VFXDamageFeedback` は残す（Step12.2/12.3の死亡・被弾演出に必要）。

## Step12.4：Lvと経験値を足す
HPバーの上にLvのTMPを置き、その右に細い経験値バーを置く。Playerの `CurrentExp / ExpToNextLevel` と `Level` を表示。被弾だけでなく経験値オーブ取得やLvアップ・全回復の変化も同じHUDで拾う。以前のリング・Lvビットは不要。

## Step13：護衛対象HPを接続
同じHP表示を `Escort Objective` にもう1組置く。対象の `StatusManager` を `CombatHud` の Payload に指定。まだ対象がない版は空欄にしてグループを非表示にする。
バーの直上の「ペイロードを防衛しろ」は、日本語フォントの追加が要らない透過Sprite。現行の進行判定・範囲VFX（Step13.3）は変更なし。

## Step14：確認する
- 敵を倒し、死亡中にもう一度当てても死亡イベント・被弾表示が増えない。追尾先が外れ、オーブのドロップ処理は一度。
- 被弾、オーブ取得、Lvアップで左下の数値とバーが一致する。プレイヤーのグリッチと死亡VFXが残る。
- 護衛範囲の出入りで移動・停止し、ペイロードのHPは自分のHPと独立して更新する。
- 護衛対象がゴールなら勝利、プレイヤーか護衛対象のHPが0なら敗北。リトライ後はゲージも初期状態に戻る。
- Gameビューで16:9と小さいウィンドウを確認。UIは左下のみ、枠・点滅なし。
