using System.ComponentModel.DataAnnotations;
namespace CLI_Task_Manager.Models
{
	public class TaskItem
	{
		[Key]
		public string Id { get; private set; }
		public string Name { get; private set; }
		public string CreatedAt { get; private set; }

		public TaskStates State { get; private set; } = TaskStates.NotStarted;
		public TaskPriorities Priority{ get; private set; } = TaskPriorities.Low;

        // Parameterless constructor required by EF Core
        protected TaskItem() {
			Id = string.Empty;
			Name = string.Empty;
			CreatedAt = string.Empty;
        }

		public TaskItem(string name, string createdAt, TaskStates state,  TaskPriorities priority = TaskPriorities.Low)
		{
			Id = Guid.NewGuid().ToString();
			Name = name;
			CreatedAt = createdAt;
            Priority = priority;
			State = state;
		}
	
		public void UpdateName(string newName) => Name = newName;
		public void UpdateState(TaskStates newState) => State = newState;
		public void UpdatePriority(TaskPriorities newPriority) => Priority = newPriority;
    }
}
