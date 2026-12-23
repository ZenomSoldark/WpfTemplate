using System;
using System.ComponentModel;
using System.Globalization;
using System.Threading;

namespace WpfTemplate.Service
{
    /// <summary>
    /// アプリケーションの表示言語とリソース文字列を管理します。
    /// </summary>
    public sealed class LocalizationManager : INotifyPropertyChanged
    {
        #region Field
        private static readonly CultureInfo JapaneseCulture = CultureInfo.GetCultureInfo("ja");
        private static readonly CultureInfo EnglishCulture = CultureInfo.GetCultureInfo("en");
        private CultureInfo _CurrentCulture = JapaneseCulture;
        #endregion

        #region Property
        /// <summary>
        /// ローカライズ文字列のバインディング更新を通知します。
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// アプリケーションで選択中の言語コードを取得します。
        /// </summary>
        public string CurrentLanguage
        {
            get { return _CurrentCulture.TwoLetterISOLanguageName; }
        }

        /// <summary>
        /// 指定されたキーの現在言語の文字列を取得します。
        /// </summary>
        /// <param name="resourceKey">リソースキー。</param>
        /// <returns>現在言語の文字列。未定義の場合はキー。</returns>
        public string this[string resourceKey]
        {
            get { return GetString(resourceKey); }
        }

        /// <summary>
        /// このアプリケーションで共有するローカライズ管理インスタンスを取得します。
        /// </summary>
        public static LocalizationManager Instance { get; } = new LocalizationManager();
        #endregion

        #region Constructor
        /// <summary>
        /// ローカライズ管理を初期化します。
        /// </summary>
        private LocalizationManager()
        {
        }
        #endregion

        #region Method
        /// <summary>
        /// 現在の表示言語に対応するリソース文字列を取得します。
        /// </summary>
        /// <param name="resourceKey">リソースキー。</param>
        /// <returns>リソース文字列。未定義の場合はキー。</returns>
        public string GetString(string resourceKey)
        {
            return Properties.Resources.ResourceManager.GetString(resourceKey, _CurrentCulture) ?? resourceKey;
        }

        /// <summary>
        /// アプリケーションの表示言語を切り替え、リソースバインディングへ通知します。
        /// </summary>
        /// <param name="languageCode">日本語の"ja"または英語の"en"。</param>
        public void SetLanguage(string languageCode)
        {
            var culture = string.Equals(languageCode, "en", StringComparison.OrdinalIgnoreCase)
                ? EnglishCulture
                : JapaneseCulture;

            Thread.CurrentThread.CurrentUICulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;

            if (_CurrentCulture.Equals(culture))
            {
                return;
            }

            _CurrentCulture = culture;

            OnPropertyChanged("Item[]");
            OnPropertyChanged(nameof(CurrentLanguage));
        }

        /// <summary>
        /// 指定されたプロパティの変更を通知します。
        /// </summary>
        /// <param name="propertyName">変更されたプロパティ名。</param>
        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion
    }
}
