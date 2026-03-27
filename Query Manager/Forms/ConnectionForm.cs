using System;
using System.Drawing;
using System.Windows.Forms;
using Query_Manager.Models;
using Query_Manager.Services;

namespace Query_Manager.Forms
{
    public class ConnectionForm : Form
    {
        private readonly DatabaseConnection _connection;
        private readonly bool _isEdit;

        private TextBox txtName;
        private ComboBox cmbProvider;
        private TextBox txtHost;
        private TextBox txtPort;
        private TextBox txtServiceName;
        private TextBox txtDatabaseName;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Label lblServiceName;
        private Label lblDatabaseName;
        private Button btnTest;
        private Button btnSave;
        private Button btnCancel;
        private Label lblTestResult;

        public DatabaseConnection Result => _connection;

        public ConnectionForm(DatabaseConnection? existing = null)
        {
            _isEdit = existing != null;
            _connection = existing != null
                ? new DatabaseConnection
                {
                    Id = existing.Id,
                    Name = existing.Name,
                    Provider = existing.Provider,
                    Host = existing.Host,
                    Port = existing.Port,
                    ServiceName = existing.ServiceName,
                    DatabaseName = existing.DatabaseName,
                    Username = existing.Username,
                    Password = existing.Password
                }
                : new DatabaseConnection();

            InitializeComponents();
            LoadData();
        }

        private void InitializeComponents()
        {
            Text = _isEdit ? "Editar Conexión" : "Nueva Conexión";
            Size = new Size(500, 520);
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
            int inputWidth = 310;

            // Name
            AddLabel("Nombre:", 20, y, labelWidth);
            txtName = AddTextBox(inputX, y, inputWidth);
            y += 40;

            // Provider
            AddLabel("Proveedor:", 20, y, labelWidth);
            cmbProvider = new ComboBox
            {
                Location = new Point(inputX, y),
                Size = new Size(inputWidth, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(49, 50, 68),
                ForeColor = Color.FromArgb(205, 214, 244),
                FlatStyle = FlatStyle.Flat
            };
            cmbProvider.Items.AddRange(new[] { "Oracle", "SqlServer" });
            cmbProvider.SelectedIndexChanged += CmbProvider_Changed;
            Controls.Add(cmbProvider);
            y += 40;

            // Host
            AddLabel("Host:", 20, y, labelWidth);
            txtHost = AddTextBox(inputX, y, inputWidth);
            y += 40;

            // Port
            AddLabel("Puerto:", 20, y, labelWidth);
            txtPort = AddTextBox(inputX, y, inputWidth);
            y += 40;

            // Service Name (Oracle)
            lblServiceName = AddLabel("Service Name:", 20, y, labelWidth);
            txtServiceName = AddTextBox(inputX, y, inputWidth);
            y += 40;

            // Database Name (SQL Server)
            lblDatabaseName = AddLabel("Base de Datos:", 20, y, labelWidth);
            txtDatabaseName = AddTextBox(inputX, y, inputWidth);
            y += 40;

            // Username
            AddLabel("Usuario:", 20, y, labelWidth);
            txtUsername = AddTextBox(inputX, y, inputWidth);
            y += 40;

            // Password
            AddLabel("Contraseña:", 20, y, labelWidth);
            txtPassword = AddTextBox(inputX, y, inputWidth);
            txtPassword.UseSystemPasswordChar = true;
            y += 50;

            // Buttons
            btnTest = CreateButton("🔌 Probar", inputX, y, 100, Color.FromArgb(137, 180, 250));
            btnTest.Click += BtnTest_Click;
            Controls.Add(btnTest);

            lblTestResult = new Label
            {
                Location = new Point(inputX + 110, y + 5),
                Size = new Size(200, 25),
                ForeColor = Color.FromArgb(166, 173, 200)
            };
            Controls.Add(lblTestResult);
            y += 45;

            btnSave = CreateButton("💾 Guardar", inputX + 100, y, 100, Color.FromArgb(166, 227, 161));
            btnSave.Click += BtnSave_Click;
            Controls.Add(btnSave);

            btnCancel = CreateButton("Cancelar", inputX + 210, y, 100, Color.FromArgb(243, 139, 168));
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnCancel);
        }

        private void LoadData()
        {
            txtName.Text = _connection.Name;
            cmbProvider.SelectedItem = _connection.Provider;
            txtHost.Text = _connection.Host;
            txtPort.Text = _connection.Port;
            txtServiceName.Text = _connection.ServiceName;
            txtDatabaseName.Text = _connection.DatabaseName;
            txtUsername.Text = _connection.GetDecodedUsername();
            txtPassword.Text = _connection.GetDecodedPassword();
            UpdateProviderVisibility();
        }

        private void CmbProvider_Changed(object? sender, EventArgs e)
        {
            UpdateProviderVisibility();
            if (cmbProvider.SelectedItem?.ToString() == "Oracle")
                txtPort.Text = string.IsNullOrEmpty(txtPort.Text) || txtPort.Text == "1433" ? "1521" : txtPort.Text;
            else
                txtPort.Text = string.IsNullOrEmpty(txtPort.Text) || txtPort.Text == "1521" ? "1433" : txtPort.Text;
        }

        private void UpdateProviderVisibility()
        {
            bool isOracle = cmbProvider.SelectedItem?.ToString() == "Oracle";
            lblServiceName.Visible = txtServiceName.Visible = isOracle;
            lblDatabaseName.Visible = txtDatabaseName.Visible = !isOracle;
        }

        private async void BtnTest_Click(object? sender, EventArgs e)
        {
            SaveToModel();
            btnTest.Enabled = false;
            lblTestResult.Text = "Probando...";
            lblTestResult.ForeColor = Color.FromArgb(250, 179, 135);

            var (success, message) = await ConnectionTester.TestConnectionAsync(_connection);

            lblTestResult.Text = message;
            lblTestResult.ForeColor = success
                ? Color.FromArgb(166, 227, 161)
                : Color.FromArgb(243, 139, 168);
            btnTest.Enabled = true;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("El nombre es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SaveToModel();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void SaveToModel()
        {
            _connection.Name = txtName.Text.Trim();
            _connection.Provider = cmbProvider.SelectedItem?.ToString() ?? "Oracle";
            _connection.Host = txtHost.Text.Trim();
            _connection.Port = txtPort.Text.Trim();
            _connection.ServiceName = txtServiceName.Text.Trim();
            _connection.DatabaseName = txtDatabaseName.Text.Trim();
            _connection.SetEncodedUsername(txtUsername.Text);
            _connection.SetEncodedPassword(txtPassword.Text);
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
