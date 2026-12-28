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
    public partial class ConsumeForm : Form
    {
        private int _prisonId;
        private TextBox _prisonerNumberTextBox;
        private ComboBox _entertainmentComboBox;
        private Label _requiredScoreLabel;
        private Label _currentScoreLabel;
        private TextBox _staffNumberTextBox;
        private Button _submitButton;
        private DataGridView _historyGrid;

        public ConsumeForm(int prisonId)
        {
            _prisonId = prisonId;
            InitializeComponent();
            InitializeUI();
            LoadEntertainmentItems();
            LoadHistory();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Name = "ConsumeForm";
            this.Text = "消费申请";
            this.ResumeLayout(false);
        }

        private void InitializeUI()
        {
            // 设置窗体属性
            this.BackColor = Color.FromArgb(30, 41, 59);
            this.ForeColor = Color.White;
            this.Font = new Font("Microsoft YaHei UI", 9F);
            GlassEffect.ApplyGlassEffect(this);

            // 创建操作面板
            Panel operationPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 200,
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

            // 创建娱乐项目选择框
            Label entertainmentLabel = new Label
            {
                Text = "娱乐项目:",
                Location = new Point(20, 60),
                Size = new Size(80, 25)
            };

            _entertainmentComboBox = new ComboBox
            {
                Location = new Point(110, 60),
                Size = new Size(200, 25),
                BackColor = Color.FromArgb(55, 65, 81),
                ForeColor = Color.White,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _entertainmentComboBox.SelectedIndexChanged += EntertainmentItem_SelectedIndexChanged;

            // 显示所需积分
            Label requiredScoreTextLabel = new Label
            {
                Text = "所需积分:",
                Location = new Point(320, 60),
                Size = new Size(80, 25)
            };

            _requiredScoreLabel = new Label
            {
                Text = "0",
                Location = new Point(410, 60),
                Size = new Size(100, 25),
                ForeColor = Color.White
            };

            // 创建执行民警工号输入框
            Label staffNumberLabel = new Label
            {
                Text = "民警工号:",
                Location = new Point(20, 100),
                Size = new Size(80, 25)
            };

            _staffNumberTextBox = new TextBox
            {
                Location = new Point(110, 100),
                Size = new Size(200, 25),
                BackColor = Color.FromArgb(55, 65, 81),
                ForeColor = Color.White
            };

            // 创建提交按钮
            _submitButton = new Button
            {
                Text = "提交申请",
                Location = new Point(110, 140),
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
            operationPanel.Controls.Add(entertainmentLabel);
            operationPanel.Controls.Add(_entertainmentComboBox);
            operationPanel.Controls.Add(requiredScoreTextLabel);
            operationPanel.Controls.Add(_requiredScoreLabel);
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
                Name = "EntertainmentName",
                HeaderText = "娱乐项目",
                Width = 100
            });
            _historyGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Score",
                HeaderText = "消费积分",
                Width = 80
            });
            _historyGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "StaffNumber",
                HeaderText = "执行民警工号",
                Width = 100
            });

            // 添加控件到窗体
            this.Controls.Add(_historyGrid);
            this.Controls.Add(operationPanel);
        }

        private void LoadEntertainmentItems()
        {
            var dt = DatabaseManager.Instance.ExecuteQuery(
                "SELECT id, name, required_score FROM entertainment_items WHERE prison_id = @prisonId",
                new Dictionary<string, object> { { "@prisonId", _prisonId } });

            if (dt != null)
            {
                _entertainmentComboBox.Items.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    var item = new EntertainmentItem
                    {
                        Id = Convert.ToInt32(row["id"]),
                        Name = row["name"].ToString(),
                        RequiredScore = Convert.ToInt32(row["required_score"])
                    };
                    _entertainmentComboBox.Items.Add(item);
                }
            }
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

        private void EntertainmentItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_entertainmentComboBox.SelectedItem is EntertainmentItem item)
            {
                _requiredScoreLabel.Text = item.RequiredScore.ToString();
            }
        }

        private void SubmitButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_prisonerNumberTextBox.Text) ||
                _entertainmentComboBox.SelectedItem == null ||
                string.IsNullOrWhiteSpace(_staffNumberTextBox.Text))
            {
                MessageBox.Show("请填写完整信息！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedItem = (EntertainmentItem)_entertainmentComboBox.SelectedItem;
            int requiredScore = selectedItem.RequiredScore;

            try
            {
                // 开始事务
                using (var transaction = DatabaseManager.Instance.BeginTransaction())
                {
                    // 验证民警工号
                    var staffDt = DatabaseManager.Instance.ExecuteQuery(
                        "SELECT id FROM staffs WHERE staff_number = @number AND prison_id = @prisonId",
                        new Dictionary<string, object>
                        {
                            { "@number", _staffNumberTextBox.Text },
                            { "@prisonId", _prisonId }
                        },
                        transaction);

                    if (staffDt?.Rows.Count == 0)
                    {
                        throw new Exception("未找到指定民警！");
                    }

                    int staffId = Convert.ToInt32(staffDt.Rows[0]["id"]);

                    // 获取犯人信息
                    var prisonerDt = DatabaseManager.Instance.ExecuteQuery(
                        "SELECT id, score FROM prisoners WHERE number = @number AND prison_id = @prisonId",
                        new Dictionary<string, object>
                        {
                            { "@number", _prisonerNumberTextBox.Text },
                            { "@prisonId", _prisonId }
                        },
                        transaction);

                    if (prisonerDt?.Rows.Count == 0)
                    {
                        throw new Exception("未找到指定犯人！");
                    }

                    int prisonerId = Convert.ToInt32(prisonerDt.Rows[0]["id"]);
                    int currentScore = Convert.ToInt32(prisonerDt.Rows[0]["score"]);

                    if (currentScore < requiredScore)
                    {
                        throw new Exception("犯人积分不足！");
                    }

                    // 扣除犯人积分
                    var result = DatabaseManager.Instance.ExecuteNonQuery(
                        "UPDATE prisoners SET score = score - @requiredScore WHERE id = @prisonerId",
                        new Dictionary<string, object>
                        {
                            { "@requiredScore", requiredScore },
                            { "@prisonerId", prisonerId }
                        },
                        transaction);

                    if (result == 0)
                    {
                        throw new Exception("未找到指定犯人！");
                    }

                    // 记录消费日志
                    DatabaseManager.Instance.ExecuteNonQuery(
                        "INSERT INTO consume_logs (prisoner_id, entertainment_item_id, staff_id, consume_score, before_score, after_score, consume_time) VALUES (@prisonerId, @entertainmentId, @staffId, @scoreCost, @beforeScore, @afterScore, @consumeTime)",
                        new Dictionary<string, object>
                        {
                            { "@prisonerId", prisonerId },
                            { "@entertainmentId", selectedItem.Id },
                            { "@staffId", staffId },
                            { "@scoreCost", requiredScore },
                            { "@beforeScore", currentScore },
                            { "@afterScore", currentScore - requiredScore },
                            { "@consumeTime", DateTime.Now }
                        },
                        transaction);

                    transaction.Commit();
                    MessageBox.Show("消费申请成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 清空输入框并刷新数据
                    _prisonerNumberTextBox.Clear();
                    _entertainmentComboBox.SelectedIndex = -1;
                    _staffNumberTextBox.Clear();
                    _currentScoreLabel.Text = "0";
                    _requiredScoreLabel.Text = "0";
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
                    cl.consume_time,
                    p.number as prisoner_number,
                    p.name as prisoner_name,
                    ei.name as entertainment_name,
                    cl.consume_score as score_cost,
                    s.staff_number as staff_number
                FROM consume_logs cl
                LEFT JOIN prisoners p ON cl.prisoner_id = p.id
                LEFT JOIN entertainment_items ei ON cl.entertainment_item_id = ei.id
                LEFT JOIN staffs s ON cl.staff_id = s.id
                WHERE p.prison_id = @prisonId
                ORDER BY cl.consume_time DESC",
                new Dictionary<string, object> { { "@prisonId", _prisonId } });

            if (dt != null)
            {
                _historyGrid.Rows.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    _historyGrid.Rows.Add(
                        Convert.ToDateTime(row["consume_time"]).ToString("yyyy-MM-dd HH:mm:ss"),
                        row["prisoner_number"],
                        row["prisoner_name"],
                        row["entertainment_name"],
                        row["score_cost"],
                        row["staff_number"]);

                }
            }
        }
    }
}
