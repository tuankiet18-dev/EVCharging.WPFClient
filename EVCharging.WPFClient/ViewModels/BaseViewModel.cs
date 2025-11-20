using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace EVCharging.WPFClient.ViewModels
{
    // Dùng 'partial' và kế thừa 'ObservableObject'
    public partial class BaseViewModel : ObservableObject
    {
        // 'IsBusy' sẽ được định nghĩa ở đây
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsNotBusy))]
        private bool _isBusy;

        public bool IsNotBusy => !IsBusy;
    }
}
