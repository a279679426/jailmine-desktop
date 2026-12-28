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
    public partial class MainForm : Form
    {
        private int _prisonId;
        private string _username;
        private int _isSuperAdmin;
        private Prison _currentPrison;
        private Panel _contentPanel;
        private Button _activeButton;
        private Label titleLabel;

        public MainForm(int prisonId, string username, int isSuperAdmin)
        {
            _prisonId = prisonId;
            _username = username;
            _isSuperAdmin = isSuperAdmin;
            InitializeComponent();
            InitializeUI();
            LoadPrisonInfo();
            // 默认显示首页
            ShowDashboard();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "监狱管理系统";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MainForm_FormClosed);
            this.ResumeLayout(false);
        }

        private Image LoadImage(string path)
        {
            Image image = null;
            try
            {
                using (var stream = new System.IO.FileStream(path, System.IO.FileMode.Open, System.IO.FileAccess.Read))
                {
                    image = Image.FromStream(stream);
                }
                return image;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载图片失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        private void InitializeUI()
        {
            // 设置窗体属性
            this.BackColor = Color.FromArgb(30, 41, 59);
            this.ForeColor = Color.White;
            this.Font = new Font("Microsoft YaHei UI", 9F);
            GlassEffect.ApplyGlassEffect(this);

            // 创建左侧导航面板
            Panel navPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = Color.FromArgb(17, 24, 39),
                Padding = new Padding(10)
            };

            // 创建Logo和标题
            Panel logoPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 160,
                BackColor = Color.FromArgb(17, 24, 39)
            };

            // 加载国徽
            string emblemPath = Path.Combine(Application.StartupPath, "Assets", "national_emblem2.png");
            if (File.Exists(emblemPath))
            {
                PictureBox emblemPicture = new PictureBox
                {
                    Size = new Size(80, 80),
                    Location = new Point((logoPanel.Width - 80) / 2, 20),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Image = LoadImage(emblemPath),
                    BackColor = Color.Transparent
                };
                logoPanel.Controls.Add(emblemPicture);
            }

            // 加载Logo
            string logoPath = Path.Combine(Application.StartupPath, "Assets", "logo.svg");
            if (File.Exists(logoPath))
            {
                PictureBox logoPicture = new PictureBox
                {
                    Size = new Size(60, 60),
                    Location = new Point(10, 20),
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    Image = LoadImage(logoPath)
                };
                logoPanel.Controls.Add(logoPicture);
            }

            // 添加系统标题
            Label titleLabel = new Label
            {
                Text = "监狱管理系统",
                Font = new Font("Microsoft YaHei UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point((logoPanel.Width - 180) / 2, 100),
                Size = new Size(180, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };
            logoPanel.Controls.Add(titleLabel);

            // 添加导航按钮
            FlowLayoutPanel navButtonsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(10, 20, 10, 10)
            };

            // 创建导航按钮
            Button dashboardButton = CreateNavButton("主页", "home");
            Button dataManageButton = CreateNavButton("数据管理", "data");
            Button scoreOperationButton = CreateNavButton("积分操作", "score");
            Button consumeButton = CreateNavButton("消费申请", "consume");
            Button rankButton = CreateNavButton("积分排名", "rank");
            Button settingsButton = CreateNavButton("系统设置", "settings");

            // 添加按钮点击事件
            dashboardButton.Click += (s, e) => { ActivateButton(dashboardButton); ShowDashboard(); };
            dataManageButton.Click += (s, e) => { ActivateButton(dataManageButton); ShowDataManagement(); };
            scoreOperationButton.Click += (s, e) => { ActivateButton(scoreOperationButton); ShowScoreOperation(); };
            consumeButton.Click += (s, e) => { ActivateButton(consumeButton); ShowConsume(); };
            rankButton.Click += (s, e) => { ActivateButton(rankButton); ShowRank(); };
            settingsButton.Click += (s, e) => { ActivateButton(settingsButton); ShowSettings(); };

            // 添加按钮到导航面板
            navButtonsPanel.Controls.Add(dashboardButton);
            navButtonsPanel.Controls.Add(dataManageButton);
            navButtonsPanel.Controls.Add(scoreOperationButton);
            navButtonsPanel.Controls.Add(consumeButton);
            navButtonsPanel.Controls.Add(rankButton);
            navButtonsPanel.Controls.Add(settingsButton);

            // 添加用户信息面板
            Panel userInfoPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 80,
                BackColor = Color.FromArgb(17, 24, 39),
                Padding = new Padding(10)
            };

            // 添加用户信息
            Label userLabel = new Label
            {
                Text = $"用户: {_username}",
                ForeColor = Color.White,
                Location = new Point(10, 10),
                Size = new Size(180, 20)
            };
            userInfoPanel.Controls.Add(userLabel);

            // 添加退出按钮
            Button logoutButton = new Button
            {
                Text = "退出登录",
                ForeColor = Color.White,
                BackColor = Color.FromArgb(220, 38, 38),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(10, 40),
                Size = new Size(180, 30)
            };
            logoutButton.FlatAppearance.BorderSize = 0;
            logoutButton.Click += LogoutButton_Click;
            userInfoPanel.Controls.Add(logoutButton);

            // 添加到导航面板
            navPanel.Controls.Add(navButtonsPanel);
            navPanel.Controls.Add(logoPanel);
            navPanel.Controls.Add(userInfoPanel);

            // 创建内容面板
            _contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 41, 59),
                Padding = new Padding(20)
            };

            // 添加面板到窗体
            this.Controls.Add(_contentPanel);
            this.Controls.Add(navPanel);
        }

        private Button CreateNavButton(string text, string iconName)
        {
            Button button = new Button
            {
                Text = text,
                TextAlign = ContentAlignment.MiddleLeft,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(180, 45),
                Font = new Font("Microsoft YaHei UI", 10F),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(17, 24, 39),
                ImageAlign = ContentAlignment.MiddleLeft,
                TextImageRelation = TextImageRelation.ImageBeforeText,
                Padding = new Padding(10, 0, 0, 0),
                Margin = new Padding(0, 5, 0, 5)
            };
            button.FlatAppearance.BorderSize = 0;

            // 加载图标
            // 注意：这里需要从SVG中提取特定的图标，实际实现可能需要使用专门的SVG库
            // 这里简化处理，假设已经有对应的图标文件
            string iconPath = Path.Combine(Application.StartupPath, "Assets", "icons.svg");
            if (File.Exists(iconPath))
            {
                // 实际项目中，应该使用SVG库来提取特定ID的图标
                // 这里简化处理，使用整个SVG文件
                try
                {
                    button.Image = LoadImage(iconPath);
                    button.ImageAlign = ContentAlignment.MiddleLeft;
                }
                catch { /* 忽略图标加载错误 */ }
            }

            return button;
        }

        private void ActivateButton(Button button)
        {
            if (_activeButton != null)
            {
                _activeButton.BackColor = Color.FromArgb(17, 24, 39);
            }

            button.BackColor = Color.FromArgb(37, 99, 235);
            _activeButton = button;
        }

        private void LoadPrisonInfo()
        {
            string mainDbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "prisons_1.db");
            using (var connection = new System.Data.SQLite.SQLiteConnection($"Data Source={mainDbPath};Version=3;"))
            {
                connection.Open();
                using (var command = new System.Data.SQLite.SQLiteCommand(
                    "SELECT id, name, address, capacity FROM prisons WHERE id = @prisonId;", connection))
                {
                    command.Parameters.AddWithValue("@prisonId", _prisonId);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            _currentPrison = new Prison
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Address = reader.GetString(2),
                                Capacity = reader.GetInt32(3)
                            };
                        }
                    }
                }
            }

            // 更新窗体标题
            if (_currentPrison != null)
            {
                this.Text = $"监狱管理系统 - {_currentPrison.Name}";
            }
        }

        private void ClearContent()
        {
            _contentPanel.Controls.Clear();
        }

        #region 功能模块

        private void ShowDashboard()
        {
            ClearContent();

            // 创建标题
            Label titleLabel = new Label
            {
                Text = "数据概览",
                Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Top,
                Height = 40
            };

            // 创建监狱信息面板
            Panel prisonInfoPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                Margin = new Padding(0, 10, 0, 10),
                Padding = new Padding(10),
                BackColor = Color.FromArgb(37, 99, 235)
            };

            Label prisonNameLabel = new Label
            {
                Text = $"当前监狱: {_currentPrison?.Name}",
                Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(10, 10),
                Size = new Size(400, 25)
            };

            Label prisonAddressLabel = new Label
            {
                Text = $"地址: {_currentPrison?.Address}",
                Font = new Font("Microsoft YaHei UI", 10F),
                ForeColor = Color.White,
                Location = new Point(10, 40),
                Size = new Size(400, 20)
            };

            Label prisonCapacityLabel = new Label
            {
                Text = $"容量: {_currentPrison?.Capacity}人",
                Font = new Font("Microsoft YaHei UI", 10F),
                ForeColor = Color.White,
                Location = new Point(400, 40),
                Size = new Size(200, 20)
            };

            prisonInfoPanel.Controls.Add(prisonNameLabel);
            prisonInfoPanel.Controls.Add(prisonAddressLabel);
            prisonInfoPanel.Controls.Add(prisonCapacityLabel);

            // 创建统计信息面板
            TableLayoutPanel statsPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 2,
                Padding = new Padding(10),
                CellBorderStyle = TableLayoutPanelCellBorderStyle.Single
            };

            // 添加统计卡片
            statsPanel.Controls.Add(CreateStatsCard("犯人总数", GetPrisonerCount().ToString(), Color.FromArgb(59, 130, 246)), 0, 0);
            statsPanel.Controls.Add(CreateStatsCard("民警总数", GetStaffCount().ToString(), Color.FromArgb(16, 185, 129)), 1, 0);
            statsPanel.Controls.Add(CreateStatsCard("娱乐项目数", GetEntertainmentItemCount().ToString(), Color.FromArgb(245, 158, 11)), 2, 0);
            statsPanel.Controls.Add(CreateStatsCard("透支犯人数", GetOverdraftPrisonerCount().ToString(), Color.FromArgb(239, 68, 68)), 0, 1);
            statsPanel.Controls.Add(CreateStatsCard("本月积分变更", GetMonthlyScoreChangeCount().ToString(), Color.FromArgb(139, 92, 246)), 1, 1);
            statsPanel.Controls.Add(CreateStatsCard("本月消费次数", GetMonthlyConsumeCount().ToString(), Color.FromArgb(236, 72, 153)), 2, 1);

            // 设置列宽和行高
            statsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            statsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            statsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            statsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            statsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            // 添加控件到内容面板
            _contentPanel.Controls.Add(statsPanel);
            _contentPanel.Controls.Add(prisonInfoPanel);
            _contentPanel.Controls.Add(titleLabel);
        }

        private Panel CreateStatsCard(string title, string value, Color color)
        {
            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 41, 59),
                Margin = new Padding(10),
                Padding = new Padding(15)
            };

            Label titleLabel = new Label
            {
                Text = title,
                Font = new Font("Microsoft YaHei UI", 10F),
                ForeColor = Color.White,
                Dock = DockStyle.Top,
                Height = 25
            };

            Label valueLabel = new Label
            {
                Text = value,
                Font = new Font("Microsoft YaHei UI", 24F, FontStyle.Bold),
                ForeColor = color,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            card.Controls.Add(valueLabel);
            card.Controls.Add(titleLabel);

            return card;
        }

        private void ShowDataManagement()
        {
            ClearContent();

            // 创建数据管理窗体
            var dataManagementForm = new DataManagementForm(_prisonId, _isSuperAdmin)
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };

            // 添加控件到内容面板
            _contentPanel.Controls.Add(dataManagementForm);
            dataManagementForm.Show();

            // 创建选项卡控件
            TabControl tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Appearance = TabAppearance.FlatButtons,
                ItemSize = new Size(100, 40),
                Font = new Font("Microsoft YaHei UI", 10F),
                Padding = new Point(10, 10)
            };

            // 自定义选项卡样式
            tabControl.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabControl.DrawItem += (sender, e) =>
            {
                Graphics g = e.Graphics;
                TabPage page = tabControl.TabPages[e.Index];
                Rectangle bounds = tabControl.GetTabRect(e.Index);

                // 绘制背景
                if (tabControl.SelectedIndex == e.Index)
                {
                    g.FillRectangle(new SolidBrush(Color.FromArgb(37, 99, 235)), bounds);
                }
                else
                {
                    g.FillRectangle(new SolidBrush(Color.FromArgb(30, 41, 59)), bounds);
                }

                // 绘制文本
                StringFormat stringFormat = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                g.DrawString(page.Text, e.Font, Brushes.White, bounds, stringFormat);
            };

            // 创建选项卡页面
            TabPage prisonTab = new TabPage("监狱管理");
            TabPage adminTab = new TabPage("管理员管理");
            TabPage prisonerTab = new TabPage("犯人管理");
            TabPage staffTab = new TabPage("民警管理");
            TabPage entertainmentTab = new TabPage("娱乐项目管理");

            // 设置选项卡页面样式
            prisonTab.BackColor = Color.FromArgb(30, 41, 59);
            adminTab.BackColor = Color.FromArgb(30, 41, 59);
            prisonerTab.BackColor = Color.FromArgb(30, 41, 59);
            staffTab.BackColor = Color.FromArgb(30, 41, 59);
            entertainmentTab.BackColor = Color.FromArgb(30, 41, 59);

            // 添加选项卡页面到选项卡控件
            tabControl.TabPages.Add(prisonTab);
            tabControl.TabPages.Add(adminTab);
            tabControl.TabPages.Add(prisonerTab);
            tabControl.TabPages.Add(staffTab);
            tabControl.TabPages.Add(entertainmentTab);

            // TODO: 实现各个选项卡页面的内容

            // 添加控件到内容面板
            _contentPanel.Controls.Add(tabControl);
            _contentPanel.Controls.Add(titleLabel);
        }

        private void ShowScoreOperation()
        {
            ClearContent();

            // 创建标题
            Label titleLabel = new Label
            {
                Text = "积分操作",
                Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Top,
                Height = 40
            };

            // 创建积分操作窗体
            var scoreOperationForm = new ScoreOperationForm(_prisonId)
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };

            // 添加控件到内容面板
            _contentPanel.Controls.Add(scoreOperationForm);
            _contentPanel.Controls.Add(titleLabel);
            scoreOperationForm.Show();
        }

        private void ShowConsume()
        {
            ClearContent();

            // 创建标题
            Label titleLabel = new Label
            {
                Text = "消费申请",
                Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Top,
                Height = 40
            };

            // 创建消费申请窗体
            var consumeForm = new ConsumeForm(_prisonId)
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };

            // 添加控件到内容面板
            _contentPanel.Controls.Add(consumeForm);
            _contentPanel.Controls.Add(titleLabel);
            consumeForm.Show();
        }

        private void ShowRank()
        {
            ClearContent();

            // 创建标题
            Label titleLabel = new Label
            {
                Text = "积分排名",
                Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Top,
                Height = 40
            };

            // 创建积分排名窗体
            var scoreRankForm = new ScoreRankForm(_prisonId)
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };

            // 添加控件到内容面板
            _contentPanel.Controls.Add(scoreRankForm);
            _contentPanel.Controls.Add(titleLabel);
            scoreRankForm.Show();
        }

        private void ShowSettings()
        {
            ClearContent();

            // 创建标题
            Label titleLabel = new Label
            {
                Text = "系统设置",
                Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Top,
                Height = 40
            };

            // 创建系统设置窗体
            var settingsForm = new SettingsForm(_prisonId, _username)
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };

            // 添加控件到内容面板
            _contentPanel.Controls.Add(settingsForm);
            _contentPanel.Controls.Add(titleLabel);
            settingsForm.Show();
        }

        #endregion

        #region 辅助方法

        private int GetPrisonerCount()
        {
            var result = DatabaseManager.Instance.ExecuteScalar("SELECT COUNT(*) FROM prisoners WHERE prison_id = @prisonId",
                new Dictionary<string, object> { { "@prisonId", _prisonId } });
            return Convert.ToInt32(result ?? 0);
        }

        private int GetStaffCount()
        {
            var result = DatabaseManager.Instance.ExecuteScalar("SELECT COUNT(*) FROM staffs WHERE prison_id = @prisonId",
                new Dictionary<string, object> { { "@prisonId", _prisonId } });
            return Convert.ToInt32(result ?? 0);
        }

        private int GetEntertainmentItemCount()
        {
            var result = DatabaseManager.Instance.ExecuteScalar("SELECT COUNT(*) FROM entertainment_items WHERE prison_id = @prisonId",
                new Dictionary<string, object> { { "@prisonId", _prisonId } });
            return Convert.ToInt32(result ?? 0);
        }

        private int GetOverdraftPrisonerCount()
        {
            var result = DatabaseManager.Instance.ExecuteScalar("SELECT COUNT(*) FROM prisoners WHERE prison_id = @prisonId AND score < 0",
                new Dictionary<string, object> { { "@prisonId", _prisonId } });
            return Convert.ToInt32(result ?? 0);
        }

        private int GetMonthlyScoreChangeCount()
        {
            var result = DatabaseManager.Instance.ExecuteScalar(
                "SELECT COUNT(*) FROM score_logs sl JOIN prisoners p ON sl.prisoner_id = p.id " +
                "WHERE p.prison_id = @prisonId AND strftime('%Y-%m', sl.operate_time) = strftime('%Y-%m', 'now')",
                new Dictionary<string, object> { { "@prisonId", _prisonId } });
            return Convert.ToInt32(result ?? 0);
        }

        private int GetMonthlyConsumeCount()
        {
            var result = DatabaseManager.Instance.ExecuteScalar(
                "SELECT COUNT(*) FROM consume_logs cl JOIN prisoners p ON cl.prisoner_id = p.id " +
                "WHERE p.prison_id = @prisonId AND strftime('%Y-%m', cl.consume_time) = strftime('%Y-%m', 'now')",
                new Dictionary<string, object> { { "@prisonId", _prisonId } });
            return Convert.ToInt32(result ?? 0);
        }

        #endregion

        private void LogoutButton_Click(object sender, EventArgs e)
        {
            // 关闭数据库连接
            DatabaseManager.Instance.CloseConnection();

            // 返回登录窗体
            var loginForm = new LoginForm();
            loginForm.Show();
            this.Hide();
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            // 关闭数据库连接
            DatabaseManager.Instance.CloseConnection();
            Application.Exit();
        }
    }
}
