using MVVM_FuelTracker.Models;
using MVVM_FuelTracker.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Navigation;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MVVM_FuelTracker.ViewModels
{
    public partial class RecordEditViewModel : RecordEditViewModelBase
    {
        private int _recordId;

        public override string Title => "Редактирование заправки";

        public RecordEditViewModel(IRefuelRepository repository, INavigatoinService navigation, IDialogService dialogs)
            : base(repository, navigation, dialogs) { }

        public void Load(RefuelRecord record)
        {
            _recordId = record.Id;
            Date = record.Date;
            Mileage = record.Mileage;
            Liters = record.Liters;
            PricePerLiter = record.PricePerLiter;
        }

        protected override async Task SaveCoreAsync()
        {
            var updated = new RefuelRecord
            {
                Id = _recordId,
                Date = Date,
                Mileage = Mileage,
                Liters = Liters,
                PricePerLiter = PricePerLiter
            };
            await Repository.UpdateAsync(updated);
        }
    }
}
