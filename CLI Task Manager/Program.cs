namespace CLI_Task_Manager
{
    using Spectre.Console;
    using System.CommandLine;
    internal class Program
    {
        static async Task<int> Main(string[] args)
        {
            var taskService = new TaskService();
            AnsiConsole.MarkupLine("[green]✓ Build completed successfully[/]");
            var rootCommand = new RootCommand("CLI Task Manager 2026");
            var nameArg = new Argument<string>("name")
            {
                Description = "Name of the new task."
            };
            var addCommand = new Command("add", "Adds a new Task")
            {
                nameArg,
            };
            addCommand.SetAction(parseResult =>
            {
                var name = parseResult.GetValue(nameArg);
                if (name == null)
                {
                   return; 
                }

                var newState = AnsiConsole.Prompt(
                    new SelectionPrompt<TaskStates>()
                    .Title("Select a state for the task:")
                    .AddChoices(Enum.GetValues<TaskStates>())
                    .DefaultValue(TaskStates.NotStarted)
                    );

                var newPriority = AnsiConsole.Prompt(
                    new SelectionPrompt<TaskPriorities>()
                    .Title("Select a priority for the task:")
                    .AddChoices(Enum.GetValues<TaskPriorities>())
                    .DefaultValue(TaskPriorities.Low)
                 );

                Console.WriteLine($"Task: {name}");
                
                string timeStamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                var id = taskService.AddTask(name, timeStamp, newState, newPriority);
                AnsiConsole.MarkupLine($"[green] ✓ Task created ID:[/] [yellow] {id} | [/] [blue] {timeStamp}[/]");
            });
            rootCommand.Add(addCommand);

            //update
            var updateCommand = new Command("update", "Update a task's name, state or priority");
            updateCommand.SetAction(parseResult =>
            {
                var tasks = taskService.GetAllTasks();
                if (tasks.Count == 0)
                {
                    AnsiConsole.MarkupLine("[yellow]No tasks found![/]");
                    return;
                }
                var selectedTask = AnsiConsole.Prompt(
                    new SelectionPrompt<TaskItem>()
                    .Title("Select a task to edit:")
                    .PageSize(10)
                    .AddChoices(tasks)
                    .UseConverter(task =>
                    {
                        return $"{task.Name} | {task.State} | {task.Priority}";
                    })
                );

                if (selectedTask == null)
                {
                    return;
                }

                var newName = AnsiConsole.Prompt(
                    new TextPrompt<string>("Enter new name (leave empty to keep current):")
                        .DefaultValue(selectedTask.Name)
                );

                var newState = AnsiConsole.Prompt(
                    new SelectionPrompt<TaskStates>()
                    .Title("Select new state (leave empty to keep current):")
                    .AddChoices(Enum.GetValues<TaskStates>())
                    .DefaultValue(selectedTask.State)
                    );

                var newPriority = AnsiConsole.Prompt(
                    new SelectionPrompt<TaskPriorities>()
                    .Title("Select new priority (leave empty to keep current):")
                    .AddChoices(Enum.GetValues<TaskPriorities>())
                    .DefaultValue(selectedTask.Priority)
                    );

                taskService.UpdateTask(selectedTask.Id, task =>
                {
                    if (!string.IsNullOrWhiteSpace(newName))
                    {
                        task.UpdateName(newName);
                    }
                    if (newState != selectedTask.State)
                    {
                        task.UpdateState(newState);
                    }
                    if (newPriority != selectedTask.Priority)
                    {
                        task.UpdatePriority(newPriority);
                    }
                });
            });
            rootCommand.Add(updateCommand);
            //delete
            var deleteCommand = new Command("delete", "Deletes a Task");

            deleteCommand.SetAction(parseResult =>
            {
                var tasks = taskService.GetAllTasks();
                if(tasks.Count == 0)
                {
                    AnsiConsole.MarkupLine("[yellow]No tasks found![/]");
                    return; 
                }
                var selectedTask = AnsiConsole.Prompt(
                    new SelectionPrompt<TaskItem>()
                        .Title("Select a task to delete:")
                        .PageSize(10)
                        .AddChoices(tasks)
                        .UseConverter(task =>
                        {
                            return $"{task.Name} | {task.State} | {task.Priority}";
                        })
                );

                if (selectedTask == null)
                {
                    return;
                }
                if (taskService.RemoveTask(selectedTask.Id))
                {
                    AnsiConsole.MarkupLine($"[green]✓ Task: [yellow]{selectedTask.Name}[/] removed successfully![/]");
                }
                else
                {
                    AnsiConsole.MarkupLine($"[red]✗ Task: [yellow]{selectedTask.Name}[/] not found![/]");
                }
            });
            rootCommand.Add(deleteCommand);
            //list
            var listCommand = new Command("list", "List all available tasks");
            listCommand.SetAction(parseResult =>
            {
                var tasks = taskService.GetAllTasks();
                if(tasks.Count == 0)
                {
                    AnsiConsole.MarkupLine("[yellow]No tasks found![/]");
                    return; 
                }
                var table = new Table().Border(TableBorder.Rounded);
                table.AddColumn("[yellow]Name[/]");
                table.AddColumn("[blue]State[/]");
                table.AddColumn("[red]Priority[/]");
                foreach (var task in tasks)
                {
                    table.AddRow(task.Name, task.State.ToString(), task.Priority.ToString());
                }
                AnsiConsole.Write(table);
            });
            rootCommand.Add(listCommand);
            return rootCommand.Parse(args).Invoke();
        }
    }
}
