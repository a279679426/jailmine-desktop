using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Data.SQLite;
using System.Windows.Forms;
using JailMineSystem.Utils;

namespace JailMineSystem.Views
{
    public partial class SettingsForm : Form
    {
        private readonly int _prisonId;
        private readonly string _username;
        private TextBox _oldPasswordTextBox;
        private TextBox _newPasswordTextBox;
        private TextBox _confirmPasswordTextBox;
        private Button _backupButton;
        private Button _changePasswordButton;
        private Label _lastBackupLabel;
        private NumericUpDown _backupIntervalDays;
        private Button _exportLogButton;
        private CheckBox _autoBackupCheckBox;
        private DateTimePicker _logStartDate;
        private DateTimePicker _logEndDate;
        private Label _prisonInfoLabel;

        // 主题颜色配置
        public static class ThemeColors
        {
            public static class Dark
            {
                public static readonly Color Background = Color.FromArgb(30, 41, 59);
                public static readonly Color Control = Color.FromArgb(55, 65, 81);
                public static readonly Color Text = Color.White;
                public static readonly Color Button = Color.FromArgb(37, 99, 235);
            }

            public static class Light
            {
                public static readonly Color Background = Color.FromArgb(203, 213, 225);
                public static readonly Color Control = Color.FromArgb(226, 232, 240);
                public static readonly Color Text = Color.FromArgb(30, 41, 59);
                public static readonly Color Button = Color.FromArgb(37, 99, 235);
            }
        }

        public SettingsForm(int prisonId, string username)
        {
            _prisonId = prisonId;
            _username = username;
            InitializeComponent();
            InitializeUI();
            LoadLastBackupTime();
        }

        private System.Windows.Forms.Timer _autoBackupTimer;

        private void InitializeComponent()
        {
            _autoBackupTimer = new System.Windows.Forms.Timer();
            _autoBackupTimer.Interval = 60000; // 每分钟检查一次
            _autoBackupTimer.Tick += AutoBackupTimer_Tick;

            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Name = "SettingsForm";
            this.Text = "系统设置";
            this.ResumeLayout(false);
        }

        private void InitializeUI()
        {
            // 设置窗体属性
            this.BackColor = Color.FromArgb(30, 41, 59);
            this.ForeColor = Color.White;
            this.Font = new Font("Microsoft YaHei UI", 9F);

            // 创建监狱信息标签
            _prisonInfoLabel = new Label
            {
                Text = "本系统由伊金霍洛监狱提供",
                Font = new Font("Microsoft YaHei UI", 9F),
                ForeColor = Color.FromArgb(156, 163, 175),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Bottom,
                Height = 30
            };

            // 创建密码修改面板
            Panel passwordPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 200,
                Padding = new Padding(20)
            };

            Label oldPasswordLabel = new Label
            {
                Text = "原密码:",
                Location = new Point(20, 30),
                Size = new Size(80, 25)
            };

            _oldPasswordTextBox = new TextBox
            {
                Location = new Point(110, 30),
                Size = new Size(200, 25),
                BackColor = Color.FromArgb(55, 65, 81),
                ForeColor = Color.White,
                UseSystemPasswordChar = true
            };

            Label newPasswordLabel = new Label
            {
                Text = "新密码:",
                Location = new Point(20, 70),
                Size = new Size(80, 25)
            };

            _newPasswordTextBox = new TextBox
            {
                Location = new Point(110, 70),
                Size = new Size(200, 25),
                BackColor = Color.FromArgb(55, 65, 81),
                ForeColor = Color.White,
                UseSystemPasswordChar = true
            };

            Label confirmPasswordLabel = new Label
            {
                Text = "确认密码:",
                Location = new Point(20, 110),
                Size = new Size(80, 25)
            };

            _confirmPasswordTextBox = new TextBox
            {
                Location = new Point(110, 110),
                Size = new Size(200, 25),
                BackColor = Color.FromArgb(55, 65, 81),
                ForeColor = Color.White,
                UseSystemPasswordChar = true
            };

