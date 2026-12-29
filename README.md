# WPF Template

Windows 向けの WPF デスクトップアプリを C# と .NET Framework 4.8.1 で作り始めるためのソースコードテンプレートです。Prism と Unity による MVVM 構成、MahApps.Metro によるウィンドウとテーマ、アプリケーション設定、日英の表示切り替え、共通ダイアログを用意しています。メイン画面の設定メニューの下にある空の領域に、用途に合わせた画面を追加できます。

## テンプレートに含まれる機能

| 機能 | 内容 |
| --- | --- |
| メインウィンドウ | MahApps.Metro の `MetroWindow` を使用します。ウィンドウ位置の保存と終了確認の例があります。 |
| アプリケーション設定 | **設定 → アプリケーション設定...** を選ぶと、メインウィンドウの中央に設定画面が開きます。ライト／ダークテーマ、アクセントカラー、表示言語を切り替えられます。アクセントカラーの一覧と選択欄には、円形の色見本と色名が並びます。選択内容はすぐに反映され、ユーザーごとに保存して次回起動時に読み込みます。初期値はライト、青、日本語です。 |
| 日本語・英語の表示切り替え | メイン画面のタイトル、設定メニュー、設定画面、終了確認の文言を `.resx` で管理します。表示言語の変更は対応する表示に再起動なしで反映されます。 |
| 共通ダイアログ | Prism のダイアログを MahApps.Metro のウィンドウで表示します。`MessageDialogService` にモーダルとモードレスの表示メソッドがあり、メイン画面の終了確認はその利用例です。 |
| ファイル選択用の依存関係 | Windows API Code Pack の Core と Shell を参照しています。読込・保存・フォルダー選択の画面を追加する際に、`CommonOpenFileDialog` や `CommonSaveFileDialog` を利用できます。 |

## 開発環境

