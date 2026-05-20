using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace ToDoApp
{
    internal class TodoRepository
    {
        private readonly List<Todo> _todos = new();
        private int _nextId = 1;
        private readonly string _filePath = "todos.txt";

        private void LoadFromFile()
        {
            if (!File.Exists(_filePath)) return;
            foreach (var line in File.ReadAllLines(_filePath))
            {
                var item = Todo.FromFileString(line);
                _todos.Add(item);
                if (item.Id >= _nextId)
                {
                    _nextId = item.Id + 1;
                }
            }
        }
        public TodoRepository()
        {
            LoadFromFile();
        }
        public List<Todo> GetAll() => _todos;
        public Todo AddTodo(string title)
        {
            var item = new Todo()
            {
                Id = _nextId++,
                Title = title,
                IsSuccess = false
            };
            _todos.Add(item);
            saveChanges();
            return item;
        }

        private void saveChanges()
        {
            File.WriteAllLines(
                _filePath,
                _todos.Select(x => x.ToFileString())
                );
        }
        public bool UpdateTodo(int id, string newTitle)
        {
            var item = _todos.FirstOrDefault(x => x.Id == id);
            if (item != null)
            {
                item.Title = newTitle;
                saveChanges();
                return true;
            }
            return false;
        }
        public bool DeleteTodo(int id)
        {
            var item = _todos.FirstOrDefault(x => x.Id == id);
            if (item != null)
            {
                _todos.Remove(item);
                saveChanges();
                return true;
            }
            return false;
        }
        public bool ToggleTodo(int id)
        {
            var item = _todos.FirstOrDefault(x => x.Id == id);
            if (item != null)
            {
                item.IsSuccess = !item.IsSuccess;
                saveChanges();
                return true;
            }
            return false;
        }
    }
}