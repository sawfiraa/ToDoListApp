using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using TodoListApp.Models;
using TodoListApp.Services;

namespace TodoListApp
{
    public partial class MainForm : Form
    {
        private List<TodoItem> todos;
        private TodoItem selectedTodo;

        public MainForm()
        {
            InitializeComponent();
            LoadTodos();
            ClearForm();
        }

        private void LoadTodos()
        {
            try
            {
                todos = FileService.LoadDefaultTodos();
                RefreshListView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading todos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                todos = new List<TodoItem>();
            }
        }

        private void RefreshListView()
        {
            listViewTodos.Items.Clear();
            
            // Usar LINQ para ordenar e filtrar os todos
            var sortedTodos = todos
                .OrderBy(t => t.Status == "Completed" ? 1 : 0)
                .ThenBy(t => t.DueDate)
                .ToList();

            foreach (var todo in sortedTodos)
            {
                var item = new ListViewItem(todo.Title);
                item.SubItems.Add(todo.Description);
                item.SubItems.Add(todo.Status);
                item.SubItems.Add(todo.StartDate.ToString("yyyy-MM-dd"));
                item.SubItems.Add(todo.DueDate.ToString("yyyy-MM-dd"));
                item.Tag = todo;
                
                // Colorir itens baseado no status
                if (todo.Status == "Completed")
                {
                    item.BackColor = Color.LightGreen;
                }
                else if (todo.DueDate < DateTime.Now)
                {
                    item.BackColor = Color.LightCoral;
                }
                
                listViewTodos.Items.Add(item);
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            try
            {
                using (var saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                    saveDialog.DefaultExt = "txt";
                    saveDialog.FileName = $"todos_export_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        FileService.ExportTodos(todos, saveDialog.FileName);
                        MessageBox.Show($"Successfully exported {todos.Count} todos to {saveDialog.FileName}", 
                                      "Export Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Export failed: {ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnImport_Click(object sender, EventArgs e)
        {
            try
            {
                using (var openDialog = new OpenFileDialog())
                {
                    openDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                    openDialog.DefaultExt = "txt";

                    if (openDialog.ShowDialog() == DialogResult.OK)
                    {
                        var importedTodos = FileService.ImportTodos(openDialog.FileName);
                        
                        // Usar LINQ para mesclar todos importados com existentes
                        var existingIds = todos.Select(t => t.Id).ToHashSet();
                        var newTodos = importedTodos.Where(t => !existingIds.Contains(t.Id)).ToList();
                        
                        todos.AddRange(newTodos);
                        RefreshListView();
                        
                        MessageBox.Show($"Successfully imported {importedTodos.Count} todos from {openDialog.FileName}\n" +
                                      $"Added {newTodos.Count} new todos (duplicates were skipped)", 
                                      "Import Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Import failed: {ex.Message}", "Import Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            try
            {
                var result = MessageBox.Show("This will replace all current todos with default sample data. Are you sure?", 
                                           "Reset to Defaults", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                
                if (result == DialogResult.Yes)
                {
                    todos = FileService.ResetToDefaults();
                    RefreshListView();
                    ClearForm();
                    selectedTodo = null;
                    
                    MessageBox.Show("Successfully reset to default todos!", "Reset Complete", 
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                LogService.LogError(ex, "Reset to Defaults");
                MessageBox.Show($"Reset failed: {ex.Message}", "Reset Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewTodos.SelectedItems.Count > 0)
            {
                selectedTodo = (TodoItem)listViewTodos.SelectedItems[0].Tag;
                PopulateForm(selectedTodo);
            }
            else
            {
                selectedTodo = null;
                ClearForm();
            }
        }

        private void PopulateForm(TodoItem todo)
        {
            txtTitle.Text = todo.Title;
            txtDescription.Text = todo.Description;
            cmbStatus.Text = todo.Status;
            dtpStartDate.Value = todo.StartDate;
            dtpDueDate.Value = todo.DueDate;
        }

        private void ClearForm()
        {
            txtTitle.Clear();
            txtDescription.Clear();
            cmbStatus.SelectedIndex = 0; // Pending
            dtpStartDate.Value = DateTime.Now;
            dtpDueDate.Value = DateTime.Now.AddDays(7);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateForm())
                {
                    var newTodo = new TodoItem(
                        txtTitle.Text.Trim(),
                        txtDescription.Text.Trim(),
                        cmbStatus.Text,
                        dtpStartDate.Value,
                        dtpDueDate.Value
                    );

                    todos.Add(newTodo);
                    RefreshListView();
                    ClearForm();
                    
                    MessageBox.Show("Todo added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                LogService.LogError(ex, "Add Todo");
                MessageBox.Show($"Error adding todo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedTodo != null && ValidateForm())
                {
                    selectedTodo.Title = txtTitle.Text.Trim();
                    selectedTodo.Description = txtDescription.Text.Trim();
                    selectedTodo.Status = cmbStatus.Text;
                    selectedTodo.StartDate = dtpStartDate.Value;
                    selectedTodo.DueDate = dtpDueDate.Value;

                    RefreshListView();
                    MessageBox.Show("Todo updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Please select a todo to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                LogService.LogError(ex, "Edit Todo");
                MessageBox.Show($"Error editing todo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedTodo != null)
                {
                    var result = MessageBox.Show($"Are you sure you want to delete '{selectedTodo.Title}'?", 
                                               "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    
                    if (result == DialogResult.Yes)
                    {
                        todos.Remove(selectedTodo);
                        RefreshListView();
                        ClearForm();
                        selectedTodo = null;
                        
                        MessageBox.Show("Todo deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Please select a todo to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                LogService.LogError(ex, "Delete Todo");
                MessageBox.Show($"Error deleting todo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateForm()
        {
            // Usar manipulação de strings para validação
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Title is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return false;
            }

            if (txtTitle.Text.Trim().Length < 3)
            {
                MessageBox.Show("Title must be at least 3 characters long.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return false;
            }

            if (dtpDueDate.Value < dtpStartDate.Value)
            {
                MessageBox.Show("Due date cannot be earlier than start date.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpDueDate.Focus();
                return false;
            }

            return true;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            try
            {
                // Salvar automaticamente ao fechar
                FileService.ExportTodos(todos);
                LogService.LogInfo("Application closed successfully", "Shutdown");
            }
            catch (Exception ex)
            {
                LogService.LogError(ex, "Shutdown");
            }
            
            base.OnFormClosing(e);
        }
    }
}
