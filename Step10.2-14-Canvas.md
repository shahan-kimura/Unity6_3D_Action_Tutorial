# Unity基礎II：Step10.2〜14 教材の順番

このブランチはStep14終了時点です。授業で最初から作るときは、次の表の「開始地点」を開いてください。途中に戻る場合も、別の古いブランチへ戻る必要はありません。

## 履歴と確認地点

| 順番 | この時点でできること |
|---|---|
| [開始地点：Step10.1完了](https://github.com/shahan-kimura/Unity6_3D_Action_Tutorial/commit/4bfb31df6aea1e9c63786945eb10702193a096a5) | 撃破演出を足す直前。 |
| [Step10.2](https://github.com/shahan-kimura/Unity6_3D_Action_Tutorial/commit/d565dc86d30362f7d44569b24a96720cd42cdde7) | 死亡した敵の判定を止め、粒子で消す |
| [Step10.3](https://github.com/shahan-kimura/Unity6_3D_Action_Tutorial/commit/09c4ea8c9ee71f7785114e4ee411f25d8ffe6418) | 撃破済みの敵を追尾対象から外す |
| [Step10.4](https://github.com/shahan-kimura/Unity6_3D_Action_Tutorial/commit/598165e5452711cd5d6ec7baaffbd0f4f335f37a) | 任意：ダメージ数字のフォントと発光 |
| [Step11.1](https://github.com/shahan-kimura/Unity6_3D_Action_Tutorial/commit/029c9c46aa7029274e64949727c08672d5afd6de) | 撃破イベントから経験値オーブを落とす |
| [Step12.1](https://github.com/shahan-kimura/Unity6_3D_Action_Tutorial/commit/1b7707194c0099888873c7c4e5622caad6e6332f) | CanvasでプレイヤーHPを表示 |
| [Step12.2](https://github.com/shahan-kimura/Unity6_3D_Action_Tutorial/commit/df75c9c94b8d35b0b901614fad4a8480dd4a4acd) | プレイヤーの死亡処理と崩壊VFX |
| [Step12.3](https://github.com/shahan-kimura/Unity6_3D_Action_Tutorial/commit/05a4358bd4d128814f6fbdc785221e24cfc93db0) | プレイヤー被弾VFX |
| [Step12.4](https://github.com/shahan-kimura/Unity6_3D_Action_Tutorial/commit/83a25c9a91a4583b3a7a724a1b893cca9ab498b6) | CanvasにLvと経験値を追加 |
| [Step13.1](https://github.com/shahan-kimura/Unity6_3D_Action_Tutorial/commit/43efabb44bcca49d280475ceedbcfe33f6616ca0) | 被弾イベントに攻撃者情報を渡す |
| [Step13.2](https://github.com/shahan-kimura/Unity6_3D_Action_Tutorial/commit/bf791e4609291987d0b91f1ea537ab2b27d40a58) | 敵の標的をまとめ、護衛対象を配置 |
| [Step13.3](https://github.com/shahan-kimura/Unity6_3D_Action_Tutorial/commit/21561e6bd70aaeb2117a18f3730d5c9071a7c4a1) | 護衛対象を移動させ、HUDにHPを接続 |
| [Step13.4](https://github.com/shahan-kimura/Unity6_3D_Action_Tutorial/commit/b09b90211214da7652afa6c6b7033bac91a425fc) | 進行を開始する範囲を足元のVFXで表示 |
| Step14（このブランチの先端） | 勝利・敗北・リトライ。 |

10.2〜10.3は一つの「撃破」章です。10.4は装飾だけなので省略可。次に11.1へ進むと、撃破イベントに経験値ドロップが加わります。

GitHub Desktopなら、まず Current Branch からこのブランチを選び、History で対象のコミットを右クリックして **Create Branch from Commit**。開始地点用の自分の練習ブランチを作ります。配布済みの履歴をリセット・マージする必要はありません。各Stepの完成状態だけを開く場合も、同じ手順で対象コミットから別の練習ブランチを作れます。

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

## Step13.3：護衛対象HPを接続
同じHP表示を `Escort Objective` にもう1組置く。対象の `StatusManager` を `CombatHud` の Payload に指定。まだ対象がない版は空欄にしてグループを非表示にする。
バーの直上の「ペイロードを防衛しろ」は、日本語フォントの追加が要らない透過Sprite。現行の進行判定・範囲VFX（Step13.3）は変更なし。

## Step14：確認する
- 敵を倒し、死亡中にもう一度当てても死亡イベント・被弾表示が増えない。追尾先が外れ、オーブのドロップ処理は一度。
- 被弾、オーブ取得、Lvアップで左下の数値とバーが一致する。プレイヤーのグリッチと死亡VFXが残る。
- 護衛範囲の出入りで移動・停止し、ペイロードのHPは自分のHPと独立して更新する。
- 護衛対象がゴールなら勝利、プレイヤーか護衛対象のHPが0なら敗北。リトライ後はゲージも初期状態に戻る。
- Gameビューで16:9と小さいウィンドウを確認。UIは左下のみ、枠・点滅なし。
