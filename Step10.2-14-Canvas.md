# Unity基礎II：Step10.2〜14 教材の順番

このブランチはStep14終了時点です。授業で最初から作るときは、次の表の「開始地点」を開いてください。途中に戻る場合も、別の古いブランチへ戻る必要はありません。

## 履歴と確認地点

| 順番 | この時点でできること |
|---|---|
| [開始地点：Step10.1完了](https://github.com/shahan-kimura/Unity6_3D_Action_Tutorial/commit/4bfb31df6aea1e9c63786945eb10702193a096a5) | 撃破演出を足す直前。 |
| [Step10.2](https://github.com/shahan-kimura/Unity6_3D_Action_Tutorial/commit/4c5d0b1ff5922e047e78d34b7a6ec4f6da25b72a) | 死亡した敵の判定を止め、粒子で消す |
| [Step10.3](https://github.com/shahan-kimura/Unity6_3D_Action_Tutorial/commit/a94f6cea5f6cb7ed74b2d8ddf44d2e62e05faffa) | 撃破済みの敵を追尾対象から外す |
| [Step10.4](https://github.com/shahan-kimura/Unity6_3D_Action_Tutorial/commit/e9322fb4fe5a6f6f4180e5430a4651165f579c89) | 任意：ダメージ数字のフォントと発光 |
| [Step11.1](https://github.com/shahan-kimura/Unity6_3D_Action_Tutorial/commit/a4301e6f911871315191b2160113b53598f9c2bd) | 撃破イベントから経験値オーブを落とす |
| [Step12.1](https://github.com/shahan-kimura/Unity6_3D_Action_Tutorial/commit/85c6fc6fc39cc5df574ae63b44d3018c93631bf1) | CanvasでプレイヤーHPを表示 |
| [Step12.2](https://github.com/shahan-kimura/Unity6_3D_Action_Tutorial/commit/ae9c09fc674c360a69d6fa5245882f856fd7e6a7) | プレイヤーの死亡処理と崩壊VFX |
| [Step12.3](https://github.com/shahan-kimura/Unity6_3D_Action_Tutorial/commit/89e73c4590fc37004f5e8eb3630f215bb3498b26) | プレイヤー被弾VFX |
| [Step12.4](https://github.com/shahan-kimura/Unity6_3D_Action_Tutorial/commit/4e36ee8d0bf41bc7a72a36046afdb5363f872d8f) | CanvasにLvと経験値を追加 |
| [Step13.1](https://github.com/shahan-kimura/Unity6_3D_Action_Tutorial/commit/638eebf3b45ab0d3a7daab87392cedf909d4d18a) | 被弾イベントに攻撃者情報を渡す |
| [Step13.2](https://github.com/shahan-kimura/Unity6_3D_Action_Tutorial/commit/eef738d6efc0db269119f1f448d891076668ee73) | 敵の標的をまとめ、護衛対象を配置 |
| [Step13.3](https://github.com/shahan-kimura/Unity6_3D_Action_Tutorial/commit/7ac8f14ac9ba0642502857b8071d5bb57a3834e7) | 護衛対象を移動させ、HUDにHPを接続 |
| [Step13.4](https://github.com/shahan-kimura/Unity6_3D_Action_Tutorial/commit/6ca5731a8f9a5c1bca00f1e773b204fe7185beda) | 進行を開始する範囲を足元のVFXで表示 |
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
3. `CombatHud` の Player・Player Hp Fill・Player Hp Text に参照を指定する。Updateで、現在HP÷最大HPを `fillAmount` に渡し、数字も更新する。最大HPが0なら割り算しない。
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
