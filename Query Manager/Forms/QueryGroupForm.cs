using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Query_Manager.Models;

namespace Query_Manager.Forms
{
    public class QueryGroupForm : Form
    {
        private readonly QueryGroup _group;
        private readonly List<DatabaseConnection> _connections;
        private readonly bool _isEdit;

        private TextBox txtName;
        private TextBox txtDescription;
        private ComboBox cmbConnection;
        private TextBox txtOutputFolder;
        private Button btnBrowse;
        private Button btnSave;
        private Button btnCancel;

        public QueryGroup Result => _group;

        public QueryGroupForm(List<DatabaseConnection> connections, QueryGroup? existing = null)
        {
            _connections = connections;
            _isEdit = existing != null;
            _group = existing != null
                ? new QueryGroup
                {
                    Id = existing.Id,
                    Name = existing.Name,
                    Description = existing.Description,
                    ConnectionId = existing.ConnectionId,
                    DefaultOutputFolder = existing.DefaultOutputFolder,
                    Queries = existing.Queries
                }
                : new QueryGroup();

            InitializeComponents();
            LoadData();
        }

        private void InitializeComponents()
        {
            Text = _isEdit ? "Editar Grupo" : "Nuevo Grupo de Consultas";
            Size = new Size(520, 340);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(30, 30, 46);
            ForeColor = Color.FromArgb(205, 214, 244);
            Font = new Font("Segoe UI", 10F);

            int y = 20;
            int labelWidth = 130;
            int inputX = 150;
            int inputWidth = 330;

            AddLabel("Nombre:", 20, y, labelWidth);
            txtName = AddTextBox(inputX, y, inputWidth);
            y += 40;

            AddLabel("Descripción:", 20, y, labelWidth);
            txtDescription = AddTextBox(inputX, y, inputWidth);
            y += 40;

            AddLabel("Conexión:", 20, y, labelWidth);
            cmbConnection = new ComboBox
            {
                Location = new Point(inputX, y),
                Size = new Size(inputWidth, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(49, 50, 68),
                ForeColor = Color.FromArgb(205, 214, 244),
                FlatStyle = FlatStyle.Flat
            };
            foreach (var conn in _connections)
                cmbConnection.Items.Add(conn);
            Controls.Add(cmbConnection);
            y += 40;

            AddLabel("Carpeta Export:", 20, y, labelWidth);
            txtOutputFolder = AddTextBox(inputX, y, inputWidth - 40);
            btnBrowse = new Button
            {
                Text = "...",
                Location = new Point(inputX + inputWidth - 35, y),
                Size = new Size(35, 28),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(69, 71, 90),
                ForeColor = Color.FromArgb(205, 214, 244),
                Cursor = Cursors.Hand
            };
            btnBrowse.Click += (s, e) =>
            {
                using var fbd = new FolderBrowserDialog();
                fbd.Description = "Seleccionar carpeta de exportación";
                if (!string.IsNullOrEmpty(txtOutputFolder.Text))
                    fbd.InitialDirectory = txtOutputFolder.Text;
                if (fbd.ShowDialog() == DialogResult.OK)
                    txtOutputFolder.Text = fbd.SelectedPath;
            };
            Controls.Add(btnBrowse);
            y += 60;

            btnSave = CreateButton("💾 Guardar", inputX + 120, y, 100, Color.FromArgb(166, 227, 161));
            btnSave.Click += BtnSave_Click;
            Controls.Add(btnSave);

            btnCancel = CreateButton("Cancelar", inputX + 230, y, 100, Color.FromArgb(243, 139, 168));
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnCancel);
        }

        private void LoadData()
        {
            txtName.Text = _group.Name;
            txtDescription.Text = _group.Description;
            txtOutputFolder.Text = _group.DefaultOutputFolder;

            // Select the matching connection
            for (int i = 0; i < cmbConnection.Items.Count; i++)
            {
                if (((DatabaseConnection)cmbConnection.Items[i]).Id == _group.ConnectionId)
                {
                    cmbConnection.SelectedIndex = i;
                    break;
                }
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("El nombre es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbConnection.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar una conexión.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _group.Name = txtName.Text.Trim();
            _group.Description = txtDescription.Text.Trim();
            _group.ConnectionId = ((DatabaseConnection)cmbConnection.SelectedItem).Id;
            _group.DefaultOutputFolder = txtOutputFolder.Text.Trim();
            DialogResult = DialogResult.OK;
            Close();
        }

        private Label AddLabel(string text, int x, int y, int width)
        {
            var lbl = new Label
            {
                Text = text,
                Location = new Point(x, y + 3),
                Size = new Size(width, 25),
                ForeColor = Color.FromArgb(186, 194, 222)
            };
            Controls.Add(lbl);
            return lbl;
        }

        private TextBox AddTextBox(int x, int y, int width)
        {
            var txt = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 28),
                BackColor = Color.FromArgb(49, 50, 68),
                ForeColor = Color.FromArgb(205, 214, 244),
                BorderStyle = BorderStyle.FixedSingle
            };
            Controls.Add(txt);
            return txt;
        }

        private static Button CreateButton(string text, int x, int y, int width, Color backColor)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = backColor,
                ForeColor = Color.FromArgb(30, 30, 46),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }
    }
}
