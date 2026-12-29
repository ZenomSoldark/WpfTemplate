using ControlzEx.Theming;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Services.Dialogs;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using WpfTemplate.Service;

namespace WpfTemplate.ViewModels
{
    /// <summary>
    /// アプリケーション設定画面の状態と操作を管理します。
    /// </summary>
    public class SettingsViewModel : BindableBase, IDialogAware
    {
        #region Field
        private readonly ThemeManager _ThemeManager;
        private readonly ObservableCollection<AccentColorOption> _AccentColorOptions;
        private string _SelectedBaseColorScheme;
        private string _SelectedAccentColorScheme;
        private string _SelectedLanguage;
        private DelegateCommand _CloseCommand;
        #endregion

        #region Constructor
        /// <summary>
        /// 設定画面のViewModelを初期化します。
        /// </summary>
        public SettingsViewModel()
        {
            _ThemeManager = ThemeManager.Current;
            var themesByColorScheme = _ThemeManager.Themes.ToLookup(theme => theme.ColorScheme);
            _AccentColorOptions = new ObservableCollection<AccentColorOption>(
                _ThemeManager.ColorSchemes.Select(scheme => new AccentColorOption(
                    scheme, themesByColorScheme[scheme].FirstOrDefault()?.ShowcaseBrush)));
            _SelectedBaseColorScheme = WpfTemplate.Properties.Settings.Default.ThemeBaseColorScheme;
            _SelectedAccentColorScheme = WpfTemplate.Properties.Settings.Default.ThemeColorScheme;
            _SelectedLanguage = WpfTemplate.Properties.Settings.Default.Language == "en" ? "en" : "ja";

            var currentTheme = _ThemeManager.DetectTheme(Application.Current);
            if (!_ThemeManager.BaseColors.Contains(_SelectedBaseColorScheme))
            {
                _SelectedBaseColorScheme = currentTheme == null ? "Light" : currentTheme.BaseColorScheme;
            }

            if (!_ThemeManager.ColorSchemes.Contains(_SelectedAccentColorScheme))
            {
                _SelectedAccentColorScheme = currentTheme == null ? "Blue" : currentTheme.ColorScheme;
            }
        }
        #endregion

        #region Property
        /// <summary>
        /// ダイアログのタイトルを取得します。
        /// </summary>
        public string Title
        {
            get { return LocalizationManager.Instance["Settings_Title"]; }
        }

        /// <summary>
        /// 選択可能なアクセントカラーを取得します。
        /// </summary>
        public ObservableCollection<AccentColorOption> AccentColorOptions
        {
            get { return _AccentColorOptions; }
        }

        /// <summary>
        /// 選択中のベーステーマを取得または設定します。
        /// </summary>
        public string SelectedBaseColorScheme
        {
            get { return _SelectedBaseColorScheme; }
            set
            {
                if (SetProperty(ref _SelectedBaseColorScheme, value))
                {
                    ApplyTheme();
                }
            }
        }

        /// <summary>
        /// 選択中のアクセントカラーを取得または設定します。
        /// </summary>
        public string SelectedAccentColorScheme
        {
            get { return _SelectedAccentColorScheme; }
            set
            {
                if (SetProperty(ref _SelectedAccentColorScheme, value))
                {
                    ApplyTheme();
                }
            }
        }

        /// <summary>
        /// 選択中の表示言語を取得または設定します。
        /// </summary>
        public string SelectedLanguage
        {
            get { return _SelectedLanguage; }
            set
            {
                if (SetProperty(ref _SelectedLanguage, value))
                {
                    LocalizationManager.Instance.SetLanguage(value);
                    WpfTemplate.Properties.Settings.Default.Language = LocalizationManager.Instance.CurrentLanguage;
                    WpfTemplate.Properties.Settings.Default.Save();
                }
            }
        }
        #endregion

        #region Command
        /// <summary>
        /// 設定画面を閉じるコマンドを取得します。
        /// </summary>
        public DelegateCommand CloseCommand
        {
            get
            {
                if (_CloseCommand == null)
                {
                    _CloseCommand = new DelegateCommand(() =>
                    {
                        RequestClose?.Invoke(new DialogResult(ButtonResult.OK));
                    });
                }

                return _CloseCommand;
            }
        }
        #endregion

