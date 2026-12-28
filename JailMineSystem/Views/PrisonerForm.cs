using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using JailMineSystem.Utils;

namespace JailMineSystem.Views
{
    public partial class PrisonerForm : Form
    {
        private readonly int? _prisonerId;
        private readonly int _prisonId;
        private TextBox _numberTextBox;
        private TextBox _nameTextBox;
        private Button _saveButton;
        private Button _cancelButton;

        public PrisonerForm(int prisonId, int? prisonerId = null)
        {
            _prisonId = prisonId;
            _prisonerId = prisonerId;
            InitializeComponent();
            InitializeData();
        }

        private void InitializeComponent()
        {
            this.Text = _prisonerId.HasValue ? "编辑犯人信息" : "新增犯人";
            this.Size = new Size(400, 250);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(30, 41, 59);
            this.ForeColor = Color.White;
            this.Font = new Font("Microsoft YaHei UI", 9F);
            GlassEffect.ApplyGlassEffect(this);

            // 编号输入框
            var numberLabel = new Label
            {
                Text = "编号：",
                Location = new Point(30, 30),
                Size = new Size(60, 20)
            };

            _numberTextBox = new TextBox
            {
                Location = new Point(100, 30),
                Size = new Size(200, 20)
            };

            // 姓名输入框
            var nameLabel = new Label
            {
                Text = "姓名：",
                Location = new Point(30, 70),
                Size = new Size(60, 20)
            };

            _nameTextBox = new TextBox
            {
                Location = new Point(100, 70),
                Size = new Size(200, 20)
            };

            // 保存按钮
            _saveButton = new Button
            {
                Text = "保存",
                Location = new Point(100, 150),
                Size = new Size(75, 25),
                DialogResult = DialogResult.OK
            };
            _saveButton.Click += SaveButton_Click;

            // 取消按钮
            _cancelButton = new Button
            {
                Text = "取消",
                Location = new Point(200, 150),
                Size = new Size(75, 25),
                DialogResult = DialogResult.Cancel
            };

            // 添加控件
            this.Controls.AddRange(new Control[] {
                numberLabel,
                _numberTextBox,
                nameLabel,
                _nameTextBox,
                _saveButton,
                _cancelButton
            });
        }

        private void InitializeData()
        {
            if (_prisonerId.HasValue)
            {
                var dt = DatabaseManager.Instance.ExecuteQuery(
                    "SELECT number, name FROM prisoners WHERE id = @id",
                    new Dictionary<string, object> { { "@id", _prisonerId.Value } });

                if (dt?.Rows.Count > 0)
                {
                    _numberTextBox.Text = dt.Rows[0]["number"].ToString();
                    _nameTextBox.Text = dt.Rows[0]["name"].ToString();
                }
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_numberTextBox.Text) ||
                string.IsNullOrWhiteSpace(_nameTextBox.Text))
            {
                MessageBox.Show("请填写完整信息！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_prisonerId.HasValue)
                {
                    // 更新
                    DatabaseManager.Instance.ExecuteNonQuery(
                        "UPDATE prisoners SET number = @number, name = @name, update_time = @updateTime WHERE id = @id",
                        new Dictionary<string, object>
                        {
                            { "@number", _numberTextBox.Text },
                            { "@name", _nameTextBox.Text },
                            { "@updateTime", DateTime.Now },
                            { "@id", _prisonerId.Value }
                        });
                }
                else
                {
                    // 新增
                    DatabaseManager.Instance.ExecuteNonQuery(
                        "INSERT INTO prisoners (number, name, prison_id, score, create_time) VALUES (@number, @name, @prisonId, @score, @createTime)",
                        new Dictionary<string, object>
                        {
                            { "@number", _numberTextBox.Text },
                            { "@name", _nameTextBox.Text },
                            { "@prisonId", _prisonId },
                            { "@score", 0 },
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
    }
}
