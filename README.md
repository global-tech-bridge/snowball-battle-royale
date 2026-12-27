# Snowball Battle Royale

雪原を舞台にした 100 人バトルロイヤル FPS（Unity 6 / URP）。
プレイヤーは雪玉を投げ、雪を掘り、雪壁を築きながら、寒さによる「悴み（Cold）」と戦って最後の 1 人を目指す。

## Quick Start

### 必要環境

| 項目 | バージョン |
| --- | --- |
| Unity | `6000.3.27f2`（`ProjectSettings/ProjectVersion.txt` と一致させること。6000.3.5f2 より前の 6.3 は Package Manager が正規パッケージを「署名が無効」と誤表示する既知の不具合あり） |
| Git LFS | 必須（バイナリアセットは LFS 管理） |
| IDE | Rider / Visual Studio / VS Code（`.editorconfig` 準拠） |

### セットアップ手順

1. Git LFS を初期化してクローンする

   ```bash
   git lfs install
   git clone https://github.com/global-tech-bridge/snowball-battle-royale.git
   cd snowball-battle-royale
   ```

2. Unity Hub に Unity `6000.3.27f2` をインストールする（Hub の「インストール」→「エディターをインストール」）。
3. Unity Hub の「プロジェクトを追加」から、クローンしたフォルダを選択して開く。
   初回起動時にパッケージ解決とインポートが走るため数分かかる。
4. `Assets/_Project/Scenes/00_Boot.unity` を開き、Play を押す。
   `Bootstrap` が Persistent シーンをアディティブロードし、Console に起動ログが出れば成功。

### 動かしてみる

`Assets/_Project/Scenes/Sandbox_Player.unity` を開いて Play すると、プレイヤーを操作できる。

| 操作 | キー |
| --- | --- |
| 移動 | W / A / S / D |
| ダッシュ | Shift（長押し） |
| しゃがみ | C（トグル） |
| 伏せ | Z（トグル） |
| 視点 | マウス |
| 掘る | 右クリック（長押しで連続）。掘った雪は雪玉になる |
| 雪玉を投げる | 左クリック |
| 雪壁を建てる | Q（雪玉 3 個） |
| 小屋を調べる（アイテムを取る） | E |
| アイテムのスロットを選ぶ | 1〜8 |
| 選んだアイテムを使う（装備の ON / OFF・焚き火） | F |
| アイテム名の言語（日本語 / 英語） | L |

左上に HP / スタミナ / 悴みの仮バーが出る（Phase 10 で正式な HUD に置き換え）。
寒い場所に留まると悴みが溜まり、25% で動きが鈍り、85% を超えると体力が減る。焚き火の 8m 以内に入ると回復する。

`Assets/_Project/Scenes/Sandbox_World.unity` では 700m 四方のマップがシードから生成され、
スポーン地点に配置される。足元の地面を右クリックで掘ると塹壕が作れる。
マップの俯瞰図は `Tools > Snowball > Capture World Preview` で `Logs/WorldPreview/` に出力できる。

`Assets/_Project/Scenes/Sandbox_Combat.unity` では、的用 Bot（8m / 15m / 22m・アーマー付き / 35m）に
雪玉を当てたり、雪壁を建てたりできる。
マウス感度は `Assets/_Project/Configs/Player/PlayerLookSettingsSO.asset` で調整でき、
Play Mode 中の変更も即反映される。

`Assets/_Project/Scenes/Sandbox_Items.unity` では、緑のビーコンが立つ 3 棟の小屋に全アイテムが置いてある。
E で拾い、1〜8 で選んで F で装備すると、速度・被ダメージ（訓練用の的が 3 秒ごとに投げてくる）・悴み・
掘れる深さ・雪玉の数・懐中電灯の明かりの違いを試せる。ライターと木材を持って F を押すと焚き火を置ける。

### テスト実行

Unity Editor 上： `Window > General > Test Runner` → `EditMode` タブ → `Run All`

CI / コマンドラインから：

```bash
./Tools/run-tests.sh
```

## プロジェクト構成

```
Assets/_Project/
├── Art/        モデル・テクスチャ・マテリアル
├── Audio/      SFX・BGM
├── Configs/    ScriptableObject 設定アセット
├── Prefabs/    プレハブ
├── Scenes/     シーン（00_Boot / 01_Persistent / Sandbox_*）
├── Scripts/    C# スクリプト（asmdef 単位で分割）
├── Shaders/    シェーダー
├── Tests/      EditMode / PlayMode テスト
└── UI/         UI Toolkit / uGUI アセット
```

詳細は [docs/project-structure.md](docs/project-structure.md) を参照。

## ドキュメント

| ドキュメント | 内容 |
| --- | --- |
| [docs/roadmap.md](docs/roadmap.md) | Phase 1〜12 の開発ロードマップ |
| [docs/architecture.md](docs/architecture.md) | アセンブリ構成・依存方向・設計方針 |
| [docs/project-structure.md](docs/project-structure.md) | フォルダ規約・命名規則 |
| [docs/gameplay-systems.md](docs/gameplay-systems.md) | 各システムの仕様（移動・スタミナ・視点 ほか） |
| [docs/unity-mcp.md](docs/unity-mcp.md) | Unity MCP（AI エージェント連携）セットアップ |

## 開発フロー

- ブランチ： `develop` から `feature/<phase>-<内容>` を切る
- Issue 単位で PR を作成し、`Closes #<issue番号>` を記載する
- テスト（EditMode）が緑であることを PR の前提とする

## ライセンス

社内プロジェクト（非公開）。
