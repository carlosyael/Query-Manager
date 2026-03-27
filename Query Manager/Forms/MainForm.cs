using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Query_Manager.Models;
using Query_Manager.Services;

namespace Query_Manager.Forms
{
    public class MainForm : Form
    {
        private AppData _data;
        private CancellationTokenSource? _cts;
        private ThemeColors _theme;

        // Main controls
        private TabControl tabMain;
        private RichTextBox txtLog;
        private ProgressBar progressBar;
        private Label lblStatus;
        private Label lblTitle;
        private Button btnToggleTheme;
        private SplitContainer splitMain;
        private Label lblLog;
        private Panel statusPanel;

        // Groups tab
        private TreeView treeGroups;
        private Button btnNewGroup, btnEditGroup, btnDeleteGroup;
        private Button btnAddQuery, btnEditQuery, btnDeleteQuery;
        private Button btnRunQuery, btnRunGroup, btnCancelExecution;
        private SplitContainer splitGroups;
        private FlowLayoutPanel btnPanelLeft, btnPanelRight, execPanel;
        private Panel rightPanel;

        // Connections tab
        private DataGridView dgvConnections;
        private Button btnNewConn, btnEditConn, btnDeleteConn, btnTestConn;
        private FlowLayoutPanel connBtnPanel;

        // Settings tab
        private TextBox txtDefaultOutputFolder;
        private TextBox txtDefaultEncoding;
        private Button btnBrowseDefaultFolder;
        private Button btnSaveSettings;
        private Panel settingsPanel;
        private Label lblFolder, lblEncoding;

        public MainForm()
        {
            _data = ConfigService.Load();
            _theme = ThemeManager.GetTheme(_data.Settings.Theme);
            InitializeComponents();
            ApplyTheme();
            LoadData();
        }

        private void InitializeComponents()
        {
            // Form setup
            Text = "🗄️ SQL Reporter — Query Manager";
            Size = new Size(1100, 750);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(900, 600);
            Font = new Font("Segoe UI", 10F);

            // Title bar panel
            var titlePanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50
            };
            Controls.Add(titlePanel);

            lblTitle = new Label
            {
                Text = "🗄️ SQL Reporter — Query Manager",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0)
            };
            titlePanel.Controls.Add(lblTitle);

