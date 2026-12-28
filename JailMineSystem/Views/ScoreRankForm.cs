using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using JailMineSystem.Models;
using JailMineSystem.Utils;
using ClosedXML.Excel;

namespace JailMineSystem.Views
{
    public partial class ScoreRankForm : Form
    {
        private readonly int _prisonId;
        private DataGridView _rankGrid;
        private ComboBox _timeRangeComboBox;
        private Button _exportButton;

        public ScoreRankForm(int prisonId)
        {
            _prisonId = prisonId;
            InitializeComponent();
            InitializeUI();
            this.Load += ScoreRankForm_Load;
        }

        private void ScoreRankForm_Load(object sender, EventArgs e)
        {
            LoadRankData();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Name = "ScoreRankForm";
            this.Text = "积分排名";
            this.ResumeLayout(false);
        }

        private void InitializeUI()
        {
            // 设置窗体属性
            this.BackColor = Color.FromArgb(30, 41, 59);
            this.ForeColor = Color.White;
            this.Font = new Font("Microsoft YaHei UI", 9F);

            // 创建工具栏
            Panel toolPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                Padding = new Padding(20, 10, 20, 10),
                BackColor = Color.FromArgb(30, 41, 59)
            };

            // 创建时间范围选择
            Label timeRangeLabel = new Label
            {
                Text = "时间范围:",
                AutoSize = true,
                Location = new Point(20, 20)
            };

            _timeRangeComboBox = new ComboBox
            {
                Location = new Point(100, 17),
                Size = new Size(150, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(55, 65, 81),
                ForeColor = Color.White
            };
            _timeRangeComboBox.Items.AddRange(new object[] { "全部", "本月", "本年度" });
            _timeRangeComboBox.SelectedIndex = 0;
            _timeRangeComboBox.SelectedIndexChanged += TimeRange_SelectedIndexChanged;

            // 创建导出按钮
            _exportButton = new Button
            {
                Text = "导出Excel",
                Location = new Point(270, 15),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _exportButton.FlatAppearance.BorderSize = 0;
            _exportButton.Click += ExportButton_Click;

            // 添加控件到工具栏
            toolPanel.Controls.Add(timeRangeLabel);
            toolPanel.Controls.Add(_timeRangeComboBox);
            toolPanel.Controls.Add(_exportButton);

            // 创建排名网格
            _rankGrid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.Black,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                GridColor = Color.FromArgb(55, 65, 81),
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            };

            // 设置表格样式
            _rankGrid.DefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            _rankGrid.DefaultCellStyle.ForeColor = Color.White;
            _rankGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(55, 65, 81);
            _rankGrid.DefaultCellStyle.SelectionForeColor = Color.White;
            _rankGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            _rankGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _rankGrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 41, 59);
            _rankGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
            _rankGrid.ColumnHeadersHeight = 40;