        #region Event
        /// <summary>
        /// Prismにダイアログを閉じるよう通知します。
        /// </summary>
        public event System.Action<IDialogResult> RequestClose;
        #endregion

        #region Method
        /// <summary>
        /// 選択されたテーマとアクセントカラーをアプリ全体に適用し、ユーザー設定に保存します。
        /// </summary>
        private void ApplyTheme()
        {
            if (!_ThemeManager.BaseColors.Contains(_SelectedBaseColorScheme)
                || !_ThemeManager.ColorSchemes.Contains(_SelectedAccentColorScheme))
            {
                return;
            }

            _ThemeManager.ChangeTheme(Application.Current, _SelectedBaseColorScheme, _SelectedAccentColorScheme);
            WpfTemplate.Properties.Settings.Default.ThemeBaseColorScheme = _SelectedBaseColorScheme;
            WpfTemplate.Properties.Settings.Default.ThemeColorScheme = _SelectedAccentColorScheme;
            WpfTemplate.Properties.Settings.Default.Save();
        }

        /// <summary>
        /// ダイアログを閉じられるか確認します。
        /// </summary>
        /// <returns>常に閉じられる場合はtrue。</returns>
        public bool CanCloseDialog()
        {
            return true;
        }

        /// <summary>
        /// ダイアログが閉じられたときに呼び出されます。
        /// </summary>
        public void OnDialogClosed()
        {
            LocalizationManager.Instance.PropertyChanged -= LocalizationManager_PropertyChanged;
        }

        /// <summary>
        /// ダイアログが開かれたときに呼び出されます。
        /// </summary>
        /// <param name="parameters">ダイアログに渡されたパラメーター。</param>
        public void OnDialogOpened(IDialogParameters parameters)
        {
            LocalizationManager.Instance.PropertyChanged += LocalizationManager_PropertyChanged;
        }

        /// <summary>
        /// 表示言語が変更されたときに設定画面の表示文字列を更新します。
        /// </summary>
        /// <param name="sender">イベントの送信元。</param>
        /// <param name="e">変更通知。</param>
        private void LocalizationManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "Item[]")
            {
                RaisePropertyChanged(nameof(Title));
                foreach (var accentColorOption in _AccentColorOptions)
                {
                    accentColorOption.RefreshDisplayName();
                }
            }
        }
        #endregion
    }

    /// <summary>
    /// アクセントカラーの内部名、表示名、色見本を保持します。
    /// </summary>
    public class AccentColorOption : BindableBase
    {
        #region Field
        private string _DisplayName;
        #endregion

        #region Constructor
        /// <summary>
        /// アクセントカラー項目を作成します。
        /// </summary>
        /// <param name="scheme">MahApps.Metroのアクセントカラー名。</param>
        /// <param name="previewBrush">色見本を描画するブラシ。</param>
        public AccentColorOption(string scheme, Brush previewBrush)
        {
            Scheme = scheme;
            PreviewBrush = previewBrush;
            _DisplayName = GetLocalizedDisplayName();
        }
        #endregion

        #region Property
        /// <summary>
        /// MahApps.Metroで使用するアクセントカラー名を取得します。
        /// </summary>
        public string Scheme { get; private set; }

        /// <summary>
        /// アクセントカラーの色見本を描画するブラシを取得します。
        /// </summary>
        public Brush PreviewBrush { get; }

        /// <summary>
        /// 現在の表示言語でのアクセントカラー名を取得します。
        /// </summary>
        public string DisplayName
        {
            get { return _DisplayName; }
        }
        #endregion

        #region Method
        /// <summary>
        /// 現在の表示言語に合わせて表示名を更新します。
        /// </summary>
        public void RefreshDisplayName()
        {
            SetProperty(ref _DisplayName, GetLocalizedDisplayName(), nameof(DisplayName));
        }

        /// <summary>
        /// リソースからアクセントカラーの表示名を取得します。
        /// </summary>
        /// <returns>リソースに定義された表示名。未定義の場合はアクセントカラー名。</returns>
        private string GetLocalizedDisplayName()
        {
            var key = "Accent_" + Scheme;
            var displayName = LocalizationManager.Instance[key];
            return displayName == key ? Scheme : displayName;
        }
        #endregion
    }
}