            _changePasswordButton = new Button
            {
                Text = "修改密码",
                Location = new Point(110, 150),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _changePasswordButton.FlatAppearance.BorderSize = 0;
            _changePasswordButton.Click += ChangePasswordButton_Click;

            passwordPanel.Controls.Add(oldPasswordLabel);
            passwordPanel.Controls.Add(_oldPasswordTextBox);
            passwordPanel.Controls.Add(newPasswordLabel);
            passwordPanel.Controls.Add(_newPasswordTextBox);
            passwordPanel.Controls.Add(confirmPasswordLabel);
            passwordPanel.Controls.Add(_confirmPasswordTextBox);
            passwordPanel.Controls.Add(_changePasswordButton);

            // 创建数据库备份面板
            Panel backupPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                Padding = new Padding(20)
            };

            _lastBackupLabel = new Label
            {
                Location = new Point(20, 30),
                Size = new Size(300, 25),
                ForeColor = Color.White
            };

            _backupButton = new Button
            {
                Text = "备份数据库",
                Location = new Point(330, 30),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _backupButton.FlatAppearance.BorderSize = 0;
            _backupButton.Click += BackupButton_Click;

            backupPanel.Controls.Add(_lastBackupLabel);
            backupPanel.Controls.Add(_backupButton);

            // 创建系统日志面板
            Panel logPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 150,
                Padding = new Padding(20)
            };

            Label logLabel = new Label
            {
                Text = "系统日志导出:",
                Location = new Point(20, 30),
                Size = new Size(100, 25)
            };

            _logStartDate = new DateTimePicker
            {
                Location = new Point(130, 30),
                Size = new Size(150, 25),
                Format = DateTimePickerFormat.Short
            };

            Label toLabel = new Label
            {
                Text = "至",
                Location = new Point(290, 30),
                Size = new Size(30, 25),
                TextAlign = ContentAlignment.MiddleCenter
            };

            _logEndDate = new DateTimePicker
            {
                Location = new Point(330, 30),
                Size = new Size(150, 25),
                Format = DateTimePickerFormat.Short
            };

            _exportLogButton = new Button
            {
                Text = "导出日志",
                Location = new Point(470, 30),
                Size = new Size(100, 25),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _exportLogButton.FlatAppearance.BorderSize = 0;
            _exportLogButton.Click += ExportLogButton_Click;

            // 创建自动备份设置
            Label backupIntervalLabel = new Label
            {
                Text = "自动备份设置:",
                Location = new Point(20, 80),
                Size = new Size(100, 25)
            };

            _autoBackupCheckBox = new CheckBox
            {
                Text = "启用自动备份",
                Location = new Point(150, 80),
                Size = new Size(120, 25),
                Checked = true
            };
            _autoBackupCheckBox.CheckedChanged += AutoBackupCheckBox_CheckedChanged;

            Label daysLabel = new Label
            {
                Text = "备份间隔(天):",
                Location = new Point(280, 80),
                Size = new Size(100, 25)
            };

            _backupIntervalDays = new NumericUpDown
            {
                Location = new Point(380, 80),
                Size = new Size(80, 25),
                Minimum = 1,
                Maximum = 30,
                Value = 7
            };

            logPanel.Controls.Add(logLabel);
            logPanel.Controls.Add(_logStartDate);
            logPanel.Controls.Add(toLabel);
            logPanel.Controls.Add(_logEndDate);
            logPanel.Controls.Add(_exportLogButton);
            logPanel.Controls.Add(backupIntervalLabel);
            logPanel.Controls.Add(_autoBackupCheckBox);
            logPanel.Controls.Add(daysLabel);
            logPanel.Controls.Add(_backupIntervalDays);

            // 添加面板到窗体
            this.Controls.Add(logPanel);
            this.Controls.Add(backupPanel);
            this.Controls.Add(passwordPanel);
            this.Controls.Add(_prisonInfoLabel);
        }

        private void LoadLastBackupTime()
        {
            string backupDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backup");
            if (Directory.Exists(backupDir))
            {
                var lastBackup = Directory.GetFiles(backupDir, "*.db")
                    .Select(f => new FileInfo(f))
                    .OrderByDescending(f => f.LastWriteTime)
                    .FirstOrDefault();

                if (lastBackup != null)
                {
                    _lastBackupLabel.Text = $"上次备份时间: {lastBackup.LastWriteTime:yyyy-MM-dd HH:mm:ss}";
                    return;
                }
            }
            _lastBackupLabel.Text = "尚未进行过备份";
        }