            // Theme toggle button
            btnToggleTheme = new Button
            {
                Text = "🌙",
                Size = new Size(44, 36),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 14F),
                Cursor = Cursors.Hand,
                Dock = DockStyle.Right,
                Margin = new Padding(0, 5, 10, 5)
            };
            btnToggleTheme.FlatAppearance.BorderSize = 0;
            btnToggleTheme.Click += BtnToggleTheme_Click;
            titlePanel.Controls.Add(btnToggleTheme);

            // Main split: top panel (tabs) + bottom panel (log)
            splitMain = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 440,
                Panel1MinSize = 250,
                Panel2MinSize = 120
            };
            Controls.Add(splitMain);
            splitMain.BringToFront();

            // ========== TAB CONTROL ==========
            tabMain = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F),
                DrawMode = TabDrawMode.OwnerDrawFixed,
                SizeMode = TabSizeMode.Fixed,
                ItemSize = new Size(180, 36),
                Padding = new Point(12, 6)
            };
            tabMain.DrawItem += TabMain_DrawItem;
            splitMain.Panel1.Controls.Add(tabMain);

            // --- Tab 1: Groups ---
            var tabGroups = new TabPage("📁 Grupos de Consulta");
            tabMain.TabPages.Add(tabGroups);
            BuildGroupsTab(tabGroups);

            // --- Tab 2: Connections ---
            var tabConnections = new TabPage("🔌 Conexiones");
            tabMain.TabPages.Add(tabConnections);
            BuildConnectionsTab(tabConnections);

            // --- Tab 3: Settings ---
            var tabSettings = new TabPage("⚙ Configuración");
            tabMain.TabPages.Add(tabSettings);
            BuildSettingsTab(tabSettings);

            // ========== LOG PANEL (bottom) ==========
            var logPanel = splitMain.Panel2;

            lblLog = new Label
            {
                Text = "  📋 Log de Ejecución",
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            logPanel.Controls.Add(lblLog);

            txtLog = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                Font = new Font("Cascadia Mono", 9.5F),
                BorderStyle = BorderStyle.None
            };
            logPanel.Controls.Add(txtLog);
            txtLog.BringToFront();

            // Status bar
            statusPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 32,
                Padding = new Padding(10, 3, 10, 3)
            };
            Controls.Add(statusPanel);

            progressBar = new ProgressBar
            {
                Dock = DockStyle.Right,
                Width = 250,
                Style = ProgressBarStyle.Continuous,
                Visible = false
            };
            statusPanel.Controls.Add(progressBar);

            lblStatus = new Label
            {
                Text = "Listo",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9F),
                TextAlign = ContentAlignment.MiddleLeft
            };
            statusPanel.Controls.Add(lblStatus);
        }

        #region Tab Custom Drawing

        private void TabMain_DrawItem(object? sender, DrawItemEventArgs e)
        {
            var tab = tabMain.TabPages[e.Index];
            var bounds = tabMain.GetTabRect(e.Index);
            bool isSelected = (tabMain.SelectedIndex == e.Index);

            Color bgColor = isSelected ? _theme.TabActiveBackground : _theme.TabInactiveBackground;
            Color fgColor = isSelected ? _theme.TabActiveForeground : _theme.TabInactiveForeground;

            using (var bgBrush = new SolidBrush(bgColor))
                e.Graphics.FillRectangle(bgBrush, bounds);

            // Draw subtle bottom border on active tab
            if (isSelected)
            {
                using var pen = new Pen(_theme.AccentBlue, 3);
                e.Graphics.DrawLine(pen, bounds.Left + 4, bounds.Bottom - 1, bounds.Right - 4, bounds.Bottom - 1);
            }

            // Draw text centered
            var textSize = e.Graphics.MeasureString(tab.Text, tabMain.Font);
            float textX = bounds.Left + (bounds.Width - textSize.Width) / 2;
            float textY = bounds.Top + (bounds.Height - textSize.Height) / 2;

            using (var textBrush = new SolidBrush(fgColor))
                e.Graphics.DrawString(tab.Text, tabMain.Font, textBrush, textX, textY);
        }

        #endregion

        #region Theme

        private void BtnToggleTheme_Click(object? sender, EventArgs e)
        {
            bool isDark = _data.Settings.Theme == "Dark";
            _data.Settings.Theme = isDark ? "Light" : "Dark";
            _theme = ThemeManager.GetTheme(_data.Settings.Theme);
            SaveData();
            ApplyTheme();
            RefreshTree(); // Re-apply tree node colors
            RefreshConnectionsGrid();
        }

        private void ApplyTheme()
        {
            SuspendLayout();

            // Form
            BackColor = _theme.FormBackground;
            ForeColor = _theme.TextPrimary;

            // Title
            lblTitle.ForeColor = _theme.AccentTitle;
            lblTitle.BackColor = _theme.FormBackground;
            lblTitle.Parent!.BackColor = _theme.FormBackground;

            // Theme toggle button
            bool isDark = _data.Settings.Theme == "Dark";
            btnToggleTheme.Text = isDark ? "☀️" : "🌙";
            btnToggleTheme.BackColor = _theme.FormBackground;
            btnToggleTheme.ForeColor = _theme.TextPrimary;

            // Split container
            splitMain.BackColor = _theme.FormBackground;

            // Tab pages
            foreach (TabPage tp in tabMain.TabPages)
                tp.BackColor = _theme.PanelBackground;
            tabMain.Invalidate(); // Force redraw of custom tabs

            // Groups panel
            splitGroups.BackColor = _theme.PanelBackground;
            treeGroups.BackColor = _theme.TreeBackground;
            treeGroups.ForeColor = _theme.TextPrimary;
            treeGroups.LineColor = _theme.TextMuted;
            rightPanel.BackColor = _theme.PanelBackground;
            btnPanelLeft.BackColor = _theme.PanelBackground;
            btnPanelRight.BackColor = _theme.PanelBackground;
            execPanel.BackColor = _theme.PanelBackground;

            // Connections grid
            dgvConnections.BackgroundColor = _theme.GridBackground;
            dgvConnections.ForeColor = _theme.TextPrimary;
            dgvConnections.GridColor = _theme.GridLine;
            dgvConnections.ColumnHeadersDefaultCellStyle.BackColor = _theme.GridHeaderBackground;
            dgvConnections.ColumnHeadersDefaultCellStyle.ForeColor = _theme.TextPrimary;
            dgvConnections.ColumnHeadersDefaultCellStyle.SelectionBackColor = _theme.GridSelectionBackground;
            dgvConnections.DefaultCellStyle.BackColor = _theme.GridBackground;
            dgvConnections.DefaultCellStyle.ForeColor = _theme.TextPrimary;
            dgvConnections.DefaultCellStyle.SelectionBackColor = _theme.GridSelectionBackground;
            dgvConnections.DefaultCellStyle.SelectionForeColor = _theme.TextPrimary;
            connBtnPanel.BackColor = _theme.PanelBackground;

            // Settings
            settingsPanel.BackColor = _theme.PanelBackground;
            txtDefaultOutputFolder.BackColor = _theme.InputBackground;
            txtDefaultOutputFolder.ForeColor = _theme.TextPrimary;
            txtDefaultEncoding.BackColor = _theme.InputBackground;
            txtDefaultEncoding.ForeColor = _theme.TextPrimary;
            btnBrowseDefaultFolder.BackColor = _theme.TabBorder;
            btnBrowseDefaultFolder.ForeColor = _theme.TextPrimary;
            lblFolder.ForeColor = _theme.TextSecondary;
            lblEncoding.ForeColor = _theme.TextSecondary;
            btnSaveSettings.BackColor = _theme.AccentGreen;
            btnSaveSettings.ForeColor = _theme.ButtonForeground;

            // Log
            splitMain.Panel2.BackColor = _theme.StatusBarBackground;
            lblLog.ForeColor = _theme.TextSecondary;
            lblLog.BackColor = _theme.StatusBarBackground;
            txtLog.BackColor = _theme.LogBackground;
            txtLog.ForeColor = _theme.TextPrimary;

            // Status bar
            statusPanel.BackColor = _theme.StatusBarBackground;
            lblStatus.ForeColor = _theme.TextSecondary;

            // Buttons keep accent colors, just update foreground
            foreach (var btn in new[] { btnNewGroup, btnEditGroup, btnDeleteGroup,
                btnAddQuery, btnEditQuery, btnDeleteQuery,
                btnRunQuery, btnRunGroup, btnCancelExecution,
                btnNewConn, btnEditConn, btnDeleteConn, btnTestConn })
            {
                btn.ForeColor = _theme.ButtonForeground;
            }

            ResumeLayout();
        }

        #endregion

        #region Groups Tab

        private void BuildGroupsTab(TabPage tab)
        {
            splitGroups = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 350
            };
            tab.Controls.Add(splitGroups);

            // Left: TreeView
            treeGroups = new TreeView
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle,
                FullRowSelect = true,
                HideSelection = false,
                ShowLines = true,
                ShowPlusMinus = true,
                ItemHeight = 26
            };
            treeGroups.AfterSelect += TreeGroups_AfterSelect;
            splitGroups.Panel1.Controls.Add(treeGroups);

            // Left buttons panel
            btnPanelLeft = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 45,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(5)
            };

            btnNewGroup = CreateSmallButton("➕ Grupo", _theme.AccentBlue);
            btnNewGroup.Click += BtnNewGroup_Click;
            btnPanelLeft.Controls.Add(btnNewGroup);

            btnEditGroup = CreateSmallButton("✏️ Editar", _theme.AccentOrange);
            btnEditGroup.Click += BtnEditGroup_Click;
            btnPanelLeft.Controls.Add(btnEditGroup);

            btnDeleteGroup = CreateSmallButton("🗑️ Eliminar", _theme.AccentRed);
            btnDeleteGroup.Click += BtnDeleteGroup_Click;
            btnPanelLeft.Controls.Add(btnDeleteGroup);

            splitGroups.Panel1.Controls.Add(btnPanelLeft);

            // Right: Query detail / action buttons
            rightPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };
            splitGroups.Panel2.Controls.Add(rightPanel);

            btnPanelRight = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 45,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0, 5, 0, 5)
            };

            btnAddQuery = CreateSmallButton("➕ Consulta", _theme.AccentGreen);
            btnAddQuery.Click += BtnAddQuery_Click;
            btnPanelRight.Controls.Add(btnAddQuery);

            btnEditQuery = CreateSmallButton("✏️ Editar", _theme.AccentOrange);
            btnEditQuery.Click += BtnEditQuery_Click;
            btnPanelRight.Controls.Add(btnEditQuery);

            btnDeleteQuery = CreateSmallButton("🗑️ Eliminar", _theme.AccentRed);
            btnDeleteQuery.Click += BtnDeleteQuery_Click;
            btnPanelRight.Controls.Add(btnDeleteQuery);

            rightPanel.Controls.Add(btnPanelRight);

            // Execution buttons
            execPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 50,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0, 5, 0, 5)
            };

            btnRunQuery = CreateSmallButton("▶ Ejecutar Query", _theme.AccentGreen, 140);
            btnRunQuery.Click += BtnRunQuery_Click;
            execPanel.Controls.Add(btnRunQuery);

            btnRunGroup = CreateSmallButton("▶▶ Ejecutar Grupo", _theme.AccentBlue, 150);
            btnRunGroup.Click += BtnRunGroup_Click;
            execPanel.Controls.Add(btnRunGroup);

            btnCancelExecution = CreateSmallButton("⏹ Cancelar", _theme.AccentRed, 110);
            btnCancelExecution.Click += (s, e) => _cts?.Cancel();
            btnCancelExecution.Enabled = false;
            execPanel.Controls.Add(btnCancelExecution);

            rightPanel.Controls.Add(execPanel);
        }

        #endregion

        #region Connections Tab

        private void BuildConnectionsTab(TabPage tab)
        {
            dgvConnections = new DataGridView
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold)
                },
                DefaultCellStyle = new DataGridViewCellStyle(),
                EnableHeadersVisualStyles = false
            };

            dgvConnections.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name = "colName", HeaderText = "Nombre", FillWeight = 25 },
                new DataGridViewTextBoxColumn { Name = "colProvider", HeaderText = "Proveedor", FillWeight = 15 },
                new DataGridViewTextBoxColumn { Name = "colHost", HeaderText = "Host", FillWeight = 25 },
                new DataGridViewTextBoxColumn { Name = "colPort", HeaderText = "Puerto", FillWeight = 10 },
                new DataGridViewTextBoxColumn { Name = "colService", HeaderText = "Service / DB", FillWeight = 25 }
            });
            tab.Controls.Add(dgvConnections);

            connBtnPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 50,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(10, 8, 10, 8)
            };

            btnNewConn = CreateSmallButton("➕ Nueva", _theme.AccentGreen);
            btnNewConn.Click += BtnNewConn_Click;
            connBtnPanel.Controls.Add(btnNewConn);

            btnEditConn = CreateSmallButton("✏️ Editar", _theme.AccentOrange);
            btnEditConn.Click += BtnEditConn_Click;
            connBtnPanel.Controls.Add(btnEditConn);

            btnDeleteConn = CreateSmallButton("🗑️ Eliminar", _theme.AccentRed);
            btnDeleteConn.Click += BtnDeleteConn_Click;
            connBtnPanel.Controls.Add(btnDeleteConn);

            btnTestConn = CreateSmallButton("🔌 Probar", _theme.AccentBlue);
            btnTestConn.Click += BtnTestConn_Click;
            connBtnPanel.Controls.Add(btnTestConn);

            tab.Controls.Add(connBtnPanel);
        }

        #endregion

        #region Settings Tab

        private void BuildSettingsTab(TabPage tab)
        {
            settingsPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(30, 20, 30, 20)
            };
            tab.Controls.Add(settingsPanel);

            int y = 20;

            lblFolder = new Label
            {
                Text = "Carpeta de exportación por defecto:",
                Location = new Point(0, y),
                Size = new Size(300, 25)
            };
            settingsPanel.Controls.Add(lblFolder);
            y += 30;

            txtDefaultOutputFolder = new TextBox
            {
                Location = new Point(0, y),
                Size = new Size(500, 28),
                BorderStyle = BorderStyle.FixedSingle
            };
            settingsPanel.Controls.Add(txtDefaultOutputFolder);

            btnBrowseDefaultFolder = new Button
            {
                Text = "...",
                Location = new Point(510, y),
                Size = new Size(40, 28),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnBrowseDefaultFolder.Click += (s, e) =>
            {
                using var fbd = new FolderBrowserDialog();
                fbd.Description = "Seleccionar carpeta de exportación por defecto";
                if (fbd.ShowDialog() == DialogResult.OK)
                    txtDefaultOutputFolder.Text = fbd.SelectedPath;
            };
            settingsPanel.Controls.Add(btnBrowseDefaultFolder);
            y += 50;

            lblEncoding = new Label
            {
                Text = "Encoding por defecto:",
                Location = new Point(0, y),
                Size = new Size(300, 25)
            };
            settingsPanel.Controls.Add(lblEncoding);
            y += 30;

            txtDefaultEncoding = new TextBox
            {
                Location = new Point(0, y),
                Size = new Size(200, 28),
                BorderStyle = BorderStyle.FixedSingle
            };
            settingsPanel.Controls.Add(txtDefaultEncoding);
            y += 50;

            btnSaveSettings = new Button
            {
                Text = "💾 Guardar Configuración",
                Location = new Point(0, y),
                Size = new Size(220, 40),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSaveSettings.Click += BtnSaveSettings_Click;
            settingsPanel.Controls.Add(btnSaveSettings);
        }

        #endregion

        #region Data Loading

        private void LoadData()
        {
            RefreshTree();
            RefreshConnectionsGrid();
            txtDefaultOutputFolder.Text = _data.Settings.DefaultOutputFolder;
            txtDefaultEncoding.Text = _data.Settings.DefaultEncoding;
        }

        private void RefreshTree()
        {
            treeGroups.Nodes.Clear();
            foreach (var group in _data.Groups)
            {
                var groupNode = new TreeNode($"📁 {group.Name}")
                {
                    Tag = group,
                    ForeColor = _theme.TreeGroupForeground
                };

                var conn = _data.Connections.FirstOrDefault(c => c.Id == group.ConnectionId);
                string connLabel = conn != null ? conn.Name : "(sin conexión)";
                groupNode.ToolTipText = $"Conexión: {connLabel}\n{group.Description}";

                foreach (var query in group.Queries)
                {
                    var icon = query.IsEnabled ? "📄" : "⬜";
                    var queryNode = new TreeNode($"{icon} {query.Name}")
                    {
                        Tag = query,
                        ForeColor = query.IsEnabled
                            ? _theme.TreeQueryEnabledForeground
                            : _theme.TreeQueryDisabledForeground
                    };
                    groupNode.Nodes.Add(queryNode);
                }

                treeGroups.Nodes.Add(groupNode);
            }
            treeGroups.ExpandAll();
        }

        private void RefreshConnectionsGrid()
        {
            dgvConnections.Rows.Clear();
            foreach (var conn in _data.Connections)
            {
                dgvConnections.Rows.Add(
                    conn.Name,
                    conn.Provider,
                    conn.Host,
                    conn.Port,
                    conn.Provider == "Oracle" ? conn.ServiceName : conn.DatabaseName
                );
            }
        }

        private void SaveData()
        {
            ConfigService.Save(_data);
        }

        #endregion

        #region Groups Events

        private void TreeGroups_AfterSelect(object? sender, TreeViewEventArgs e)
        {
            // Update button states if needed
        }

        private QueryGroup? GetSelectedGroup()
        {
            var node = treeGroups.SelectedNode;
            if (node == null) return null;
            if (node.Tag is QueryGroup g) return g;
            if (node.Parent?.Tag is QueryGroup pg) return pg;
            return null;
        }

        private QueryItem? GetSelectedQuery()
        {
            var node = treeGroups.SelectedNode;
            if (node?.Tag is QueryItem q) return q;
            return null;
        }

        private void BtnNewGroup_Click(object? sender, EventArgs e)
        {
            if (_data.Connections.Count == 0)
            {
                MessageBox.Show("Primero debe crear al menos una conexión a base de datos.",
                    "Sin conexiones", MessageBoxButtons.OK, MessageBoxIcon.Information);
                tabMain.SelectedIndex = 1;
                return;
            }

            using var form = new QueryGroupForm(_data.Connections);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                _data.Groups.Add(form.Result);
                SaveData();
                RefreshTree();
            }
        }

        private void BtnEditGroup_Click(object? sender, EventArgs e)
        {
            var group = GetSelectedGroup();
            if (group == null) { ShowSelectMessage("grupo"); return; }

            using var form = new QueryGroupForm(_data.Connections, group);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                var idx = _data.Groups.FindIndex(g => g.Id == group.Id);
                if (idx >= 0)
                {
                    form.Result.Queries = _data.Groups[idx].Queries;
                    _data.Groups[idx] = form.Result;
                }
                SaveData();
                RefreshTree();
            }
        }

        private void BtnDeleteGroup_Click(object? sender, EventArgs e)
        {
            var group = GetSelectedGroup();
            if (group == null) { ShowSelectMessage("grupo"); return; }

            if (MessageBox.Show($"¿Eliminar el grupo \"{group.Name}\" y todas sus consultas?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _data.Groups.RemoveAll(g => g.Id == group.Id);
                SaveData();
                RefreshTree();
            }
        }

        private void BtnAddQuery_Click(object? sender, EventArgs e)
        {
            var group = GetSelectedGroup();
            if (group == null) { ShowSelectMessage("grupo"); return; }

            using var form = new QueryItemForm(group.DefaultOutputFolder);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                group.Queries.Add(form.Result);
                SaveData();
                RefreshTree();
            }
        }

        private void BtnEditQuery_Click(object? sender, EventArgs e)
        {
            var query = GetSelectedQuery();
            var group = GetSelectedGroup();
            if (query == null || group == null) { ShowSelectMessage("consulta"); return; }

            using var form = new QueryItemForm(group.DefaultOutputFolder, query);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                var idx = group.Queries.FindIndex(q => q.Id == query.Id);
                if (idx >= 0) group.Queries[idx] = form.Result;
                SaveData();
                RefreshTree();
            }
        }

        private void BtnDeleteQuery_Click(object? sender, EventArgs e)
        {
            var query = GetSelectedQuery();
            var group = GetSelectedGroup();
            if (query == null || group == null) { ShowSelectMessage("consulta"); return; }

            if (MessageBox.Show($"¿Eliminar la consulta \"{query.Name}\"?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                group.Queries.RemoveAll(q => q.Id == query.Id);
                SaveData();
                RefreshTree();
            }
        }

        #endregion

        #region Execution

        private async void BtnRunQuery_Click(object? sender, EventArgs e)
        {
            var query = GetSelectedQuery();
            var group = GetSelectedGroup();
            if (query == null || group == null) { ShowSelectMessage("consulta"); return; }

            var conn = _data.Connections.FirstOrDefault(c => c.Id == group.ConnectionId);
            if (conn == null)
            {
                MessageBox.Show("El grupo no tiene una conexión válida asignada.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SetExecutionMode(true);
            _cts = new CancellationTokenSource();

            LogMessage($"▶ Ejecutando: {query.Name}...", _theme.AccentBlue);

            var result = await QueryExecutor.ExecuteQueryAsync(conn, query, group.DefaultOutputFolder, _cts.Token);

            if (result.Success)
            {
                LogMessage($"✓ {result.QueryName} — {result.RowCount} filas — {result.Duration.TotalSeconds:F1}s → {result.OutputPath}",
                    _theme.AccentGreen);
            }
            else
            {
                LogMessage($"✗ {result.QueryName} — {result.ErrorMessage}", _theme.AccentRed);
            }

            SetExecutionMode(false);
        }

        private async void BtnRunGroup_Click(object? sender, EventArgs e)
        {
            var group = GetSelectedGroup();
            if (group == null) { ShowSelectMessage("grupo"); return; }

            if (!group.Queries.Any(q => q.IsEnabled))
            {
                MessageBox.Show("El grupo no tiene consultas habilitadas.", "Sin consultas",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var conn = _data.Connections.FirstOrDefault(c => c.Id == group.ConnectionId);
            if (conn == null)
            {
                MessageBox.Show("El grupo no tiene una conexión válida asignada.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SetExecutionMode(true);
            _cts = new CancellationTokenSource();
            int enabledCount = group.Queries.Count(q => q.IsEnabled);
            progressBar.Maximum = enabledCount;
            progressBar.Value = 0;
            progressBar.Visible = true;

            LogMessage($"▶▶ Ejecutando grupo: {group.Name} ({enabledCount} consultas)...",
                _theme.AccentBlue);

            var progress = new Progress<(int current, int total, string queryName)>(p =>
            {
                progressBar.Value = p.current;
                lblStatus.Text = $"Ejecutando {p.current}/{p.total}: {p.queryName}";
            });

            try
            {
                var results = await QueryExecutor.ExecuteGroupAsync(conn, group, progress, _cts.Token);

                int ok = results.Count(r => r.Success);
                int fail = results.Count(r => !r.Success);

                foreach (var result in results)
                {
                    if (result.Success)
                        LogMessage($"  ✓ {result.QueryName} — {result.RowCount} filas — {result.Duration.TotalSeconds:F1}s",
                            _theme.AccentGreen);
                    else
                        LogMessage($"  ✗ {result.QueryName} — {result.ErrorMessage}",
                            _theme.AccentRed);
                }

                LogMessage($"▶▶ Grupo completado: {ok} exitosas, {fail} con error",
                    fail == 0 ? _theme.AccentGreen : _theme.AccentOrange);
            }
            catch (OperationCanceledException)
            {
                LogMessage("⏹ Ejecución cancelada por el usuario.", _theme.AccentOrange);
            }

            progressBar.Visible = false;
            SetExecutionMode(false);
        }

        private void SetExecutionMode(bool running)
        {
            btnRunQuery.Enabled = !running;
            btnRunGroup.Enabled = !running;
            btnCancelExecution.Enabled = running;
            lblStatus.Text = running ? "Ejecutando..." : "Listo";
        }

        #endregion

        #region Connections Events

        private void BtnNewConn_Click(object? sender, EventArgs e)
        {
            using var form = new ConnectionForm();
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                _data.Connections.Add(form.Result);
                SaveData();
                RefreshConnectionsGrid();
            }
        }

        private void BtnEditConn_Click(object? sender, EventArgs e)
        {
            var conn = GetSelectedConnection();
            if (conn == null) { ShowSelectMessage("conexión"); return; }

            using var form = new ConnectionForm(conn);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                var idx = _data.Connections.FindIndex(c => c.Id == conn.Id);
                if (idx >= 0) _data.Connections[idx] = form.Result;
                SaveData();
                RefreshConnectionsGrid();
            }
        }

        private void BtnDeleteConn_Click(object? sender, EventArgs e)
        {
            var conn = GetSelectedConnection();
            if (conn == null) { ShowSelectMessage("conexión"); return; }

            // Check if used by any group
            var usedBy = _data.Groups.Where(g => g.ConnectionId == conn.Id).Select(g => g.Name).ToList();
            if (usedBy.Count > 0)
            {
                MessageBox.Show($"Esta conexión está en uso por los grupos: {string.Join(", ", usedBy)}.\nElimínelos primero.",
                    "No se puede eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"¿Eliminar la conexión \"{conn.Name}\"?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _data.Connections.RemoveAll(c => c.Id == conn.Id);
                SaveData();
                RefreshConnectionsGrid();
            }
        }

        private async void BtnTestConn_Click(object? sender, EventArgs e)
        {
            var conn = GetSelectedConnection();
            if (conn == null) { ShowSelectMessage("conexión"); return; }

            btnTestConn.Enabled = false;
            lblStatus.Text = $"Probando conexión: {conn.Name}...";

            var (success, message) = await ConnectionTester.TestConnectionAsync(conn);

            LogMessage($"🔌 {conn.Name}: {message}",
                success ? _theme.AccentGreen : _theme.AccentRed);

            lblStatus.Text = "Listo";
            btnTestConn.Enabled = true;
        }

        private DatabaseConnection? GetSelectedConnection()
        {
            if (dgvConnections.SelectedRows.Count == 0) return null;
            int index = dgvConnections.SelectedRows[0].Index;
            if (index >= 0 && index < _data.Connections.Count)
                return _data.Connections[index];
            return null;
        }

        #endregion

        #region Settings Events

        private void BtnSaveSettings_Click(object? sender, EventArgs e)
        {
            _data.Settings.DefaultOutputFolder = txtDefaultOutputFolder.Text.Trim();
            _data.Settings.DefaultEncoding = txtDefaultEncoding.Text.Trim();
            SaveData();
            LogMessage("⚙ Configuración guardada.", _theme.AccentGreen);
            MessageBox.Show("Configuración guardada exitosamente.", "Guardado",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        #region Helpers

        private void LogMessage(string message, Color color)
        {
            txtLog.SelectionStart = txtLog.TextLength;
            txtLog.SelectionLength = 0;
            txtLog.SelectionColor = _theme.TextMuted;
            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] ");
            txtLog.SelectionColor = color;
            txtLog.AppendText(message + Environment.NewLine);
            txtLog.ScrollToCaret();
        }

        private static void ShowSelectMessage(string item)
        {
            MessageBox.Show($"Seleccione un {item} primero.", "Seleccione",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private Button CreateSmallButton(string text, Color backColor, int width = 100)
        {
            return new Button
            {
                Text = text,
                Size = new Size(width, 33),
                FlatStyle = FlatStyle.Flat,
                BackColor = backColor,
                ForeColor = _theme.ButtonForeground,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(3)
            };
        }

        #endregion
    }
}
