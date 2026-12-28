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
    public partial class ScoreOperationForm : Form
    {
        private int _prisonId;
        private TextBox _prisonerNumberTextBox;
        private TextBox _scoreTextBox;
        private TextBox _reasonTextBox;
        private TextBox _staffNumberTextBox;
        private Label _currentScoreLabel;
        private Button _submitButton;
        private DataGridView _historyGrid;

        public ScoreOperationForm(int prisonId)
        {
            _prisonId = prisonId;
            InitializeComponent();
            InitializeUI();
            LoadHistory();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Name = "ScoreOperationForm";
            this.Text = "积分操作";
            this.ResumeLayout(false);
        }

        private void InitializeUI()
        {
            // 设置窗体属性
            this.BackColor = Color.FromArgb(30, 41, 59);
            this.ForeColor = Color.White;
            this.Font = new Font("Microsoft YaHei UI", 9F);

            // 创建操作面板
            Panel operationPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 250,
                Padding = new Padding(20)
            };

            // 创建犯人编号输入框
            Label prisonerNumberLabel = new Label
            {
                Text = "犯人编号:",
                Location = new Point(20, 20),
                Size = new Size(80, 25)
            };

            _prisonerNumberTextBox = new TextBox
            {
                Location = new Point(110, 20),
                Size = new Size(200, 25),
                BackColor = Color.FromArgb(55, 65, 81),
                ForeColor = Color.White
            };
            _prisonerNumberTextBox.TextChanged += PrisonerNumber_TextChanged;

            // 显示当前积分
            Label currentScoreTextLabel = new Label
            {
                Text = "当前积分:",
                Location = new Point(320, 20),
                Size = new Size(80, 25)
            };

            _currentScoreLabel = new Label
            {
                Text = "0",
                Location = new Point(410, 20),
                Size = new Size(100, 25),
                ForeColor = Color.White
            };

            // 创建积分输入框
            Label scoreLabel = new Label
            {
                Text = "调整积分:",
                Location = new Point(20, 60),
                Size = new Size(80, 25)
            };

            _scoreTextBox = new TextBox
            {
                Location = new Point(110, 60),
                Size = new Size(200, 25),
                BackColor = Color.FromArgb(55, 65, 81),
                ForeColor = Color.White
            };

            // 创建原因输入框
            Label reasonLabel = new Label
            {
                Text = "调整原因:",
                Location = new Point(20, 100),
                Size = new Size(80, 25)
            };

            _reasonTextBox = new TextBox
            {
                Location = new Point(110, 100),
                Size = new Size(400, 25),
                BackColor = Color.FromArgb(55, 65, 81),
                ForeColor = Color.White
            };

            // 创建民警工号输入框
            Label staffNumberLabel = new Label
            {
                Text = "民警工号:",
                Location = new Point(20, 140),
                Size = new Size(80, 25)
            };

            _staffNumberTextBox = new TextBox
            {
                Location = new Point(110, 140),
                Size = new Size(200, 25),
                BackColor = Color.FromArgb(55, 65, 81),
                ForeColor = Color.White
            };

            // 创建提交按钮
            _submitButton = new Button
            {
                Text = "提交",
                Location = new Point(110, 180),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _submitButton.FlatAppearance.BorderSize = 0;
            _submitButton.Click += SubmitButton_Click;

            // 添加控件到操作面板
            operationPanel.Controls.Add(prisonerNumberLabel);
            operationPanel.Controls.Add(_prisonerNumberTextBox);
            operationPanel.Controls.Add(currentScoreTextLabel);
            operationPanel.Controls.Add(_currentScoreLabel);
            operationPanel.Controls.Add(scoreLabel);
            operationPanel.Controls.Add(_scoreTextBox);
            operationPanel.Controls.Add(reasonLabel);
            operationPanel.Controls.Add(_reasonTextBox);
            operationPanel.Controls.Add(staffNumberLabel);
            operationPanel.Controls.Add(_staffNumberTextBox);
            operationPanel.Controls.Add(_submitButton);

            // 创建历史记录网格
            _historyGrid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.Black,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true
            };

            // 添加列
            _historyGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Time",
                HeaderText = "时间",
                Width = 150
            });
            _historyGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PrisonerNumber",
                HeaderText = "犯人编号",
                Width = 100
            });
            _historyGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PrisonerName",
                HeaderText = "犯人姓名",
                Width = 100
            });
            _historyGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Score",
                HeaderText = "积分变动",
                Width = 80
            });
            _historyGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Reason",
                HeaderText = "原因",
                Width = 200
            });
            _historyGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Operator",
                HeaderText = "操作人",
                Width = 100
            });

            // 添加控件到窗体
            this.Controls.Add(_historyGrid);
            this.Controls.Add(operationPanel);
        }

        private void PrisonerNumber_TextChanged(object sender, EventArgs e)
        {
            var dt = DatabaseManager.Instance.ExecuteQuery(
                "SELECT score FROM prisoners WHERE number = @number AND prison_id = @prisonId",
                new Dictionary<string, object>
                {
                    { "@number", _prisonerNumberTextBox.Text },
                    { "@prisonId", _prisonId }
                });

            if (dt?.Rows.Count > 0)
            {
                _currentScoreLabel.Text = dt.Rows[0]["score"].ToString();
            }
            else
            {
                _currentScoreLabel.Text = "0";
            }
        }

        private void SubmitButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_prisonerNumberTextBox.Text) ||
                string.IsNullOrWhiteSpace(_scoreTextBox.Text) ||
                string.IsNullOrWhiteSpace(_reasonTextBox.Text) ||
                string.IsNullOrWhiteSpace(_staffNumberTextBox.Text))
            {
                MessageBox.Show("请填写完整信息！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(_scoreTextBox.Text, out int scoreChange))
            {
                MessageBox.Show("积分必须是整数！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 开始事务
                using (var transaction = DatabaseManager.Instance.BeginTransaction())
                {
                    // 获取犯人ID
                    var prisonerData = DatabaseManager.Instance.ExecuteQuery(
                        "SELECT id FROM prisoners WHERE number = @number AND prison_id = @prisonId",
                        new Dictionary<string, object>
                        {
                            { "@number", _prisonerNumberTextBox.Text },
                            { "@prisonId", _prisonId }
                        },
                        transaction);

                    if (prisonerData?.Rows.Count == 0)
                    {
                        throw new Exception("未找到指定犯人！");
                    }

                    int prisonerId = Convert.ToInt32(prisonerData.Rows[0]["id"]);

                    // 更新犯人积分
                    var result = DatabaseManager.Instance.ExecuteNonQuery(
                        "UPDATE prisoners SET score = score + @scoreChange WHERE id = @prisonerId AND prison_id = @prisonId",
                        new Dictionary<string, object>
                        {
                            { "@scoreChange", scoreChange },
                            { "@prisonerId", prisonerId },
                            { "@prisonId", _prisonId }
                        },
                        transaction);

                    if (result == 0)
                    {
                        throw new Exception("未找到指定犯人！");
                    }

                    // 获取变更前的积分
                    var beforeScore = Convert.ToInt32(_currentScoreLabel.Text);

                    // 获取民警ID
                    var staffData = DatabaseManager.Instance.ExecuteQuery(
                        "SELECT id FROM staffs WHERE staff_number = @number AND prison_id = @prisonId",
                        new Dictionary<string, object>
                        {
                            { "@number", _staffNumberTextBox.Text },
                            { "@prisonId", _prisonId }
                        },
                        transaction);

                    if (staffData?.Rows.Count == 0)
                    {
                        throw new Exception("未找到指定民警！");
                    }

                    int staffId = Convert.ToInt32(staffData.Rows[0]["id"]);

                    // 记录积分变更日志
                    DatabaseManager.Instance.ExecuteNonQuery(
                        "INSERT INTO score_logs (prisoner_id, change_score, reason, staff_id, operate_time, before_score, after_score) VALUES (@prisonerId, @scoreChange, @reason, @staffId, @createTime, @before, @before+@scoreChange)",
                        new Dictionary<string, object>
                        {
                            { "@prisonerId", prisonerId },
                            { "@scoreChange", scoreChange },
                            { "@reason", _reasonTextBox.Text },
                            { "@staffId", staffId },
                            { "@createTime", DateTime.Now },
                            { "@before", beforeScore }
                        },
                        transaction);

                    transaction.Commit();
                    MessageBox.Show("积分调整成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 清空输入框并刷新数据
                    _scoreTextBox.Clear();
                    _reasonTextBox.Clear();
                    _staffNumberTextBox.Clear();
                    PrisonerNumber_TextChanged(null, null);
                    LoadHistory();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"操作失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadHistory()
        {
            var dt = DatabaseManager.Instance.ExecuteQuery(@"
                SELECT 
                    sl.operate_time,
                    sl.prisoner_id as prisoner_number,
                    p.name as prisoner_name,
                    sl.change_score as score_change,
                    sl.reason,
                    s.name as operator_name
                FROM score_logs sl
                LEFT JOIN prisoners p ON sl.prisoner_id = p.id
                LEFT JOIN staffs s ON sl.staff_id = s.id
                WHERE p.prison_id = @prisonId
                ORDER BY sl.operate_time DESC",
                new Dictionary<string, object> { { "@prisonId", _prisonId } });

            if (dt != null)
            {
                _historyGrid.Rows.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    _historyGrid.Rows.Add(
                        Convert.ToDateTime(row["operate_time"]).ToString("yyyy-MM-dd HH:mm:ss"),
                        row["prisoner_number"],
                        row["prisoner_name"],
                        row["score_change"],
                        row["reason"],
                        row["operator_name"]);
                }
            }
        }
    }
}