        private void ApplyThemeToControl(Control control, dynamic colors)
        {
            if (control is TextBox || control is ComboBox || control is NumericUpDown || control is DateTimePicker)
            {
                control.BackColor = colors.Control;
                control.ForeColor = colors.Text;
            }
            else if (control is Button btn)
            {
                btn.BackColor = colors.Button;
                btn.ForeColor = Color.White;
            }
            else if (control is Panel panel)
            {
                foreach (Control childControl in panel.Controls)
                {
                    ApplyThemeToControl(childControl, colors);
                }
            }
        }

        private void SaveThemePreference(bool isDarkTheme)
        {
            try
            {
                DatabaseManager.Instance.ExecuteNonQuery(
                    "UPDATE administrators SET theme_preference = @theme WHERE username = @username AND prison_id = @prisonId",
                    new Dictionary<string, object>
                    {
                        { "@theme", isDarkTheme ? "dark" : "light" },
                        { "@username", _username },
                        { "@prisonId", _prisonId }
                    }, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存主题偏好设置失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportLogButton_Click(object sender, EventArgs e)
        {
            try
            {
                var startDate = _logStartDate.Value.Date;
                var endDate = _logEndDate.Value.Date.AddDays(1).AddSeconds(-1);

                if (startDate > endDate)
                {
                    MessageBox.Show("开始日期不能大于结束日期", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SaveFileDialog saveDialog = new SaveFileDialog()
                {
                    Filter = "Excel文件|*.xlsx",
                    FileName = $"系统日志_{startDate:yyyyMMdd}-{endDate:yyyyMMdd}.xlsx"
                })
                {
                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        var logExporter = new LogExporter(DatabaseManager.Instance);
                        logExporter.ExportLogs(saveDialog.FileName, startDate, endDate);
                        MessageBox.Show("日志导出成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"导出日志失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChangePasswordButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_oldPasswordTextBox.Text) ||
                string.IsNullOrWhiteSpace(_newPasswordTextBox.Text) ||
                string.IsNullOrWhiteSpace(_confirmPasswordTextBox.Text))
            {
                MessageBox.Show("请填写完整信息！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_newPasswordTextBox.Text != _confirmPasswordTextBox.Text)
            {
                MessageBox.Show("两次输入的新密码不一致！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var result = DatabaseManager.Instance.ExecuteNonQuery(
                    "UPDATE administrators SET password = @newPassword WHERE username = @username AND password = @oldPassword AND prison_id = @prisonId",
                    new Dictionary<string, object>
                    {
                        { "@newPassword", _newPasswordTextBox.Text },
                        { "@username", _username },
                        { "@oldPassword", _oldPasswordTextBox.Text },
                        { "@prisonId", _prisonId }
                    }, null);

                if (result > 0)
                {
                    MessageBox.Show("密码修改成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _oldPasswordTextBox.Clear();
                    _newPasswordTextBox.Clear();
                    _confirmPasswordTextBox.Clear();
                }
                else
                {
                    MessageBox.Show("原密码错误！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"修改密码失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BackupButton_Click(object sender, EventArgs e)
        {
            PerformBackup(true);
        }

        private void PerformBackup(bool showMessage = false)
        {
            try
            {
                string backupDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backup");
                if (!Directory.Exists(backupDir))
                {
                    Directory.CreateDirectory(backupDir);
                }

                string sourceDb = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "main.db");
                string backupDb = Path.Combine(backupDir, $"main_{DateTime.Now:yyyyMMddHHmmss}.db");

                File.Copy(sourceDb, backupDb);
                LoadLastBackupTime();
                if (showMessage)
                {
                    MessageBox.Show("数据库备份成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                if (showMessage)
                {
                    MessageBox.Show($"备份失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void AutoBackupCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            _autoBackupTimer.Enabled = _autoBackupCheckBox.Checked;
            _backupIntervalDays.Enabled = _autoBackupCheckBox.Checked;
        }

        private void AutoBackupTimer_Tick(object sender, EventArgs e)
        {
            if (!_autoBackupCheckBox.Checked) return;

            string backupDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backup");
            if (!Directory.Exists(backupDir)) return;

            var lastBackup = Directory.GetFiles(backupDir, "*.db")
                .Select(f => new FileInfo(f))
                .OrderByDescending(f => f.LastWriteTime)
                .FirstOrDefault();

            if (lastBackup == null || (decimal)(DateTime.Now - lastBackup.LastWriteTime).TotalDays >= _backupIntervalDays.Value)
            {
                PerformBackup();
            }
        }
    }
}
