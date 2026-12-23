using Prism.Mvvm;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfTemplate.Service;
using Prism.Services.Dialogs;

namespace WpfTemplate.ViewModels
{
    /// <summary>
    /// MainWindowのViewModel
    /// </summary>
    public class MainWindowViewModel : BindableBase
    {
        #region Field
        private readonly IDialogService _DialogService;
        #endregion

        #region Constructor
        /// <summary>
        /// メイン画面のViewModelを初期化します。
        /// </summary>
        /// <param name="dialogService">ダイアログを表示するサービス。</param>
        public MainWindowViewModel(IDialogService dialogService)
        {
            _DialogService = dialogService;
        }
        #endregion

        #region Command

        #region OpenSettingsCommand
        private DelegateCommand _OpenSettingsCommand;
        /// <summary>
        /// アプリケーション設定画面を開くコマンドを取得します。
        /// </summary>
        public DelegateCommand OpenSettingsCommand
        {
            get
            {
                if (_OpenSettingsCommand == null)
                {
                    _OpenSettingsCommand = new DelegateCommand(() =>
                    {
                        _DialogService.ShowDialog(nameof(Views.SettingsView), null, null);
                    });
                }

                return _OpenSettingsCommand;
            }
        }
        #endregion

        #region ConfirmCloseCommand
        private DelegateCommand<System.ComponentModel.CancelEventArgs> _ConfirmCloseCommand;
        public DelegateCommand<System.ComponentModel.CancelEventArgs> ConfirmCloseCommand
        {
            get
            {
                if(_ConfirmCloseCommand == null)
                {
                    _ConfirmCloseCommand = new DelegateCommand<System.ComponentModel.CancelEventArgs>((e) => 
                    {
                        var title = LocalizationManager.Instance["Exit_Title"];
                        var msg = LocalizationManager.Instance["Exit_Message"];
                        MessageDialogService.Instance.ShowModal(title, msg, System.Windows.MessageBoxButton.YesNo, (res) =>
                        {
                            if(res.Result != ButtonResult.Yes)
                            {
                                e.Cancel = true;
                            }
                        });
                    });
                }
                return _ConfirmCloseCommand;
            }
        }
        #endregion

        #endregion
    }
}