            // 添加列
            _rankGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Rank",
                HeaderText = "排名",
                Width = 60
            });
            _rankGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Number",
                HeaderText = "犯人编号",
                Width = 100
            });
            _rankGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Name",
                HeaderText = "姓名",
                Width = 100
            });
            _rankGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Score",
                HeaderText = "当前积分",
                Width = 80
            });
            _rankGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ScoreChange",
                HeaderText = "积分变动",
                Width = 80
            });

            // 添加控件到窗体
            this.Controls.Add(_rankGrid);
            this.Controls.Add(toolPanel);
        }

        private class RankData
        {
            public string Number { get; set; }
            public string Name { get; set; }
            public int Score { get; set; }
            public int ScoreChange { get; set; }
        }

        private List<RankData> FetchRankData()
        {
            var result = new List<RankData>();
            string startDate = _timeRangeComboBox.SelectedIndex switch
            {
                1 => DateTime.Now.ToString("yyyy-MM-01"), // 本月
                2 => DateTime.Now.ToString("yyyy-01-01"), // 本年度
                _ => null
            };

            string sql = @"SELECT 
                p.number,
                p.name,
                COALESCE(p.score, 0) as score,
                COALESCE((SELECT SUM(change_score) FROM score_logs sl WHERE sl.prisoner_id = p.id
                    {0}), 0) as score_change
                FROM prisoners p
                WHERE p.prison_id = @prisonId
                ORDER BY p.score DESC;";

            string timeFilter = startDate != null ? "AND sl.operate_time >= @startDate" : "";
            sql = string.Format(sql, timeFilter);

            using var connection = DatabaseManager.Instance.GetConnection();
            if (connection == null)
            {
                throw new InvalidOperationException("数据库连接未初始化");
            }
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.Parameters.AddWithValue("@prisonId", _prisonId);
            if (startDate != null)
            {
                command.Parameters.AddWithValue("@startDate", startDate);
            }

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                result.Add(new RankData
                {
                    Number = reader.GetString(0),
                    Name = reader.GetString(1),
                    Score = reader.IsDBNull(2) ? 0 : reader.GetInt32(2),
                    ScoreChange = reader.IsDBNull(3) ? 0 : reader.GetInt32(3)
                });
            }

            return result;
        }

        private void UpdateGridUI(List<RankData> data)
        {
            _rankGrid.Rows.Clear();
            if (data.Count == 0)
            {
                var row = new DataGridViewRow();
                row.CreateCells(_rankGrid);
                row.Cells[0].Value = "-";
                row.Cells[1].Value = "暂无数据";
                row.Cells[2].Value = "-";
                row.Cells[3].Value = 0;
                row.Cells[4].Value = 0;
                _rankGrid.Rows.Add(row);
                return;
            }

            int rank = 1;
            foreach (var item in data)
            {
                var row = new DataGridViewRow();
                row.CreateCells(_rankGrid);
                row.Cells[0].Value = rank++;
                row.Cells[1].Value = item.Number;
                row.Cells[2].Value = item.Name;
                row.Cells[3].Value = item.Score;
                row.Cells[4].Value = item.ScoreChange;

                if (item.Score < 0)
                {
                    row.Cells[3].Style.ForeColor = Color.Red;
                }
                if (item.ScoreChange > 0)
                {
                    row.Cells[4].Style.ForeColor = Color.LightGreen;
                }
                else if (item.ScoreChange < 0)
                {
                    row.Cells[4].Style.ForeColor = Color.Red;
                }

                _rankGrid.Rows.Add(row);
            }
        }

        private void LoadRankData()
        {
            try
            {
                // 显示加载指示器
                _rankGrid.Rows.Clear();
                var loadingRow = new DataGridViewRow();
                loadingRow.CreateCells(_rankGrid);
                loadingRow.Cells[1].Value = "正在加载数据...";
                _rankGrid.Rows.Add(loadingRow);

                // 获取数据并更新UI
                var data = FetchRankData();
                UpdateGridUI(data);
            }
            catch (SQLiteException ex)
            {
                string errorMessage = $"数据库操作失败：{ex.Message}\n错误代码：{ex.ErrorCode}\n请检查数据库连接是否正常。";
                MessageBox.Show(errorMessage, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                System.Diagnostics.Debug.WriteLine($"[ScoreRankForm] SQLite错误：{errorMessage}");
                UpdateGridUI(new List<RankData>());
            }
            catch (InvalidOperationException ex)
            {
                string errorMessage = $"数据库连接错误：{ex.Message}\n请确保已正确初始化数据库。";
                MessageBox.Show(errorMessage, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                System.Diagnostics.Debug.WriteLine($"[ScoreRankForm] 数据库连接错误：{errorMessage}");
                UpdateGridUI(new List<RankData>());
            }
            catch (Exception ex)
            {
                string errorMessage = $"加载数据失败：{ex.Message}\n异常类型：{ex.GetType().Name}\n请联系系统管理员。";
                MessageBox.Show(errorMessage, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                System.Diagnostics.Debug.WriteLine($"[ScoreRankForm] 未处理异常：{ex}\n{ex.StackTrace}");
                UpdateGridUI(new List<RankData>());
            }
        }

        private void TimeRange_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadRankData();
        }

        private void ExportButton_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog dialog = new SaveFileDialog
                {
                    Filter = "Excel文件|*.xlsx",
                    FileName = $"积分排名_{DateTime.Now:yyyyMMdd}.xlsx"
                })
                {
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        using (var workbook = new XLWorkbook())
                        {
                            var worksheet = workbook.Worksheets.Add("积分排名");

                            // 添加标题行
                            for (int i = 0; i < _rankGrid.Columns.Count; i++)
                            {
                                worksheet.Cell(1, i + 1).Value = _rankGrid.Columns[i].HeaderText;
                            }

                            // 添加数据行
                            for (int i = 0; i < _rankGrid.Rows.Count; i++)
                            {
                                for (int j = 0; j < _rankGrid.Columns.Count; j++)
                                {
                                    worksheet.Cell(i + 2, j + 1).Value = _rankGrid.Rows[i].Cells[j].Value?.ToString() ?? "";
                                }
                            }

                            // 设置样式
                            var range = worksheet.Range(1, 1, _rankGrid.Rows.Count + 1, _rankGrid.Columns.Count);
                            range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                            range.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                            range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            range.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                            // 设置最小列宽并自动调整
                            var columns = worksheet.Columns(1, _rankGrid.Columns.Count);
                            columns.Width = 25;
                            columns.AdjustToContents(25, 100);

                            // 设置表头样式
                            var headerRow = worksheet.Row(1);
                            headerRow.Style.Font.Bold = true;
                            headerRow.Style.Fill.BackgroundColor = XLColor.LightGray;

                            workbook.SaveAs(dialog.FileName);
                            MessageBox.Show("导出成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"导出失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
