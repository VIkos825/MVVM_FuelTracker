using MVVM_FuelTracker.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MVVM_FuelTracker.ViewModels
{
    public partial class RecordEditViewModel : RecordEditViewModelBase
    {
        private Guid _id;

        public override string Title => "Редактирование заправки";

        public RecordEditViewModel(IFuelRepository repository, INavigatoinService navigation, IDialogService dialogs)
            : base(repository, navigation, dialogs) { }

        public void Load(Guid id)
        {
            var record = Repository.GetById(id);
            if (record is null) return;

            _id = record.Id;
            Date = record.Date;
            Mileage = record.Mileage;
            Liters = record.Liters;
            PricePerLiter = record.PricePerLiter;
        }

        protected override void SaveCore()
        {
            if (_id == Guid.Empty) throw new InvalidOperationException("Запись для редактирования не выбрана.");
            Repository.Update(BuildRecord(_id));
        }
    }
}
