using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TodoListApp.Models;

namespace TodoListApp.Services
{
    public class FileService
    {
        private static readonly string DefaultFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "todos.txt");

        public static void ExportTodos(List<TodoItem> todos, string? filePath = null)
        {
            try
            {
                string targetPath = filePath ?? DefaultFilePath;
                
                // create directory if it doesnt exist
                string? directory = Path.GetDirectoryName(targetPath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                using (var writer = new StreamWriter(targetPath, false))
                {
                    // use linq to process and write data 
                    var todoLines = todos.Select(todo => todo.ToString()).ToArray();
                    
                    foreach (var line in todoLines)
                    {
                        writer.WriteLine(line);
                    }
                }

                LogService.LogInfo($"Successfully exported {todos.Count} ToDos to {targetPath}", "Export");
            }
            catch (Exception ex)
            {
                LogService.LogError(ex, "Export");
                throw new Exception($"Failed to export ToDos: {ex.Message}");
            }
        }

        public static List<TodoItem> ImportTodos(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException($"File not found: {filePath}");
                }

                var todos = new List<TodoItem>();

                using (var reader = new StreamReader(filePath))
                {
                    string line;
                    int lineNumber = 0;
                    
                    while ((line = reader.ReadLine()) != null)
                    {
                        lineNumber++;
                        
                        // string manipulation to validate
                        line = line.Trim();
                        if (string.IsNullOrEmpty(line)) continue;

                        try
                        {
                            var todo = TodoItem.FromString(line);
                            todos.Add(todo);
                        }
                        catch (Exception ex)
                        {
                            LogService.LogError(new Exception($"Error parsing line {lineNumber}: {line}. {ex.Message}"), "Import");
                        }
                    }
                }

                // LINQ to filter and order imported data
                var validTodos = todos
                    .Where(t => !string.IsNullOrWhiteSpace(t.Title))
                    .OrderBy(t => t.StartDate)
                    .ToList();

                LogService.LogInfo($"Successfully imported {validTodos.Count} todos from {filePath}", "Import");
                return validTodos;
            }
            catch (Exception ex)
            {
                LogService.LogError(ex, "Import");
                throw new Exception($"Failed to import todos: {ex.Message}");
            }
        }

        public static List<TodoItem> LoadDefaultTodos()
        {
            try
            {
                if (File.Exists(DefaultFilePath))
                {
                    return ImportTodos(DefaultFilePath);
                }
                else
                {
                    return CreateSampleTodos();
                }
            }
            catch (Exception ex)
            {
                LogService.LogError(ex, "LoadDefault");
                return new List<TodoItem>();
            }
        }

        public static List<TodoItem> CreateSampleTodos()
        {
            var sampleTodos = new List<TodoItem>
            {
                new TodoItem("Going Out With Pablo", "Leave home early to go the park and meet Pablo", "In Progress", DateTime.Now, DateTime.Now.AddDays(3)),
                new TodoItem("Get in touch with Rogelio", "Talk to Rogelio about custody", "Pending", DateTime.Now, DateTime.Now.AddDays(5)),
                new TodoItem("Write an email for Darci", "Ask Darci questions about her app", "Completed", DateTime.Now.AddDays(-2), DateTime.Now.AddDays(-1))
            };
            
            ExportTodos(sampleTodos);
            return sampleTodos;
        }

        public static List<TodoItem> ResetToDefaults()
        {
            try
            {
                // delete current file if it exists
                if (File.Exists(DefaultFilePath))
                {
                    File.Delete(DefaultFilePath);
                }
                
                return CreateSampleTodos();
            }
            catch (Exception ex)
            {
                LogService.LogError(ex, "ResetToDefaults");
                throw new Exception($"Failed to reset to defaults: {ex.Message}");
            }
        }
    }
}
