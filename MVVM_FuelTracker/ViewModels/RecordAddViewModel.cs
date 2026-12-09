using MVVM_FuelTracker.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVVM_FuelTracker.ViewModels
{
    public partial class RecordAddViewModel : RecordEditViewModelBase
    {
        public override string Title => "Новая заправка";

        public RecordAddViewModel(IRefuelRepository repository, INavigatoinService navigation, IDialogService dialogs)
            : base(repository, navigation, dialogs) { }

        protected override async Task SaveCoreAsync()
        {
            await Repository.AddAsync(BuildRecord());
        }
    }
}
