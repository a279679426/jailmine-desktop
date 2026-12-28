using System;
using System.Collections.Generic;
using System.Windows.Forms;
using JailMineSystem.Models;
using JailMineSystem.Utils;

namespace JailMineSystem.Views
{
    public class StaffForm : Form
    {
        private int _prisonId;
        private int? _staffId;
        private TextBox _staffNumberTextBox;
        private TextBox _nameTextBox;
        private Button _saveButton;
        private Button _cancelButton;

        public StaffForm(int prisonId, int? staffId = null)
        {
            _prisonId = prisonId;
            _staffId = staffId;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(400, 200);
            this.Text = _staffId.HasValue ? "编辑民警" : "新增民警";
            this.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.ForeColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            GlassEffect.ApplyGlassEffect(this);

            // 工号
            var staffNumberLabel = new Label
            {
                Text = "工号：",
                Location = new System.Drawing.Point(30, 30),
                Size = new System.Drawing.Size(80, 25)
            };

            _staffNumberTextBox = new TextBox
            {
                Location = new System.Drawing.Point(120, 30),
                Size = new System.Drawing.Size(200, 25)
            };

            // 姓名
            var nameLabel = new Label
            {
                Text = "姓名：",
                Location = new System.Drawing.Point(30, 80),
                Size = new System.Drawing.Size(80, 25)
            };

            _nameTextBox = new TextBox
            {
                Location = new System.Drawing.Point(120, 80),
                Size = new System.Drawing.Size(200, 25)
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
                staffNumberLabel, _staffNumberTextBox,
                nameLabel, _nameTextBox,
                _saveButton, _cancelButton
            });

            this.ResumeLayout(false);
        }

        private void LoadData()
        {
            if (_staffId.HasValue)
            {
                var data = DatabaseManager.Instance.ExecuteQuery(
                    "SELECT * FROM staffs WHERE id = @id",
                    new Dictionary<string, object> { { "@id", _staffId.Value } });

                if (data.Rows.Count > 0)
                {
                    _staffNumberTextBox.Text = data.Rows[0]["staff_number"].ToString();
                    _nameTextBox.Text = data.Rows[0]["name"].ToString();
                }
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_staffNumberTextBox.Text))
            {
                MessageBox.Show("请输入工号", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(_nameTextBox.Text))
            {
                MessageBox.Show("请输入姓名", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_staffId.HasValue)
                {
                    // 更新
                    DatabaseManager.Instance.ExecuteNonQuery(
                        "UPDATE staffs SET staff_number = @staffNumber, name = @name, update_time = @updateTime WHERE id = @id",
                        new Dictionary<string, object>
                        {
                            { "@staffNumber", _staffNumberTextBox.Text },
                            { "@name", _nameTextBox.Text },
                            { "@updateTime", DateTime.Now },
                            { "@id", _staffId.Value }
                        });
                }
                else
                {
                    // 新增
                    DatabaseManager.Instance.ExecuteNonQuery(
                        "INSERT INTO staffs (staff_number, name, prison_id, create_time) VALUES (@staffNumber, @name, @prisonId, @createTime)",
                        new Dictionary<string, object>
                        {
                            { "@staffNumber", _staffNumberTextBox.Text },
                            { "@name", _nameTextBox.Text },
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
