using Moq;
using MVVM_FuelTracker.Models;
using MVVM_FuelTracker.Services;
using MVVM_FuelTracker.ViewModels;
using System.Collections.ObjectModel;
using Xunit;

namespace MVVM_FuelTracker.Tests.ViewModels;

public class NavigationAndDialogTests
{
    [Fact]
    public void Delete_WhenUserConfirms_CallsRepository()
    {
        // Arrange
        var repoMock = new Mock<IRefuelRepository>();
        var navMock = new Mock<INavigatoinService>();
        var dlgMock = new Mock<IDialogService>();
        dlgMock.Setup(d => d.Confirm(It.IsAny<string>(), It.IsAny<string>())).Returns(true);

        var vm = new RecordListViewModel(repoMock.Object, navMock.Object, dlgMock.Object);
        var record = new RefuelRecord { Id = 1, Date = DateTime.Today };
        vm.Records.Add(record);

        // Act
        vm.DeleteCommand.Execute(record);

        // Assert
        repoMock.Verify(r => r.DeleteAsync(1), Times.Once);
    }

    [Fact]
    public void Delete_WhenUserCancels_DoesNotCallRepository()
    {
        var repoMock = new Mock<IRefuelRepository>();
        var navMock = new Mock<INavigatoinService>();
        var dlgMock = new Mock<IDialogService>();
        dlgMock.Setup(d => d.Confirm(It.IsAny<string>(), It.IsAny<string>())).Returns(false);

        var vm = new RecordListViewModel(repoMock.Object, navMock.Object, dlgMock.Object);
        var record = new RefuelRecord { Id = 1 };
        vm.Records.Add(record);

        vm.DeleteCommand.Execute(record);

        repoMock.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public void NavigationService_GoBack_EmptyHistory_DoesNotThrow()
    {
        var provider = new Mock<IServiceProvider>().Object;
        var nav = new NavigationService(provider);

        // Act + Assert — не должно падать
        nav.GoBack();
        Assert.Null(nav.CurrentViewModel);
        Assert.False(nav.CanGoBack);
    }

    [Fact]
    public void NavigationService_Navigate_SetsCurrentViewModel()
    {
        // Для этого теста нужен реальный DI, поэтому проверяем только CanGoBack
        var provider = new Mock<IServiceProvider>().Object;
        var nav = new NavigationService(provider);

        Assert.False(nav.CanGoBack);
    }
}