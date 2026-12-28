using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using JailMineSystem.Models;
using JailMineSystem.Utils;

namespace JailMineSystem.Views
{
    public partial class DataManagementForm : Form
    {
        private int _prisonId;
        private int _isSuperAdmin;
        private TabControl _tabControl;
        private TabPage _prisonTab;
        private TabPage _adminTab;
        private TabPage _prisonerTab;
        private TabPage _staffTab;
        private TabPage _entertainmentTab;

        public DataManagementForm(int prisonId, int isSuperAdmin)
        {
            _prisonId = prisonId;
            _isSuperAdmin = isSuperAdmin;
            InitializeComponent();
            InitializeUI();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Name = "DataManagementForm";
            this.Text = "数据管理";
            this.ResumeLayout(false);
        }

        private void InitializeUI()
        {
            // 设置窗体属性
            this.BackColor = Color.FromArgb(30, 41, 59);
            this.ForeColor = Color.White;
            this.Font = new Font("Microsoft YaHei UI", 9F);

            // 创建TabControl
            _tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Padding = new Point(20, 4)
            };

            // 创建各个Tab页
            _prisonTab = new TabPage("监狱管理");
            _adminTab = new TabPage("管理员管理");
            _prisonerTab = new TabPage("犯人管理");
            _staffTab = new TabPage("民警管理");
            _entertainmentTab = new TabPage("娱乐项目管理");

            // 根据管理员权限添加Tab页到TabControl
            if (_isSuperAdmin==1)
            {
                _tabControl.TabPages.Add(_prisonTab);
                _tabControl.TabPages.Add(_adminTab);
            }
            _tabControl.TabPages.Add(_prisonerTab);
            _tabControl.TabPages.Add(_staffTab);
            _tabControl.TabPages.Add(_entertainmentTab);

            // 初始化各个Tab页的内容
            InitializePrisonTab();
            InitializeAdminTab();
            InitializePrisonerTab();
            InitializeStaffTab();
            InitializeEntertainmentTab();

            // 添加TabControl到窗体
            this.Controls.Add(_tabControl);
        }

        private void InitializePrisonTab()
        {
            // 创建数据网格
            DataGridView prisonGrid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.Black,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };

            // 添加列
            prisonGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "ID",
                Visible = false
            });
            prisonGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Name",
                HeaderText = "监狱名称"
            });
            prisonGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Address",
                HeaderText = "地址"
            });
            prisonGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Capacity",
                HeaderText = "容量"
            });

            // 创建按钮面板
            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 40,
                Padding = new Padding(5),
                BackColor = Color.FromArgb(30, 41, 59)
            };

            // 添加按钮
            var addButton = new Button
            {
                Text = "添加",
                Width = 80,
                Height = 30,
                Margin = new Padding(5, 0, 5, 0)
            };
            addButton.Click += AddPrison_Click;

            var editButton = new Button
            {
                Text = "编辑",
                Width = 80,
                Height = 30,
                Margin = new Padding(5, 0, 5, 0)
            };
            editButton.Click += EditPrison_Click;

            var deleteButton = new Button
            {
                Text = "删除",
                Width = 80,
                Height = 30,
                Margin = new Padding(5, 0, 5, 0)
            };
            deleteButton.Click += DeletePrison_Click;

            buttonPanel.Controls.AddRange(new Control[] { addButton, editButton, deleteButton });

            // 添加控件到Tab页
            _prisonTab.Controls.Add(prisonGrid);
            _prisonTab.Controls.Add(buttonPanel);
        }

        private void InitializeAdminTab()
        {
            // 创建数据网格
            DataGridView adminGrid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.Black,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };

            // 添加列
            adminGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "ID",
                Visible = false
            });
            adminGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Username",
                HeaderText = "账号"
            });
            adminGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "LastLoginTime",
                HeaderText = "最后登录时间"
            });

            // 创建按钮面板
            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 40,
                Padding = new Padding(5),
                BackColor = Color.FromArgb(30, 41, 59)
            };

            // 添加按钮
            var addButton = new Button
            {
                Text = "添加",
                Width = 80,
                Height = 30,
                Margin = new Padding(5, 0, 5, 0)
            };
            addButton.Click += AddAdmin_Click;

            var editButton = new Button
            {
                Text = "编辑",
                Width = 80,
                Height = 30,
                Margin = new Padding(5, 0, 5, 0)
            };
            editButton.Click += EditAdmin_Click;

            var deleteButton = new Button
            {
                Text = "删除",
                Width = 80,
                Height = 30,
                Margin = new Padding(5, 0, 5, 0)
            };
            deleteButton.Click += DeleteAdmin_Click;

            buttonPanel.Controls.AddRange(new Control[] { addButton, editButton, deleteButton });

            // 添加控件到Tab页
            _adminTab.Controls.Add(adminGrid);
            _adminTab.Controls.Add(buttonPanel);
        }

        private void AddAdmin_Click(object sender, EventArgs e)
        {
            // 显示添加管理员对话框
            Form form = new Form();
            try
            {
                form.Text = "添加管理员";
                form.Size = new Size(400, 300);
                form.StartPosition = FormStartPosition.CenterParent;
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.MaximizeBox = false;
                form.MinimizeBox = false;

                var usernameLabel = new Label { Text = "账号:", Location = new Point(30, 30), Size = new Size(80, 25) };
                var usernameTextBox = new TextBox { Location = new Point(120, 30), Size = new Size(200, 25) };

                var passwordLabel = new Label { Text = "密码:", Location = new Point(30, 70), Size = new Size(80, 25) };
                var passwordTextBox = new TextBox { Location = new Point(120, 70), Size = new Size(200, 25), UseSystemPasswordChar = true };

                var confirmButton = new Button { Text = "确定", Location = new Point(120, 180), Size = new Size(80, 30) };
                var cancelButton = new Button { Text = "取消", Location = new Point(240, 180), Size = new Size(80, 30) };

                confirmButton.Click += (s, args) =>
                {
                    if (string.IsNullOrWhiteSpace(usernameTextBox.Text) || string.IsNullOrWhiteSpace(passwordTextBox.Text))
                    {
                        MessageBox.Show("请填写完整信息！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    try
                    {
                        DatabaseManager.Instance.ExecuteNonQuery(@"
                            INSERT INTO administrators (username, password, prison_id, create_time)
                            VALUES (@username, @password, @prisonId, datetime('now'));",
                            new Dictionary<string, object>
                            {
                                { "@username", usernameTextBox.Text.Trim() },
                                { "@password", passwordTextBox.Text.Trim() },
                                { "@prisonId", _prisonId }
                            });

                        MessageBox.Show("添加成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        form.DialogResult = DialogResult.OK;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"添加失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                cancelButton.Click += (s, args) => form.DialogResult = DialogResult.Cancel;

                form.Controls.AddRange(new Control[] { usernameLabel, usernameTextBox, passwordLabel, passwordTextBox, confirmButton, cancelButton });
                form.ShowDialog();
            }
            finally
            {
                form.Dispose();
            }
        }

        private void EditAdmin_Click(object sender, EventArgs e)
        {
            var grid = _adminTab.Controls.OfType<DataGridView>().FirstOrDefault();
            if (grid?.CurrentRow == null) return;

            int id = Convert.ToInt32(grid.CurrentRow.Cells["Id"].Value);
            string currentUsername = grid.CurrentRow.Cells["Username"].Value.ToString();

            // 显示编辑管理员对话框
            Form form = new Form();
            try
            {
                form.Text = "编辑管理员";
                form.Size = new Size(400, 300);
                form.StartPosition = FormStartPosition.CenterParent;
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.MaximizeBox = false;
                form.MinimizeBox = false;

                var usernameLabel = new Label { Text = "账号:", Location = new Point(30, 30), Size = new Size(80, 25) };
                var usernameTextBox = new TextBox { Location = new Point(120, 30), Size = new Size(200, 25), Text = currentUsername };

                var passwordLabel = new Label { Text = "新密码:", Location = new Point(30, 70), Size = new Size(80, 25) };
                var passwordTextBox = new TextBox { Location = new Point(120, 70), Size = new Size(200, 25), UseSystemPasswordChar = true };

                var confirmButton = new Button { Text = "确定", Location = new Point(120, 180), Size = new Size(80, 30) };
                var cancelButton = new Button { Text = "取消", Location = new Point(240, 180), Size = new Size(80, 30) };

                confirmButton.Click += (s, args) =>
                {
                    if (string.IsNullOrWhiteSpace(usernameTextBox.Text))
                    {
                        MessageBox.Show("账号不能为空！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    try
                    {
                        var parameters = new Dictionary<string, object>
                        {
                            { "@id", id },
                            { "@username", usernameTextBox.Text.Trim() }
                        };

                        if (!string.IsNullOrWhiteSpace(passwordTextBox.Text))
                        {
                            parameters.Add("@password", passwordTextBox.Text.Trim());
                            DatabaseManager.Instance.ExecuteNonQuery(@"
                                UPDATE administrators 
                                SET username = @username, password = @password 
                                WHERE id = @id;",
                                parameters);
                        }
                        else
                        {
                            DatabaseManager.Instance.ExecuteNonQuery(@"
                                UPDATE administrators 
                                SET username = @username 
                                WHERE id = @id;",
                                parameters);
                        }

                        MessageBox.Show("修改成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        form.DialogResult = DialogResult.OK;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"修改失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                cancelButton.Click += (s, args) => form.DialogResult = DialogResult.Cancel;

                form.Controls.AddRange(new Control[] { usernameLabel, usernameTextBox, passwordLabel, passwordTextBox, confirmButton, cancelButton });
                form.ShowDialog();
            }
            finally
            {
                form.Dispose();
            }
        }

        private void DeleteAdmin_Click(object sender, EventArgs e)
        {
            var grid = _adminTab.Controls.OfType<DataGridView>().FirstOrDefault();
            if (grid?.CurrentRow == null) return;

            if (MessageBox.Show("确定要删除该管理员吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(grid.CurrentRow.Cells["Id"].Value);
                    DatabaseManager.Instance.ExecuteNonQuery("DELETE FROM administrators WHERE id = @id;",
                        new Dictionary<string, object> { { "@id", id } });
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"删除失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void InitializePrisonerTab()
        {
            // 创建数据网格
            DataGridView prisonerGrid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.Black,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };

            // 添加列
            prisonerGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "ID",
                Visible = false
            });
            prisonerGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Number",
                HeaderText = "编号"
            });
            prisonerGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Name",
                HeaderText = "姓名"
            });
            prisonerGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Score",
                HeaderText = "当前积分"
            });

            // 创建按钮面板
            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 40,
                Padding = new Padding(5),
                BackColor = Color.FromArgb(30, 41, 59)
            };

            // 添加按钮
            var addButton = new Button
            {
                Text = "添加",
                Width = 80,
                Height = 30,
                Margin = new Padding(5, 0, 5, 0)
            };
            addButton.Click += OnAddPrisonerClick;

            var editButton = new Button
            {
                Text = "编辑",
                Width = 80,
                Height = 30,
                Margin = new Padding(5, 0, 5, 0)
            };
            editButton.Click += OnEditPrisonerClick;

            buttonPanel.Controls.AddRange(new Control[] { addButton, editButton });

            // 添加控件到Tab页
            _prisonerTab.Controls.Add(prisonerGrid);
            _prisonerTab.Controls.Add(buttonPanel);
        }

        private void LoadPrisonerData()
        {
            try
            {
                var grid = _prisonerTab.Controls.OfType<DataGridView>().FirstOrDefault();
                if (grid != null)
                {
                    // 查询犯人数据
                    var dt = DatabaseManager.Instance.ExecuteQuery(@"
                        SELECT id, number, name, score 
                        FROM prisoners 
                        WHERE prison_id = @prisonId",
                        new Dictionary<string, object> { { "@prisonId", _prisonId } });

                    if (dt != null)
                    {
                        grid.Rows.Clear();
                        foreach (DataRow row in dt.Rows)
                        {
                            grid.Rows.Add(
                                row["id"],
                                row["number"],
                                row["name"],
                                row["score"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载犯人数据失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OnAddPrisonerClick(object sender, EventArgs e)
        {
            using (var form = new PrisonerForm(_prisonId))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadPrisonerData();
                }
            }
        }

        private void OnEditPrisonerClick(object sender, EventArgs e)
        {
            var grid = _prisonerTab.Controls.OfType<DataGridView>().FirstOrDefault();
            if (grid?.SelectedRows.Count > 0)
            {
                int prisonerId = Convert.ToInt32(grid.SelectedRows[0].Cells["Id"].Value);
                using (var form = new PrisonerForm(_prisonId, prisonerId))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadPrisonerData();
                    }
                }
            }
        }



        private void InitializeStaffTab()
        {
            // 创建数据网格
            DataGridView staffGrid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.Black,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };

            // 添加列
            staffGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "ID",
                Visible = false
            });
            staffGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "StaffNumber",
                HeaderText = "工号"
            });
            staffGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Name",
                HeaderText = "姓名"
            });

            // 创建按钮面板
            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 40,
                Padding = new Padding(5),
                BackColor = Color.FromArgb(30, 41, 59)
            };

            // 添加按钮
            var addButton = new Button
            {
                Text = "添加",
                Width = 80,
                Height = 30,
                Margin = new Padding(5, 0, 5, 0)
            };
            addButton.Click += AddStaff_Click;

            var editButton = new Button
            {
                Text = "编辑",
                Width = 80,
                Height = 30,
                Margin = new Padding(5, 0, 5, 0)
            };
            editButton.Click += EditStaff_Click;

            var deleteButton = new Button
            {
                Text = "删除",
                Width = 80,
                Height = 30,
                Margin = new Padding(5, 0, 5, 0)
            };
            deleteButton.Click += DeleteStaff_Click;

            buttonPanel.Controls.AddRange(new Control[] { addButton, editButton, deleteButton });

            // 添加控件到Tab页
            _staffTab.Controls.Add(staffGrid);
            _staffTab.Controls.Add(buttonPanel);
        }

        private void InitializeEntertainmentTab()
        {
            // 创建数据网格
            DataGridView entertainmentGrid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.Black,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };

            // 添加列
            entertainmentGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "ID",
                Visible = false
            });
            entertainmentGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Name",
                HeaderText = "项目名称"
            });
            entertainmentGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "RequiredScore",
                HeaderText = "所需积分"
            });

            // 创建按钮面板
            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 40,
                Padding = new Padding(5),
                BackColor = Color.FromArgb(30, 41, 59)
            };

            // 添加按钮
            var addButton = new Button
            {
                Text = "添加",
                Width = 80,
                Height = 30,
                Margin = new Padding(5, 0, 5, 0)
            };
            addButton.Click += AddEntertainment_Click;

            var editButton = new Button
            {
                Text = "编辑",
                Width = 80,
                Height = 30,
                Margin = new Padding(5, 0, 5, 0)
            };
            editButton.Click += EditEntertainment_Click;

            var deleteButton = new Button
            {
                Text = "删除",
                Width = 80,
                Height = 30,
                Margin = new Padding(5, 0, 5, 0)
            };
            deleteButton.Click += DeleteEntertainment_Click;

            buttonPanel.Controls.AddRange(new Control[] { addButton, editButton, deleteButton });

            // 添加控件到Tab页
            _entertainmentTab.Controls.Add(entertainmentGrid);
            _entertainmentTab.Controls.Add(buttonPanel);
        }

        private void LoadData()
        {
            try
            {
                // 加载各个Tab页的数据
                LoadPrisonData();
                LoadAdminData();
                LoadPrisonerData();
                LoadStaffData();
                LoadEntertainmentData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载数据失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAdminData()
        {
            try
            {
                var adminGrid = _adminTab.Controls.OfType<DataGridView>().FirstOrDefault();
                if (adminGrid != null)
                {
                    // 查询管理员数据
                    var dt = DatabaseManager.Instance.ExecuteQuery(@"
                        SELECT id, username, last_login_time 
                        FROM administrators 
                        WHERE prison_id = @prisonId",
                        new Dictionary<string, object> { { "@prisonId", _prisonId } });

                    if (dt != null)
                    {
                        adminGrid.Rows.Clear();
                        foreach (DataRow row in dt.Rows)
                        {
                            adminGrid.Rows.Add(
                                row["id"],
                                row["username"],
                                row["last_login_time"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载管理员数据失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadStaffData()
        {
            try
            {
                var staffGrid = _staffTab.Controls.OfType<DataGridView>().FirstOrDefault();
                if (staffGrid != null)
                {
                    // 查询民警数据
                    var dt = DatabaseManager.Instance.ExecuteQuery(@"
                        SELECT id, staff_number, name 
                        FROM staffs 
                        WHERE prison_id = @prisonId",
                        new Dictionary<string, object> { { "@prisonId", _prisonId } });

                    if (dt != null)
                    {
                        staffGrid.Rows.Clear();
                        foreach (DataRow row in dt.Rows)
                        {
                            staffGrid.Rows.Add(
                                row["id"],
                                row["staff_number"],
                                row["name"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载民警数据失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPrisonData()
        {
            try
            {
                var prisonGrid = _prisonTab.Controls.OfType<DataGridView>().FirstOrDefault();
                if (prisonGrid != null)
                {                    
                    var dt = DatabaseManager.Instance.ExecuteQuery(@"
                        SELECT id, name, address, capacity 
                        FROM prisons",
                        new Dictionary<string, object>());

                    Console.WriteLine($"[LoadPrisonData] 查询到 {dt?.Rows.Count ?? 0} 条监狱数据");
                    if (dt != null)
                    {
                        prisonGrid.Rows.Clear();
                        foreach (DataRow row in dt.Rows)
                        {
                            Console.WriteLine($"[LoadPrisonData] 监狱数据: ID={row["id"]}, 名称={row["name"]}, 地址={row["address"]}, 容量={row["capacity"]}");
                            prisonGrid.Rows.Add(
                                row["id"],
                                row["name"],
                                row["address"],
                                row["capacity"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载监狱数据失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadEntertainmentData()
        {
            try
            {
                var entertainmentGrid = _entertainmentTab.Controls.OfType<DataGridView>().FirstOrDefault();
                if (entertainmentGrid != null)
                {
                    // 查询娱乐项目数据
                    var dt = DatabaseManager.Instance.ExecuteQuery(@"
                        SELECT id, name, required_score 
                        FROM entertainment_items 
                        WHERE prison_id = @prisonId",
                        new Dictionary<string, object> { { "@prisonId", _prisonId } });

                    if (dt != null)
                    {
                        entertainmentGrid.Rows.Clear();
                        foreach (DataRow row in dt.Rows)
                        {
                            entertainmentGrid.Rows.Add(
                                row["id"],
                                row["name"],
                                row["required_score"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载娱乐项目数据失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void AddPrison_Click(object sender, EventArgs e)
        {
            using (var form = new PrisonForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }

        private void EditPrison_Click(object sender, EventArgs e)
        {
            var grid = _prisonTab.Controls.OfType<DataGridView>().FirstOrDefault();
            if (grid?.CurrentRow != null)
            {
                int id = Convert.ToInt32(grid.CurrentRow.Cells["Id"].Value);
                using (var form = new PrisonForm(id))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadData();
                    }
                }
            }
        }

        private void DeletePrison_Click(object sender, EventArgs e)
        {
            var grid = _prisonTab.Controls.OfType<DataGridView>().FirstOrDefault();
            if (grid?.CurrentRow != null)
            {
                if (MessageBox.Show("确定要删除该监狱吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(grid.CurrentRow.Cells["Id"].Value);
                    DatabaseManager.Instance.ExecuteNonQuery("DELETE FROM prisons WHERE id = @id",
                        new Dictionary<string, object> { { "@id", id } });
                    LoadData();
                }
            }
        }

        private void AddStaff_Click(object sender, EventArgs e)
        {
            using (var form = new StaffForm(_prisonId))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }

        private void EditStaff_Click(object sender, EventArgs e)
        {
            var grid = _staffTab.Controls.OfType<DataGridView>().FirstOrDefault();
            if (grid?.CurrentRow != null)
            {
                int id = Convert.ToInt32(grid.CurrentRow.Cells["Id"].Value);
                using (var form = new StaffForm(_prisonId, id))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadData();
                    }
                }
            }
        }

        private void DeleteStaff_Click(object sender, EventArgs e)
        {
            var grid = _staffTab.Controls.OfType<DataGridView>().FirstOrDefault();
            if (grid?.CurrentRow != null)
            {
                if (MessageBox.Show("确定要删除该民警吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        int id = Convert.ToInt32(grid.CurrentRow.Cells["Id"].Value);
                        DatabaseManager.Instance.ExecuteNonQuery("DELETE FROM staffs WHERE id = @id",
                            new Dictionary<string, object> { { "@id", id } });
                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("删除民警信息时发生错误：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void AddEntertainment_Click(object sender, EventArgs e)
        {
            using (var form = new EntertainmentItemForm(_prisonId))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }

        private void EditEntertainment_Click(object sender, EventArgs e)
        {
            var grid = _entertainmentTab.Controls.OfType<DataGridView>().FirstOrDefault();
            if (grid?.CurrentRow != null)
            {
                int id = Convert.ToInt32(grid.CurrentRow.Cells["Id"].Value);
                using (var form = new EntertainmentItemForm(_prisonId, id))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadData();
                    }
                }
            }
        }

        private void DeleteEntertainment_Click(object sender, EventArgs e)
        {
            var grid = _entertainmentTab.Controls.OfType<DataGridView>().FirstOrDefault();
            if (grid?.CurrentRow != null)
            {
                if (MessageBox.Show("确定要删除该娱乐项目吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        int id = Convert.ToInt32(grid.CurrentRow.Cells["Id"].Value);
                        DatabaseManager.Instance.ExecuteNonQuery("DELETE FROM entertainment_items WHERE id = @id",
                            new Dictionary<string, object> { { "@id", id } });
                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("删除娱乐项目时发生错误：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

    }


}
