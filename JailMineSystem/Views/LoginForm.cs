using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using JailMineSystem.Models;
using JailMineSystem.Utils;

namespace JailMineSystem.Views
{
    public partial class LoginForm : Form
    {
        private List<Prison> _prisons = new List<Prison>();

        private const string CONFIG_FILE = "config.ini";

        public LoginForm()
        {
            InitializeComponent();
            InitializeUI();
            LoadPrisons();
            LoadSavedCredentials();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Name = "LoginForm";
            this.Text = "监狱管理系统 - 登录";
            this.ResumeLayout(false);
        }

        private void InitializeUI()
        {
            // 设置窗体属性
            this.Text = "监狱管理系统 - 登录";
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.BackColor = Color.FromArgb(30, 41, 59);
            this.ForeColor = Color.White;
            this.Font = new Font("Microsoft YaHei UI", 9F);

            // 创建左侧面板
            Panel leftPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 400,
                BackColor = Color.FromArgb(17, 24, 39, 180),
                Padding = new Padding(20)
            };
            leftPanel.Paint += (s, e) => {
                using var brush = new SolidBrush(Color.FromArgb(30, Color.White));
                e.Graphics.FillRectangle(brush, leftPanel.ClientRectangle);
            };

            // 加载国徽图片
            string emblemPath = Path.Combine(Application.StartupPath, "Assets", "national_emblem.png");
            if (File.Exists(emblemPath))
            {
                // 使用PictureBox显示国徽
                PictureBox emblemPicture = new PictureBox
                {
                    Size = new Size(200, 200),
                    Location = new Point((leftPanel.Width - 200) / 2, 40),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BackColor = Color.Transparent
                };
                Image image = null;
                try
                {
                    using (var stream = new System.IO.FileStream(emblemPath, System.IO.FileMode.Open, System.IO.FileAccess.Read))
                {
                    image = Image.FromStream(stream);
                }
                    emblemPicture.Image = new Bitmap(image);
                }
                finally
                {
                    image?.Dispose();
                }
                leftPanel.Controls.Add(emblemPicture);

                // 添加系统功能说明
                Label descriptionLabel = new Label
                {
                    Text = "智能化监狱管理系统\n\n· 智能化监狱管理\n· 积分奖惩系统\n· 数据统计分析",
                    Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold),
                    ForeColor = Color.White,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Location = new Point((leftPanel.Width - 300) / 2, 220),
                    Size = new Size(300, 200),
                    AutoSize = false,
                    BackColor = Color.Transparent
                };
                descriptionLabel.UseMnemonic = false;
                leftPanel.Controls.Add(descriptionLabel);
            }

