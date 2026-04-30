
namespace CLI_Task_Manager.Services
{
    internal class TaskService
    {
        private TaskContext _db = new TaskContext();
        public TaskService()
        {
            _db = new TaskContext();
            _db.Database.EnsureCreated();
        }
        public TaskItem? GetTask(string id)
        {
            return _db.Tasks.Find(id);
        }

        public string AddTask(string name, string createdAt, TaskStates state, TaskPriorities priority )
        {
            TaskItem newTask = new TaskItem(name, createdAt, state, priority);

            _db.Tasks.Add(newTask);
            _db.SaveChanges();

            return newTask.Id;
        }
        public void UpdateTask(string id, Action<TaskItem> updateAction)
        {
            var task = _db.Tasks.Find(id);
            if (task != null)
            {
                updateAction(task);
                _db.SaveChanges();
            }
        }

        public void UpdateTaskState(string id, TaskStates newState)
        {
           UpdateTask(id, id => id.UpdateState(newState));
        }
        public void UpdateTaskPriority(string id, TaskPriorities newPriority)
        {
           UpdateTask(id, id => id.UpdatePriority(newPriority));
        }
        public void UpdateTaskName(string id, string name)
        {
           UpdateTask(id, id => id.UpdateName(name));
        }

        public bool RemoveTask(string id)
        {
            if(id == null)
            {
                return false;
            }

            var task = _db.Tasks.Find(id);

            if (task == null)
            {
                return false;
            }

            _db.Tasks.Remove(task);
            _db.SaveChanges();
            return true;
        }


        public List<TaskItem> GetAllTasks()
        {
            _db.Database.EnsureCreated();
            return _db.Tasks.ToList();
        }
    }
}
