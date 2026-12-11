using Moq;
using MVVM_FuelTracker.Models;
using MVVM_FuelTracker.Services;
using MVVM_FuelTracker.ViewModels;
using MVVM_FuelTracker.Data;

namespace MVVM_FuelTracker.Tests.ViewModels;

public class RecordAddViewModelTests
{
    private readonly Mock<IRefuelRepository> _repoMock;
    private readonly Mock<INavigatoinService> _navMock;
    private readonly Mock<IDialogService> _dlgMock;
    private readonly RecordAddViewModel _vm;

    public RecordAddViewModelTests()
    {
        _repoMock = new Mock<IRefuelRepository>();
        _navMock = new Mock<INavigatoinService>();
        _dlgMock = new Mock<IDialogService>();

        _vm = new RecordAddViewModel(_repoMock.Object, _navMock.Object, _dlgMock.Object);
    }

    [Theory]
    [InlineData(0, 55.0, false)]       // нулевые литры — нельзя сохранить
    [InlineData(-5, 55.0, false)]      // отрицательные литры
    [InlineData(40, 0, false)]         // нулевая цена
    [InlineData(40, -10, false)]       // отрицательная цена
    [InlineData(-100, 55.0, false)]    // отрицательный пробег
    [InlineData(1000, 55.0, true)]     // корректные данные
    public void SaveCommand_CanExecute_DependsOnInput(double liters, double price, bool expected)
    {
        // Arrange
        _vm.Liters = liters;
        _vm.PricePerLiter = price;
        _vm.Mileage = 1000;

        // Act
        var canExecute = _vm.SaveCommand.CanExecute(null);

        // Assert
        Assert.Equal(expected, canExecute);
    }

    [Fact]
    public async Task SaveCommand_ValidData_CallsRepository()
    {
        // Arrange
        _vm.Liters = 40;
        _vm.PricePerLiter = 55.5;
        _vm.Mileage = 10000;

        // Act
        await _vm.SaveCommand.ExecuteAsync(null);

        // Assert — метод AddAsync вызван ровно один раз
        _repoMock.Verify(r => r.AddAsync(It.IsAny<RefuelRecord>()), Times.Once);
    }

    [Fact]
    public void RefuelCost_CalculatedCorrectly()
    {
        _vm.Liters = 40;
        _vm.PricePerLiter = 55.5;
        Assert.Equal(2220, _vm.RefuelCost, 2);
    }
}
