using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVVM_FuelTracker.ViewModels
{
    public abstract partial class ViewModelBase : ObservableObject
    {
        public abstract string Title { get; }
    }
}
