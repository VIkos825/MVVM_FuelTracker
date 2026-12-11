using Moq;
using MVVM_FuelTracker.Data;
using MVVM_FuelTracker.Models;
using MVVM_FuelTracker.Services;
using MVVM_FuelTracker.ViewModels;
using System.Windows.Navigation;

namespace MVVM_FuelTracker.Tests;

public class RecordListViewModelTests
{
    private readonly Mock<IRefuelRepository> _repoMock;
    private readonly Mock<INavigatoinService> _navMock;
    private readonly Mock<IDialogService> _dlgMock;
    private readonly RecordListViewModel _vm;

    public RecordListViewModelTests()
    {
        _repoMock = new Mock<IRefuelRepository>();
        _navMock = new Mock<INavigatoinService>();
        _dlgMock = new Mock<IDialogService>();

        // Ќастраиваем моки так, чтобы методы ничего не делали
        _navMock.Setup(n => n.NavigateTo<RecordAddViewModel>(It.IsAny<Action<RecordAddViewModel>>()));
        _navMock.Setup(n => n.NavigateTo<RecordEditViewModel>(It.IsAny<Action<RecordEditViewModel>>()));
        _navMock.Setup(n => n.NavigateTo<RecordListViewModel>(It.IsAny<Action<RecordListViewModel>>()));

        _vm = new RecordListViewModel(_repoMock.Object, _navMock.Object, _dlgMock.Object);
    }

    [Fact]
    public void AverageConsumption_EmptyCollection_ReturnsZero()
    {
        // Arrange Ч коллекци€ пуста
        // Act
        var result = _vm.AverageConsumption;
        // Assert
        Assert.Equal(0, result);
    }

    [Fact]
    public void AverageConsumption_SingleRecord_ReturnsZero()
    {
        // Arrange Ч одна запись, рассто€ние вычислить нельз€
        _vm.Records.Add(new RefuelRecord { Mileage = 1000, Liters = 40 });
        // Act
        var result = _vm.AverageConsumption;
        // Assert
        Assert.Equal(0, result);
    }

    [Fact]
    public void AverageConsumption_TwoRecords_CalculatesCorrectly()
    {
        // Arrange Ч две записи: 10000 км / 40 л и 10400 км / 38 л
        // –ассто€ние = 400 км, топливо второй заправки = 38 л
        // –асход = 38 / 400 * 100 = 9.5 л/100км
        _vm.Records.Add(new RefuelRecord { Mileage = 10000, Liters = 40 });
        _vm.Records.Add(new RefuelRecord { Mileage = 10400, Liters = 38 });
        // Act
        var result = _vm.AverageConsumption;
        // Assert
        Assert.Equal(9.5, result, 2);
    }

    [Fact]
    public void TotalExpense_UpdatesWhenRecordAdded()
    {
        // Arrange
        var record = new RefuelRecord { Liters = 40, PricePerLiter = 55.5 };
        // Act
        _vm.Records.Add(record);
        // Assert Ч 40 * 55.5 = 2220
        Assert.Equal(2220, _vm.TotalExpense, 2);
    }

    [Fact]
    public void IsEmpty_TrueWhenNoRecords()
    {
        Assert.True(_vm.IsEmpty);

        _vm.Records.Add(new RefuelRecord());
        Assert.False(_vm.IsEmpty);
    }
}