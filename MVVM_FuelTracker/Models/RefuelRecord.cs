using CommunityToolkit.Mvvm.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVVM_FuelTracker.Models
{
    public partial class RefuelRecord : ObservableObject
    {

        public int Id { get; set; }

        public DateTime Date { get; set; } = DateTime.Today;

        public double Mileage { get; set; }

        public double Liters { get; set; }

        public double PricePerLiter { get; set; }

        public double RefuelCost => Liters * PricePerLiter;

    }
}
