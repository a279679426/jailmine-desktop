using System;
using System.Collections.Generic;
using System.Windows.Forms;
using JailMineSystem.Models;
using JailMineSystem.Utils;

namespace JailMineSystem.Views
{
    public class EntertainmentItemForm : Form
    {
        private int _prisonId;
        private int? _itemId;
        private TextBox _nameTextBox;
        private NumericUpDown _requiredScoreNumericUpDown;
        private Button _saveButton;
        private Button _cancelButton;

        public EntertainmentItemForm(int prisonId, int? itemId = null)
        {
            _prisonId = prisonId;
            _itemId = itemId;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(400, 200);
            this.Text = _itemId.HasValue ? "编辑娱乐项目" : "新增娱乐项目";
            this.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.ForeColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            GlassEffect.ApplyGlassEffect(this);

            // 项目名称
            var nameLabel = new Label
            {
                Text = "项目名称：",
                Location = new System.Drawing.Point(30, 30),
                Size = new System.Drawing.Size(80, 25)
            };

            _nameTextBox = new TextBox
            {
                Location = new System.Drawing.Point(120, 30),
                Size = new System.Drawing.Size(200, 25)
            };

            // 所需积分
            var requiredScoreLabel = new Label
            {
                Text = "所需积分：",
                Location = new System.Drawing.Point(30, 80),
                Size = new System.Drawing.Size(80, 25)
            };

            _requiredScoreNumericUpDown = new NumericUpDown
            {
                Location = new System.Drawing.Point(120, 80),
                Size = new System.Drawing.Size(200, 25),
                Minimum = 0,
                Maximum = 10000
            };

            // 按钮
            _saveButton = new Button
            {
                Text = "保存",
                Location = new System.Drawing.Point(120, 130),
                Size = new System.Drawing.Size(80, 30),
                BackColor = System.Drawing.Color.FromArgb(37, 99, 235)
            };
            _saveButton.Click += SaveButton_Click;

            _cancelButton = new Button
            {
                Text = "取消",
                Location = new System.Drawing.Point(240, 130),
                Size = new System.Drawing.Size(80, 30)
            };
            _cancelButton.Click += CancelButton_Click;

            // 添加控件
            this.Controls.AddRange(new Control[] {
                nameLabel, _nameTextBox,
                requiredScoreLabel, _requiredScoreNumericUpDown,
                _saveButton, _cancelButton
            });

            this.ResumeLayout(false);
        }

        private void LoadData()
        {
            if (_itemId.HasValue)
            {
                var data = DatabaseManager.Instance.ExecuteQuery(
                    "SELECT * FROM entertainment_items WHERE id = @id",
                    new Dictionary<string, object> { { "@id", _itemId.Value } });

                if (data.Rows.Count > 0)
                {
                    _nameTextBox.Text = data.Rows[0]["name"].ToString();
                    _requiredScoreNumericUpDown.Value = Convert.ToInt32(data.Rows[0]["required_score"]);
                }
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_nameTextBox.Text))
            {
                MessageBox.Show("请输入项目名称", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_itemId.HasValue)
                {
                    // 更新
                    DatabaseManager.Instance.ExecuteNonQuery(
                        "UPDATE entertainment_items SET name = @name, required_score = @requiredScore, update_time = @updateTime WHERE id = @id",
                        new Dictionary<string, object>
                        {
                            { "@name", _nameTextBox.Text },
                            { "@requiredScore", _requiredScoreNumericUpDown.Value },
                            { "@updateTime", DateTime.Now },
                            { "@id", _itemId.Value }
                        });
                }
                else
                {
                    // 新增
                    DatabaseManager.Instance.ExecuteNonQuery(
                        "INSERT INTO entertainment_items (name, required_score, prison_id, create_time) VALUES (@name, @requiredScore, @prisonId, @createTime)",
                        new Dictionary<string, object>
                        {
                            { "@name", _nameTextBox.Text },
                            { "@requiredScore", _requiredScoreNumericUpDown.Value },
                            { "@prisonId", _prisonId },
                            { "@createTime", DateTime.Now }
                        });
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
