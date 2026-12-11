using Moq;
using MVVM_FuelTracker.Data;
using MVVM_FuelTracker.Models;
using MVVM_FuelTracker.Services;
using MVVM_FuelTracker.ViewModels;
using System.Windows.Navigation;

namespace MVVM_FuelTracker.Tests.ViewModels;

public class MainViewModelTests
{
    private readonly Mock<INavigatoinService> _navMock;
    private readonly MainViewModel _vm;

    public MainViewModelTests()
    {
        _navMock = new Mock<INavigatoinService>();
        _vm = new MainViewModel(_navMock.Object);
    }

    [Fact]
    public void ShowAddCommand_NavigatesToRecordAddViewModel()
    {
        // Arrange
        var navMock = new Mock<INavigatoinService>();
        var vm = new MainViewModel(navMock.Object);

        // Act
        vm.ShowAddCommand.Execute(null);

        // Assert — проверяем, что вызван NavigateTo с нужным типом
        navMock.Verify(
            n => n.NavigateTo<RecordAddViewModel>(It.IsAny<Action<RecordAddViewModel>>()),
            Times.Once);
    }

    [Fact]
    public void ShowListCommand_NavigatesToRecordListViewModel()
    {
        _vm.ShowListCommand.Execute(null);

        _navMock.Verify(
            n => n.NavigateTo<RecordListViewModel>(It.IsAny<Action<RecordListViewModel>>()),
            Times.Once);
    }

    [Fact]
    public void GoBackCommand_WhenCanGoBackTrue_CallsNavigationGoBack()
    {
        // Arrange — имитируем, что есть история переходов
        _navMock.Setup(n => n.CanGoBack).Returns(true);
        // Пересоздаём VM, чтобы он подхватил новое значение CanGoBack
        var vm = new MainViewModel(_navMock.Object);

        // Act
        vm.GoBackCommand.Execute(null);

        // Assert
        _navMock.Verify(n => n.GoBack(), Times.Once);
    }

    [Fact]
    public void GoBackCommand_WhenCanGoBackFalse_DoesNotCallNavigationGoBack()
    {
        _navMock.Setup(n => n.CanGoBack).Returns(false);
        var vm = new MainViewModel(_navMock.Object);

        vm.GoBackCommand.Execute(null);

        _navMock.Verify(n => n.GoBack(), Times.Never);
    }
}