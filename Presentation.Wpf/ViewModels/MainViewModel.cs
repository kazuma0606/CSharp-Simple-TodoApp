using Application.Contracts;
using Presentation.Wpf.ViewModels.Common;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Presentation.Wpf.ViewModels;

public class MainViewModel : ObservableObject
{
    private readonly ITaskRepository _taskRepository;
    private string _newTaskTitle = string.Empty;

    public MainViewModel(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
        Tasks = new ObservableCollection<Core.Task>();

        AddTaskCommand = new RelayCommand(async _ => await AddTask(), _ => !string.IsNullOrWhiteSpace(NewTaskTitle));
        DeleteTaskCommand = new RelayCommand(async param => await DeleteTask(param));
        ToggleIsCompletedCommand = new RelayCommand(async param => await ToggleIsCompleted(param));

        _ = LoadTasksAsync();
    }

    public ObservableCollection<Core.Task> Tasks { get; }

    public string NewTaskTitle
    {
        get => _newTaskTitle;
        set
        {
            _newTaskTitle = value;
            OnPropertyChanged();
        }
    }

    public ICommand AddTaskCommand { get; }
    public ICommand DeleteTaskCommand { get; }
    public ICommand ToggleIsCompletedCommand { get; }

    private async System.Threading.Tasks.Task LoadTasksAsync()
    {
        var tasks = await _taskRepository.GetAllAsync();
        Tasks.Clear();
        foreach (var task in tasks)
        {
            Tasks.Add(task);
        }
    }

    private async System.Threading.Tasks.Task AddTask()
    {
        var newTask = new Core.Task { Title = NewTaskTitle };
        await _taskRepository.AddAsync(newTask);
        Tasks.Add(newTask);
        NewTaskTitle = string.Empty;
    }

    private async System.Threading.Tasks.Task DeleteTask(object? parameter)
    {
        if (parameter is Core.Task task)
        {
            await _taskRepository.DeleteAsync(task.Id);
            Tasks.Remove(task);
        }
    }

    private async System.Threading.Tasks.Task ToggleIsCompleted(object? parameter)
    {
        if (parameter is Core.Task task)
        {
            task.IsCompleted = !task.IsCompleted;
            await _taskRepository.UpdateAsync(task);
        }
    }
}
