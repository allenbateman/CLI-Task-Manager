# CLI Task Manager 2026

A simple Command Line Interface (CLI) application for task management. Testing SQLite: A simple project to learn how persistent databases work in .NET.

## 🛠 Tech Stack

*   **Runtime:** .NET 10
*   **Database ORM:** Entity Framework Core
*   **Storage:** SQLite (Local file-based database)
*   **UI/UX:** [Spectre.Console](https://spectreconsole.net/) (For rich tables, colors, and interactive selection menus)
*   **Command Parsing:** [System.CommandLine](https://github.com/dotnet/command-line-api) (Robust and scalable command-line argument handling)

## 📂 Project Structure

The project follows professional naming conventions and a clear separation of concerns:

-   **`/Data`**: Contains the `TaskContext` (Entity Framework DbContext).
-   **`/Models`**: Contains domain entities and Enums (TaskState, TaskPriority).
-   **`/Services`**: Orchestrates business logic and database operations.
-   **`Program.cs`**: Entry point and command configuration.

## ⚙️ Installation & Setup

Ensure you have the [.NET SDK](https://dotnet.microsoft.com/download) installed on your machine.

1.  **Clone the repository:**
    ```bash
    git clone https://github.com/allenbateman/CLI-Task-Manager
    cd cli-task-manager
    ```

2.  **Restore dependencies:**
    ```bash
    dotnet restore
    ```

3.  **Run the application:**
    To see the help menu and available commands:
    ```bash
    dotnet run -- --help
    ```

## 💡 Usage Examples

```bash
dotnet run -- add "Implement API endpoints"
dotnet run -- remove
dotnet run -- update
dotnet run -- list
```
