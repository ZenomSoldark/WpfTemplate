using System;
using System.Windows.Data;
using System.Windows.Markup;

namespace WpfTemplate.Service
{
    /// <summary>
    /// リソース文字列への更新可能なBinding式を作成します。
    /// </summary>
    [MarkupExtensionReturnType(typeof(Binding))]
    public class LocExtension : MarkupExtension
    {
        #region Constructor
        /// <summary>
        /// ローカライズ用拡張を初期化します。
        /// </summary>
        public LocExtension()
        {
        }

        /// <summary>
        /// リソースキーを指定してローカライズ用拡張を初期化します。
        /// </summary>
        /// <param name="key">リソースキー。</param>
        public LocExtension(string key)
        {
            Key = key;
        }
        #endregion

        #region Property
        /// <summary>
        /// 表示するリソースのキーを取得または設定します。
        /// </summary>
        [ConstructorArgument("key")]
        public string Key { get; set; }
        #endregion

        #region Method
        /// <summary>
        /// 現在言語に追従するBinding式を返します。
        /// </summary>
        /// <param name="serviceProvider">XAMLサービスプロバイダー。</param>
        /// <returns>リソース文字列を表示するBinding式。</returns>
        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            var binding = new Binding("[" + Key + "]")
            {
                Source = LocalizationManager.Instance,
                Mode = BindingMode.OneWay,
            };

            return binding.ProvideValue(serviceProvider);
        }
        #endregion
    }
}
