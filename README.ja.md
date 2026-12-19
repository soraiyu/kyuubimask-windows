# KyuubiMask for Windows（プロトタイプ骨格）

[English README](README.md)

Windowsの通知内容をマスクします。来たことは分かりますが、送信者・
件名・本文は画面に出ません。
[Android版](https://github.com/soraiyu/KyuubiMask) と
[Linux版](https://github.com/soraiyu/kyuubimask-linux) の兄弟で、
同じコンセプトをWindowsの通知の仕組みに合わせたものです。
画面共有・発表時や、周りに人がいる場所での作業に。

完全オフライン。ネットワークアクセスなし、アカウントなし、
テレメトリなし。MIT。

> **現状: 骨格段階で、実機Windowsでの動作確認はまだです。**
> コンパイルと純ロジックのユニットテストは通っていますが、
> トースト検知・同意フロー・キャプチャ除外は未確認です。
> 確認が済むまで、実際の発表では頼らないでください。

## 仕組み（想定）

Windowsにはトーストを表示前に横取りするAPIがないため、3つを
組み合わせます。

1. **バナー抑制** — マスクONの間、既知アプリの「通知バナーを
   表示する」設定（レジストリの `ShowBanner`）をオフにします。
   通知センターには残り、音も鳴ります。消えるのはポップアップ
   バナーだけです。元の値は先にバックアップし、マスクOFF時や
   終了時に復元します。電源断に備えて `RunOnce` のレジストリ
   インポートも保険として仕込みます。もともとバナーオフの
   アプリには触りません。
2. **検知** — `UserNotificationListener` で着信トーストを
   見張ります。パッケージidentity（MSIX）と、設定 →
   プライバシーとセキュリティ → 通知 での同意が必要です。
3. **マスク表示** — 通知が来たら、小さなオーバーレイに
   「新しい通知」だけを表示します（アプリ名の表示は任意）。
   オーバーレイは画面キャプチャから除外される
   （`WDA_EXCLUDEFROMCAPTURE`）ため、共有画面を見ている人には
   マスク表示自体も映りません。見えるのは本人だけです。

既知の穴（仕様またはプラットフォーム都合）:

- 一度も通知したことのないアプリの**初回**通知は、バナーが
  1回出ることがあります。2回目からは抑制されます。
- 通知センター自体には元の文面が残ります。共有中に開くと
  全部見えます。
- Windowsトーストを使わず自前でポップアップを描くアプリは、
  検知も抑制もできません。

## 使い方（パッケージ化後）

タスクトレイに常駐します。

- **マスクモード** — マスクのON/OFF。起動時はON（フェイルセーフ）
- **Windows起動時に開始** — 自動起動のオン/オフ（MSIX StartupTask）
- **通知アクセスを許可…** — Windowsの同意フローを実行。
  初回起動時は案内ダイアログが一度だけ出ます
- **プライバシー設定を開く** — 同意が拒否されていた場合に開く
- **設定…** — マスク文言、アプリ名表示、critical素通し、
  表示時間。`%APPDATA%\KyuubiMask\settings.json` に保存

UIはWindowsの表示言語が日本語なら日本語、それ以外は英語です。

## ビルド

.NET 8 SDKが必要です。コアロジックとテストはどこでもビルド
でき、WinFormsアプリも `EnableWindowsTargeting`（プロジェクトに
設定済み）でLinuxからコンパイルできます。

```sh
dotnet test tests/KyuubiMask.Core.Tests
dotnet build src/KyuubiMask.Windows -c Release
dotnet publish src/KyuubiMask.Windows -c Release -r win-x64 --self-contained
```

実際に動かすにはパッケージidentityが必要です。`packaging/` に
MSIXマニフェスト案（Microsoft Store用フルMSIXと、GitHub配布用
sparse package）があります。Publisherはプレースホルダです。

CI（`.github/workflows/build.yml`）は `windows-latest` で
ビルドとテストを行い、artifactを2つ上げます。publish結果
（`KyuubiMask-win-x64`）と、サイドロード可能なテスト用MSIX
（`KyuubiMask-msix-test`）です。MSIXはCI内で生成する使い捨て
自己署名証明書で署名され、同梱されるのは公開証明書 `.cer`
のみで、秘密鍵はCIの外に出ません。実機Windowsで確認する
場合は、MSIX artifactをダウンロードして
[TESTING.ja.md](TESTING.ja.md) の手順で進めてください。

## 実機で確認が要ること

- identity付きインストール → 同意プロンプト →
  `NotificationChanged` が他アプリのトーストで実際に発火するか
- sparseマニフェストの `AppListEntry="none"` で同意一覧から
  消えてしまわないか
- Zoom / Teams / Meet / OBS の画面共有でキャプチャ除外が効くか
- `ShowBanner` 変更が即時反映か、サインアウトが要るか
- フルMSIX（runFullTrust）プロセスからレジストリを書けるか

## ライセンス

MIT
