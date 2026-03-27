using System;
using System.Drawing;
using System.Windows.Forms;
using Query_Manager.Models;

namespace Query_Manager.Forms
{
    public class QueryItemForm : Form
    {
        private readonly QueryItem _queryItem;
        private readonly string _groupDefaultFolder;
        private readonly bool _isEdit;

        private TextBox txtName;
        private TextBox txtSqlFile;
        private Button btnBrowseSql;
        private TextBox txtOutputFile;
        private Button btnBrowseOutput;
        private CheckBox chkEnabled;
        private Button btnSave;
        private Button btnCancel;

        public QueryItem Result => _queryItem;

        public QueryItemForm(string groupDefaultFolder, QueryItem? existing = null)
        {
            _groupDefaultFolder = groupDefaultFolder;
            _isEdit = existing != null;
            _queryItem = existing != null
                ? new QueryItem
                {
                    Id = existing.Id,
                    Name = existing.Name,
                    SqlFilePath = existing.SqlFilePath,
                    OutputFilePath = existing.OutputFilePath,
                    IsEnabled = existing.IsEnabled
                }
                : new QueryItem();

            InitializeComponents();
            LoadData();
        }

        private void InitializeComponents()
        {
            Text = _isEdit ? "Editar Consulta" : "Nueva Consulta";
            Size = new Size(560, 330);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(30, 30, 46);
            ForeColor = Color.FromArgb(205, 214, 244);
            Font = new Font("Segoe UI", 10F);

            int y = 20;
            int labelWidth = 140;
            int inputX = 160;
            int inputWidth = 350;

            // Name
            AddLabel("Nombre:", 20, y, labelWidth);
            txtName = AddTextBox(inputX, y, inputWidth);
            y += 40;

            // SQL File
            AddLabel("Archivo .sql:", 20, y, labelWidth);
            txtSqlFile = AddTextBox(inputX, y, inputWidth - 45);
            btnBrowseSql = new Button
            {
                Text = "...",
                Location = new Point(inputX + inputWidth - 40, y),
                Size = new Size(40, 28),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(69, 71, 90),
                ForeColor = Color.FromArgb(205, 214, 244),
                Cursor = Cursors.Hand
            };
            btnBrowseSql.Click += (s, e) =>
            {
                using var ofd = new OpenFileDialog();
                ofd.Title = "Seleccionar archivo SQL";
                ofd.Filter = "SQL Files (*.sql)|*.sql|All Files (*.*)|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtSqlFile.Text = ofd.FileName;
                    if (string.IsNullOrWhiteSpace(txtName.Text))
                        txtName.Text = System.IO.Path.GetFileNameWithoutExtension(ofd.FileName);
                }
            };
            Controls.Add(btnBrowseSql);
            y += 40;

            // Output File
            AddLabel("Exportar a (.xlsx):", 20, y, labelWidth);
            txtOutputFile = AddTextBox(inputX, y, inputWidth - 45);
            btnBrowseOutput = new Button
            {
                Text = "...",
                Location = new Point(inputX + inputWidth - 40, y),
                Size = new Size(40, 28),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(69, 71, 90),
                ForeColor = Color.FromArgb(205, 214, 244),
                Cursor = Cursors.Hand
            };
            btnBrowseOutput.Click += (s, e) =>
            {
                using var sfd = new SaveFileDialog();
                sfd.Title = "¿Dónde guardar el Excel?";
                sfd.Filter = "Excel Files (*.xlsx)|*.xlsx";
                sfd.FileName = $"{txtName.Text}.xlsx";
                if (!string.IsNullOrEmpty(_groupDefaultFolder))
                    sfd.InitialDirectory = _groupDefaultFolder;
                if (sfd.ShowDialog() == DialogResult.OK)
                    txtOutputFile.Text = sfd.FileName;
            };
            Controls.Add(btnBrowseOutput);
            y += 40;

            // Enabled
            chkEnabled = new CheckBox
            {
                Text = "Habilitada",
                Location = new Point(inputX, y),
                Size = new Size(200, 25),
                ForeColor = Color.FromArgb(205, 214, 244),
                Checked = true
            };
            Controls.Add(chkEnabled);
            y += 50;

            // Buttons
            btnSave = CreateButton("💾 Guardar", inputX + 140, y, 100, Color.FromArgb(166, 227, 161));
            btnSave.Click += BtnSave_Click;
            Controls.Add(btnSave);

            btnCancel = CreateButton("Cancelar", inputX + 250, y, 100, Color.FromArgb(243, 139, 168));
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnCancel);
        }

        private void LoadData()
        {
            txtName.Text = _queryItem.Name;
            txtSqlFile.Text = _queryItem.SqlFilePath;
            txtOutputFile.Text = _queryItem.OutputFilePath;
            chkEnabled.Checked = _queryItem.IsEnabled;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("El nombre es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtSqlFile.Text))
            {
                MessageBox.Show("Debe seleccionar un archivo .sql.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _queryItem.Name = txtName.Text.Trim();
            _queryItem.SqlFilePath = txtSqlFile.Text.Trim();
            _queryItem.OutputFilePath = txtOutputFile.Text.Trim();
            _queryItem.IsEnabled = chkEnabled.Checked;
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
