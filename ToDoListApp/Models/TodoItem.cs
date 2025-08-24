using System;

namespace TodoListApp.Models
{
    public class TodoItem
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime DueDate { get; set; }

        private TodoItem()
        {
            Id = Guid.NewGuid().ToString();
            Status = "Pending";
            StartDate = DateTime.Now;
            DueDate = DateTime.Now.AddDays(7);
        }

        public TodoItem(string title, string description, string status, DateTime startDate, DateTime dueDate)
        {
            Id = Guid.NewGuid().ToString();
            Title = title;
            Description = description;
            Status = status;
            StartDate = startDate;
            DueDate = dueDate;
        }

        public override string ToString()
        {
            return $"{Id}|{Title}|{Description}|{Status}|{StartDate:yyyy-MM-dd}|{DueDate:yyyy-MM-dd}";
        }

        public static TodoItem FromString(string data)
        {
            var parts = data.Split('|');
            if (parts.Length != 6) throw new ArgumentException("Invalid data format");

            return new TodoItem
            {
                Id = parts[0],
                Title = parts[1],
                Description = parts[2],
                Status = parts[3],
                StartDate = DateTime.Parse(parts[4]),
                DueDate = DateTime.Parse(parts[5])
            };
        }
    }
}