| 項目 | 構成 |
| --- | --- |
| OS | .NET Framework 4.8.1 が動作する Windows（x64） |
| IDE | `.slnx` 対応の Visual Studio（例として Visual Studio 2026、Visual Studio 2022 17.14） |
| Visual Studio の構成 | 「.NET デスクトップ開発」ワークロードと .NET Framework 4.8.1 のターゲティングパック。後者は [Developer Pack](https://learn.microsoft.com/ja-jp/dotnet/framework/install/guide-for-developers) からも導入できます。 |
| 言語と UI | C# 7.3、WPF、.NET Framework 4.8.1 |
| MVVM と依存性注入 | Prism 8.1.97、Unity |
| UI ライブラリ | MahApps.Metro 2.4.11 |
| ファイル選択用ライブラリ | `WindowsAPICodePackCore` と `WindowsAPICodePackShell` 8.0.15.2 |
| NuGet パッケージ管理 | [`packages.config`](WpfTemplate/packages.config) |

## テンプレートからアプリを作る

### GitHub のテンプレートからリポジトリを作成する

1. [GitHub のリポジトリページ](https://github.com/ZenomSoldark/WpfTemplate)で **Use this template → Create a new repository** を選び、新しいリポジトリを作成します。この方法では、その時点の既定ブランチ `main` のファイルから新しい履歴で始められます。特定の版のソースが必要な場合は [Releases](https://github.com/ZenomSoldark/WpfTemplate/releases) から取得できます。
2. 作成したリポジトリをクローンして、Visual Studio で [`WpfTemplate.slnx`](WpfTemplate.slnx) を開きます。

### Visual Studio 2026 のプロジェクトテンプレートから作成する

1. [v2.0.1 のリリース](https://github.com/ZenomSoldark/WpfTemplate/releases/tag/v2.0.1)の **Assets** から [WpfTemplate-v2.0.1-VisualStudio-ProjectTemplate.zip](https://github.com/ZenomSoldark/WpfTemplate/releases/download/v2.0.1/WpfTemplate-v2.0.1-VisualStudio-ProjectTemplate.zip) をダウンロードします。
2. ZIP を展開せず、Visual Studio のユーザー プロジェクト テンプレート フォルダーにコピーします。Visual Studio 2026 の既定の場所は `ドキュメント\Visual Studio 18\Templates\ProjectTemplates` です。保存場所を変更している場合は、[Visual Studio のテンプレートの場所](https://learn.microsoft.com/ja-jp/visualstudio/ide/how-to-locate-and-organize-project-and-item-templates?view=visualstudio)を参照してください。
3. Visual Studio 2026 の **新しいプロジェクトの作成** で **WPF Template v2.0.1** を検索して選びます。一覧に表示されない場合は、Visual Studio を開き直してください。
4. プロジェクト名と保存先を指定し、**作成**を選びます。指定したプロジェクト名を基に、名前空間とアセンブリ名が設定されます。

### 作成したアプリを起動する

1. NuGet パッケージを復元します。自動で復元されない場合は、ソリューション エクスプローラーでソリューションを右クリックし、**NuGet パッケージの復元**を選びます。詳しくは [NuGet パッケージの復元](https://learn.microsoft.com/ja-jp/nuget/consume-packages/package-restore)を参照してください。
2. 構成を `Debug`、プラットフォームを `x64` にして、`F5` で起動します。メイン画面の **設定 → アプリケーション設定...** から、外観と表示言語を変更できます。英語表示では **Settings → Application Settings...** です。

## プロジェクト構成

| 場所 | 役割 |
| --- | --- |
| [`App.xaml`](WpfTemplate/App.xaml)、[`App.xaml.cs`](WpfTemplate/App.xaml.cs) | MahApps.Metro の共通リソースの読み込み、Prism の初期化、メイン画面とダイアログの構成、起動時のユーザー設定の適用。 |
| [`Views/`](WpfTemplate/Views) | メインウィンドウ、アプリケーション設定、ダイアログのレイアウト。 |
| [`ViewModels/`](WpfTemplate/ViewModels) | 画面の状態とコマンド。設定画面の処理は `SettingsViewModel`、メニューと終了確認は `MainWindowViewModel` にあります。 |
| [`Service/`](WpfTemplate/Service) | ダイアログ表示とローカライズなど、画面間で共有する処理。 |
| [`Properties/`](WpfTemplate/Properties) | 日本語・英語の文字列リソース、ユーザー設定、アセンブリの情報。 |
| [`AGENTS.md`](AGENTS.md) | MVVM、XAML、依存関係、ビルドなどに関する開発規約。 |

## 自分のアプリに合わせて変更する

- **アプリ名**は、[`Resources.resx`](WpfTemplate/Properties/Resources.resx) と [`Resources.en.resx`](WpfTemplate/Properties/Resources.en.resx) の `App_Title` を編集します。実行ファイル名や名前空間も変更する場合は、プロジェクトのアセンブリ名、既定の名前空間、XAML の `x:Class` などの参照も合わせて更新します。
- **画面の追加**は、[`MainWindow.xaml`](WpfTemplate/Views/MainWindow.xaml) のメニュー下にある `Grid` から始められます。画面の状態や操作は ViewModel に置き、XAML からバインドします。追加したダイアログは、既存の設定画面と同様に `App.xaml.cs` の `RegisterTypes` で登録できます。
- **表示文言の追加**は、両方の `.resx` に同じキーを追加します。XAML では `SettingsView.xaml` などで使っている `{loc:Loc リソースキー}` を、C# から文字列を取得する場合は `LocalizationManager.Instance["リソースキー"]` を参照してください。
- **ユーザー設定の追加**は、[`Settings.settings`](WpfTemplate/Properties/Settings.settings) に初期値を定義し、[`SettingsView.xaml`](WpfTemplate/Views/SettingsView.xaml) と [`SettingsViewModel.cs`](WpfTemplate/ViewModels/SettingsViewModel.cs) に表示や保存処理を追加します。起動時に適用する設定は `App.xaml.cs` の処理を参考にできます。
