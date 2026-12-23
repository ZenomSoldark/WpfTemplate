using System.Windows;

namespace WpfTemplate.Service
{
    /// <summary>
    /// ウィンドウのタイトルをBindingで動的に設定するための添付プロパティを提供します。
    /// </summary>
    public static class WindowTitleHelper
    {
        /// <summary>
        /// ウィンドウのローカライズされたタイトルを取得または設定します。
        /// </summary>
        public static readonly DependencyProperty LocalizedTitleProperty =
            DependencyProperty.RegisterAttached(
                "LocalizedTitle",
                typeof(string),
                typeof(WindowTitleHelper),
                new PropertyMetadata(null, OnLocalizedTitleChanged));

        /// <summary>
        /// LocalizedTitleプロパティの値を取得します。
        /// </summary>
        /// <param name="obj">対象のDependencyObject。</param>
        /// <returns>ローカライズされたタイトル。</returns>
        public static string GetLocalizedTitle(DependencyObject obj)
        {
            return (string)obj.GetValue(LocalizedTitleProperty);
        }

        /// <summary>
        /// LocalizedTitleプロパティの値を設定します。
        /// </summary>
        /// <param name="obj">対象のDependencyObject。</param>
        /// <param name="value">ローカライズされたタイトル。</param>
        public static void SetLocalizedTitle(DependencyObject obj, string value)
        {
            obj.SetValue(LocalizedTitleProperty, value);
        }

        /// <summary>
        /// LocalizedTitleプロパティが変更されたときに実行されます。
        /// </summary>
        private static void OnLocalizedTitleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Window window && e.NewValue is string title)
            {
                window.Title = title;
            }
        }
    }
}
