using System;
using System.Collections.Generic;
using System.Windows.Forms;
using JailMineSystem.Models;
using JailMineSystem.Utils;

namespace JailMineSystem.Views
{
    public class PrisonForm : Form
    {
        private int? _prisonId;
        private TextBox _nameTextBox;
        private TextBox _addressTextBox;
        private NumericUpDown _capacityNumericUpDown;
        private Button _saveButton;
        private Button _cancelButton;

        public PrisonForm(int? prisonId = null)
        {
            _prisonId = prisonId;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(400, 250);
            this.Text = _prisonId.HasValue ? "编辑监狱" : "新增监狱";
            this.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.ForeColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            GlassEffect.ApplyGlassEffect(this);

            // 名称
            var nameLabel = new Label
            {
                Text = "监狱名称：",
                Location = new System.Drawing.Point(30, 30),
                Size = new System.Drawing.Size(80, 25)
            };

            _nameTextBox = new TextBox
            {
                Location = new System.Drawing.Point(120, 30),
                Size = new System.Drawing.Size(200, 25)
            };

            // 地址
            var addressLabel = new Label
            {
                Text = "地址：",
                Location = new System.Drawing.Point(30, 80),
                Size = new System.Drawing.Size(80, 25)
            };

            _addressTextBox = new TextBox
            {
                Location = new System.Drawing.Point(120, 80),
                Size = new System.Drawing.Size(200, 25)
            };

            // 容量
            var capacityLabel = new Label
            {
                Text = "容量：",
                Location = new System.Drawing.Point(30, 130),
                Size = new System.Drawing.Size(80, 25)
            };

            _capacityNumericUpDown = new NumericUpDown
            {
                Location = new System.Drawing.Point(120, 130),
                Size = new System.Drawing.Size(200, 25),
                Minimum = 1,
                Maximum = 10000
            };

            // 按钮
            _saveButton = new Button
            {
                Text = "保存",
                Location = new System.Drawing.Point(120, 180),
                Size = new System.Drawing.Size(80, 30),
                BackColor = System.Drawing.Color.FromArgb(37, 99, 235)
            };
            _saveButton.Click += SaveButton_Click;

            _cancelButton = new Button
            {
                Text = "取消",
                Location = new System.Drawing.Point(240, 180),
                Size = new System.Drawing.Size(80, 30)
            };
            _cancelButton.Click += CancelButton_Click;

            // 添加控件
            this.Controls.AddRange(new Control[] {
                nameLabel, _nameTextBox,
                addressLabel, _addressTextBox,
                capacityLabel, _capacityNumericUpDown,
                _saveButton, _cancelButton
            });

            this.ResumeLayout(false);
        }

        private void LoadData()
        {
            if (_prisonId.HasValue)
            {
                var data = DatabaseManager.Instance.ExecuteQuery(
                    "SELECT * FROM prisons WHERE id = @id",
                    new Dictionary<string, object> { { "@id", _prisonId.Value } });

                if (data.Rows.Count > 0)
                {
                    _nameTextBox.Text = data.Rows[0]["name"].ToString();
                    _addressTextBox.Text = data.Rows[0]["address"].ToString();
                    _capacityNumericUpDown.Value = Convert.ToInt32(data.Rows[0]["capacity"]);
                }
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_nameTextBox.Text))
            {
                MessageBox.Show("请输入监狱名称", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(_addressTextBox.Text))
            {
                MessageBox.Show("请输入地址", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_prisonId.HasValue)
                {
                    // 更新
                    DatabaseManager.Instance.ExecuteNonQuery(
                        "UPDATE prisons SET name = @name, address = @address, capacity = @capacity, update_time = @updateTime WHERE id = @id",
                        new Dictionary<string, object>
                        {
                            { "@name", _nameTextBox.Text },
                            { "@address", _addressTextBox.Text },
                            { "@capacity", _capacityNumericUpDown.Value },
                            { "@updateTime", DateTime.Now },
                            { "@id", _prisonId.Value }
                        });
                }
                else
                {
                    // 新增
                    DatabaseManager.Instance.ExecuteNonQuery(
                        "INSERT INTO prisons (name, address, capacity, create_time) VALUES (@name, @address, @capacity, @createTime)",
                        new Dictionary<string, object>
                        {
                            { "@name", _nameTextBox.Text },
                            { "@address", _addressTextBox.Text },
                            { "@capacity", _capacityNumericUpDown.Value },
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
