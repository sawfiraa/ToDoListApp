using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace TodoListApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private ListView listViewTodos;
        private Button btnExport;
        private Button btnImport;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private TextBox txtTitle;
        private TextBox txtDescription;
        private ComboBox cmbStatus;
        private DateTimePicker dtpStartDate;
        private DateTimePicker dtpDueDate;
        private Label lblTitle;
        private Label lblDescription;
        private Label lblStatus;
        private Label lblStartDate;
        private Label lblDueDate;
        private GroupBox grpTodoDetails;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.listViewTodos = new ListView();
            this.btnExport = new Button();
            this.btnImport = new Button();
            this.btnAdd = new Button();
            this.btnEdit = new Button();
            this.btnDelete = new Button();
            this.txtTitle = new TextBox();
            this.txtDescription = new TextBox();
            this.cmbStatus = new ComboBox();
            this.dtpStartDate = new DateTimePicker();
            this.dtpDueDate = new DateTimePicker();
            this.lblTitle = new Label();
            this.lblDescription = new Label();
            this.lblStatus = new Label();
            this.lblStartDate = new Label();
            this.lblDueDate = new Label();
            this.grpTodoDetails = new GroupBox();
            this.SuspendLayout();

            // mainForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1000, 600);
            this.Text = "Todo List Application - C#";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 248, 252);

            // listView
            this.listViewTodos.Location = new Point(20, 20);
            this.listViewTodos.Size = new Size(600, 400);
            this.listViewTodos.View = View.Details;
            this.listViewTodos.FullRowSelect = true;
            this.listViewTodos.GridLines = true;
            this.listViewTodos.MultiSelect = false;
            this.listViewTodos.BackColor = Color.White;
            this.listViewTodos.SelectedIndexChanged += ListView_SelectedIndexChanged;

            // columns
            this.listViewTodos.Columns.Add("Title", 150);
            this.listViewTodos.Columns.Add("Description", 200);
            this.listViewTodos.Columns.Add("Status", 100);
            this.listViewTodos.Columns.Add("Start Date", 100);
            this.listViewTodos.Columns.Add("Due Date", 100);

            // export Button
            this.btnExport.Location = new Point(640, 20);
            this.btnExport.Size = new Size(100, 35);
            this.btnExport.Text = "Export";
            this.btnExport.BackColor = Color.FromArgb(100, 149, 237);
            this.btnExport.ForeColor = Color.White;
            this.btnExport.FlatStyle = FlatStyle.Flat;
            this.btnExport.Click += BtnExport_Click;

            // import button
            this.btnImport.Location = new Point(750, 20);
            this.btnImport.Size = new Size(100, 35);
            this.btnImport.Text = "Import";
            this.btnImport.BackColor = Color.FromArgb(100, 149, 237);
            this.btnImport.ForeColor = Color.White;
            this.btnImport.FlatStyle = FlatStyle.Flat;
            this.btnImport.Click += BtnImport_Click;

            // groupbox for ToDo details
            this.grpTodoDetails.Location = new Point(20, 440);
            this.grpTodoDetails.Size = new Size(830, 140);
            this.grpTodoDetails.Text = "Todo Details";
            this.grpTodoDetails.BackColor = Color.White;

            // labels and controls inside GroupBox
            this.lblTitle.Location = new Point(10, 25);
            this.lblTitle.Size = new Size(50, 20);
            this.lblTitle.Text = "Title:";

            this.txtTitle.Location = new Point(70, 22);
            this.txtTitle.Size = new Size(200, 23);

            this.lblDescription.Location = new Point(280, 25);
            this.lblDescription.Size = new Size(70, 20);
            this.lblDescription.Text = "Description:";

            this.txtDescription.Location = new Point(360, 22);
            this.txtDescription.Size = new Size(200, 23);

            this.lblStatus.Location = new Point(570, 25);
            this.lblStatus.Size = new Size(50, 20);
            this.lblStatus.Text = "Status:";

            this.cmbStatus.Location = new Point(630, 22);
            this.cmbStatus.Size = new Size(120, 23);
            this.cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbStatus.Items.AddRange(new string[] { "Pending", "In Progress", "Completed" });

            this.lblStartDate.Location = new Point(10, 60);
            this.lblStartDate.Size = new Size(70, 20);
            this.lblStartDate.Text = "Start Date:";

            this.dtpStartDate.Location = new Point(90, 57);
            this.dtpStartDate.Size = new Size(150, 23);

            this.lblDueDate.Location = new Point(250, 60);
            this.lblDueDate.Size = new Size(70, 20);
            this.lblDueDate.Text = "Due Date:";

            this.dtpDueDate.Location = new Point(330, 57);
            this.dtpDueDate.Size = new Size(150, 23);

            // action Buttons
            this.btnAdd.Location = new Point(500, 57);
            this.btnAdd.Size = new Size(70, 30);
            this.btnAdd.Text = "Add";
            this.btnAdd.BackColor = Color.FromArgb(0, 120, 215);
            this.btnAdd.ForeColor = Color.White;
            this.btnAdd.FlatStyle = FlatStyle.Flat;
            this.btnAdd.Click += BtnAdd_Click;

            this.btnEdit.Location = new Point(580, 57);
            this.btnEdit.Size = new Size(70, 30);
            this.btnEdit.Text = "Edit";
            this.btnEdit.BackColor = Color.FromArgb(255, 165, 0);
            this.btnEdit.ForeColor = Color.White;
            this.btnEdit.FlatStyle = FlatStyle.Flat;
            this.btnEdit.Click += BtnEdit_Click;

            this.btnDelete.Location = new Point(660, 57);
            this.btnDelete.Size = new Size(70, 30);
            this.btnDelete.Text = "Delete";
            this.btnDelete.BackColor = Color.FromArgb(220, 20, 60);
            this.btnDelete.ForeColor = Color.White;
            this.btnDelete.FlatStyle = FlatStyle.Flat;
            this.btnDelete.Click += BtnDelete_Click;

            // add controls to GroupBox
            this.grpTodoDetails.Controls.Add(this.lblTitle);
            this.grpTodoDetails.Controls.Add(this.txtTitle);
            this.grpTodoDetails.Controls.Add(this.lblDescription);
            this.grpTodoDetails.Controls.Add(this.txtDescription);
            this.grpTodoDetails.Controls.Add(this.lblStatus);
            this.grpTodoDetails.Controls.Add(this.cmbStatus);
            this.grpTodoDetails.Controls.Add(this.lblStartDate);
            this.grpTodoDetails.Controls.Add(this.dtpStartDate);
            this.grpTodoDetails.Controls.Add(this.lblDueDate);
            this.grpTodoDetails.Controls.Add(this.dtpDueDate);
            this.grpTodoDetails.Controls.Add(this.btnAdd);
            this.grpTodoDetails.Controls.Add(this.btnEdit);
            this.grpTodoDetails.Controls.Add(this.btnDelete);

            // add controls to Form
            this.Controls.Add(this.listViewTodos);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.btnImport);
            this.Controls.Add(this.grpTodoDetails);

            this.ResumeLayout(false);
        }
    }
}
