# WPF Task Management Application

A simple task management desktop application built with WPF, demonstrating modern application architecture using C#.

## Features

- View a list of tasks
- Add a new task
- Mark a task as complete/incomplete
- Delete a task

## Architecture

This project is built using a combination of **Clean Architecture** and the **MVVM (Model-View-ViewModel)** design pattern. The solution is divided into several projects, each with a distinct responsibility, to ensure a clear separation of concerns.

### Project Structure

-   `TaskApp.sln`: The Visual Studio solution file.

-   **`Core`**
    -   Contains the core business entities of the application.
    -   In this project, it defines the `Task` class.
    -   This project has no dependencies on any other project in the solution.

-   **`Application`**
    -   Contains application-specific business logic and use cases.
    -   Defines interfaces (ports) that are implemented by the `Infrastructure` layer (e.g., `ITaskRepository`).
    -   Depends only on the `Core` project.

-   **`Infrastructure`**
    -   Provides implementations for the interfaces defined in the `Application` layer (adapters).
    -   Handles external concerns like databases, file systems, or network APIs.
    -   This project contains an `InMemoryTaskRepository` as a simple, non-persistent data store.
    -   Depends on the `Application` project.

-   **`Presentation.Wpf`**
    -   The user interface layer, built with WPF.
    -   Implements the MVVM pattern:
        -   **Views:** XAML files (`MainWindow.xaml`).
        -   **ViewModels:** UI logic and state (`MainViewModel`).
        -   **Models:** The `Core` entities serve as the models.
    -   Uses Dependency Injection (DI) to resolve dependencies (like `ITaskRepository`).
    -   Depends on `Application` and `Infrastructure` (the latter only for DI setup in `App.xaml.cs`).

-   **`Tests.Unit`**
    -   Contains unit tests for the application.
    -   Uses the xUnit testing framework.
    -   Uses the `NSubstitute` library for mocking dependencies to allow for isolated testing of components like ViewModels.

## Getting Started

### Prerequisites

-   .NET 9 SDK (or the version used during development)

### Building the Application

To build the solution, navigate to the root directory (`WpfTaskApp`) and run:

```sh
dotnet build
```

### Running the Application

To run the WPF application, execute the following command from the root directory:

```sh
dotnet run --project Presentation.Wpf/Presentation.Wpf.csproj
```

## Running Tests

To run the unit tests, execute the following command from the root directory:

```sh
dotnet test
```

## Technologies Used

-   .NET 9
-   C#
-   WPF (Windows Presentation Foundation)
-   xUnit (Testing Framework)
-   NSubstitute (Mocking Library)