            // 创建右侧登录面板
            Panel rightPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 41, 59, 180),
                Padding = new Padding(40)
            };
            rightPanel.Paint += (s, e) => {
                SolidBrush brush = null;
                try
                {
                    brush = new SolidBrush(Color.FromArgb(20, Color.White));
                    e.Graphics.FillRectangle(brush, rightPanel.ClientRectangle);
                }
                finally
                {
                    brush?.Dispose();
                }
            };

            // 创建标题标签
            Label titleLabel = new Label
            {
                Text = "监狱管理信息系统",
                Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 50
            };

            // 创建登录表单面板
            Panel formPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 40, 20, 20)
            };

            // 创建监狱选择下拉框
            Label prisonLabel = new Label
            {
                Text = "选择监狱:",
                ForeColor = Color.White,
                Height = 25,
                Width = 100,
                Location = new Point(20, 20)
            };

            ComboBox prisonComboBox = new ComboBox
            {
                Name = "prisonComboBox",
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 250,
                Height = 30,
                Location = new Point(20, 50),
                BackColor = Color.FromArgb(55, 65, 81),
                ForeColor = Color.White
            };

            // 创建用户名输入框
            Label usernameLabel = new Label
            {
                Text = "用户名:",
                ForeColor = Color.White,
                Height = 25,
                Width = 100,
                Location = new Point(20, 90)
            };

            TextBox usernameTextBox = new TextBox
            {
                Name = "usernameTextBox",
                Width = 250,
                Height = 30,
                Location = new Point(20, 120),
                BackColor = Color.FromArgb(55, 65, 81),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // 创建密码输入框
            Label passwordLabel = new Label
            {
                Text = "密码:",
                ForeColor = Color.White,
                Height = 25,
                Width = 100,
                Location = new Point(20, 160)
            };

            TextBox passwordTextBox = new TextBox
            {
                Name = "passwordTextBox",
                Width = 250,
                Height = 30,
                Location = new Point(20, 190),
                BackColor = Color.FromArgb(55, 65, 81),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                PasswordChar = '•'
            };

            // 创建记住密码复选框
            CheckBox rememberCheckBox = new CheckBox
            {
                Name = "rememberCheckBox",
                Text = "记住密码",
                ForeColor = Color.White,
                Location = new Point(20, 290),
                Width = 100,
                Height = 20
            };

            // 创建登录按钮
            Button loginButton = new Button
            {
                Name = "loginButton",
                Text = "登录",
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                Width = 250,
                Height = 40,
                Location = new Point(20, 240),
                FlatStyle = FlatStyle.Flat
            };
            loginButton.FlatAppearance.BorderSize = 0;
            loginButton.Click += LoginButton_Click;

            // 为密码框添加回车事件
            passwordTextBox.KeyPress += (s, e) => {
                if (e.KeyChar == (char)Keys.Enter)
                {
                    e.Handled = true;
                    LoginButton_Click(loginButton, EventArgs.Empty);
                }
            };

            // 添加控件到表单面板
            formPanel.Controls.Add(prisonLabel);
            formPanel.Controls.Add(prisonComboBox);
            formPanel.Controls.Add(usernameLabel);
            formPanel.Controls.Add(usernameTextBox);
            formPanel.Controls.Add(passwordLabel);
            formPanel.Controls.Add(passwordTextBox);
            formPanel.Controls.Add(rememberCheckBox);
            formPanel.Controls.Add(loginButton);

            // 创建版权信息标签
            Label copyrightLabel = new Label
            {
                Text = "本系统由伊金霍洛监狱提供 版本号: v1.0",
                ForeColor = Color.FromArgb(156, 163, 175),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Bottom,
                Height = 30
            };

            // 添加控件到右侧面板
            rightPanel.Controls.Add(formPanel);
            rightPanel.Controls.Add(titleLabel);
            rightPanel.Controls.Add(copyrightLabel);

            // 添加系统提供方信息
            Label providerLabel = new Label
            {
                Text = "本系统由伊金霍洛监狱提供",
                Font = new Font("Microsoft YaHei UI", 9F),
                ForeColor = Color.FromArgb(156, 163, 175),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Bottom,
                Height = 100,
                BackColor = Color.Transparent
            };
            leftPanel.Controls.Add(providerLabel);

            // 添加面板到窗体
            this.Controls.Add(rightPanel);
            this.Controls.Add(leftPanel);
        }

        private void LoadPrisons()
        {
            // 初始化主数据库连接
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            if (!Directory.Exists(dbPath))
            {
                Directory.CreateDirectory(dbPath);
            }

            string mainDbFile = Path.Combine(dbPath, "main.db");
            bool isNewDb = !File.Exists(mainDbFile);

            using (var connection = new System.Data.SQLite.SQLiteConnection($"Data Source={mainDbFile};Version=3;"))
            {
                connection.Open();

                

                // 查询所有监狱
                using (var command = new System.Data.SQLite.SQLiteCommand("SELECT id, name, address, capacity FROM prisons;", connection))
                using (var reader = command.ExecuteReader())
                {
                    _prisons.Clear();
                    while (reader.Read())
                    {
                        _prisons.Add(new Prison
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Address = reader.GetString(2),
                            Capacity = reader.GetInt32(3)
                        });
                    }
                }
            }

            // 更新监狱下拉框
            var prisonComboBox = this.Controls.Find("prisonComboBox", true).FirstOrDefault() as ComboBox;
            if (prisonComboBox != null)
            {
                prisonComboBox.DataSource = null;
                prisonComboBox.DisplayMember = "Name";
                prisonComboBox.ValueMember = "Id";
                prisonComboBox.DataSource = _prisons;
            }
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            var prisonComboBox = this.Controls.Find("prisonComboBox", true).FirstOrDefault() as ComboBox;
            var usernameTextBox = this.Controls.Find("usernameTextBox", true).FirstOrDefault() as TextBox;
            var passwordTextBox = this.Controls.Find("passwordTextBox", true).FirstOrDefault() as TextBox;

            if (prisonComboBox == null || usernameTextBox == null || passwordTextBox == null)
                return;

            string username = usernameTextBox.Text.Trim();
            string password = passwordTextBox.Text.Trim();
            int prisonId = (prisonComboBox.SelectedItem as Prison)?.Id ?? 0;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || prisonId <= 0)
            {
                MessageBox.Show("请输入用户名和密码，并选择监狱！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 验证用户名和密码
            string mainDbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "main.db");
            using (var connection = new System.Data.SQLite.SQLiteConnection($"Data Source={mainDbPath};Version=3;"))
            {
                connection.Open();
                using (var command = new System.Data.SQLite.SQLiteCommand(
                    "SELECT id, is_super_admin FROM administrators WHERE username = @username AND password = @password AND prison_id = @prisonId;", connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@password", password);
                    command.Parameters.AddWithValue("@prisonId", prisonId);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int adminId = reader.GetInt32(0);
                            int isSuperAdmin = reader.GetInt32(1);

                            // 更新最后登录时间
                            using (var updateCommand = new System.Data.SQLite.SQLiteCommand(
                                "UPDATE administrators SET last_login_time = datetime('now') WHERE id = @id;", connection))
                            {
                                updateCommand.Parameters.AddWithValue("@id", adminId);
                                updateCommand.ExecuteNonQuery();
                            }

                            // 初始化当前监狱的数据库
                            if (DatabaseManager.Instance.InitializeDatabase(prisonId))
                            {
                                // 保存登录信息
                                var rememberCheckBox = this.Controls.Find("rememberCheckBox", true).FirstOrDefault() as CheckBox;
                                if (rememberCheckBox != null && rememberCheckBox.Checked)
                                {
                                    SaveCredentials(username, password, prisonId);
                                }
                                else
                                {
                                    // 如果未勾选记住密码，则清除保存的信息
                                    File.Delete(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, CONFIG_FILE));
                                }

                                MessageBox.Show("登录成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                
                                // 打开主窗体
                                var mainForm = new MainForm(prisonId, username, isSuperAdmin == 1 ? 1 : 0);
                                mainForm.FormClosed += (s, args) => this.Show();
                                mainForm.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("初始化数据库失败！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                            MessageBox.Show("用户名或密码错误！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void SaveCredentials(string username, string password, int prisonId)
        {
            string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, CONFIG_FILE);
            File.WriteAllText(configPath, $"{username}\n{password}\n{prisonId}");
        }

        private void LoadSavedCredentials()
        {
            string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, CONFIG_FILE);
            if (File.Exists(configPath))
            {
                string[] lines = File.ReadAllLines(configPath);
                if (lines.Length >= 3)
                {
                    var usernameTextBox = this.Controls.Find("usernameTextBox", true).FirstOrDefault() as TextBox;
                    var passwordTextBox = this.Controls.Find("passwordTextBox", true).FirstOrDefault() as TextBox;
                    var prisonComboBox = this.Controls.Find("prisonComboBox", true).FirstOrDefault() as ComboBox;
                    var rememberCheckBox = this.Controls.Find("rememberCheckBox", true).FirstOrDefault() as CheckBox;

                    if (usernameTextBox != null && passwordTextBox != null && 
                        prisonComboBox != null && rememberCheckBox != null)
                    {
                        usernameTextBox.Text = lines[0];
                        passwordTextBox.Text = lines[1];
                        int prisonId;
                        if (int.TryParse(lines[2], out prisonId))
                        {
                            var prison = _prisons.FirstOrDefault(p => p.Id == prisonId);
                            if (prison != null)
                            {
                                prisonComboBox.SelectedItem = prison;
                            }
                        }
                        rememberCheckBox.Checked = true;
                    }
                }
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            Application.Exit();
        }
    }
}
