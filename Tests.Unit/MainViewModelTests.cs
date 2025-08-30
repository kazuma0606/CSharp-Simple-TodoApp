using Application.Contracts;
using NSubstitute;
using Presentation.Wpf.ViewModels;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Tests.Unit;

public class MainViewModelTests
{
    private readonly ITaskRepository _taskRepository;
    private readonly MainViewModel _viewModel;

    public MainViewModelTests()
    {
        _taskRepository = Substitute.For<ITaskRepository>();
        _viewModel = new MainViewModel(_taskRepository);
    }

    [Fact]
    public async Task AddTaskCommand_WhenExecuted_AddsTaskToRepositoryAndCollection()
    {
        // Arrange
        var newTaskTitle = "Test Task";
        _viewModel.NewTaskTitle = newTaskTitle;

        // Act
        _viewModel.AddTaskCommand.Execute(null); // This is synchronous

        // Assert
        // NSubstitute's Received() can wait for async calls to complete.
        await _taskRepository.Received(1).AddAsync(Arg.Is<Core.Task>(t => t.Title == newTaskTitle));
        Assert.Single(_viewModel.Tasks);
        Assert.Equal(newTaskTitle, _viewModel.Tasks.First().Title);
    }
}