using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using ClosedXML.Excel;

namespace JailMineSystem.Utils
{
    public class LogExporter
    {
        private readonly DatabaseManager _dbManager;

        public LogExporter()
        {
            _dbManager = DatabaseManager.Instance;
        }

        public LogExporter(DatabaseManager dbManager)
        {
            _dbManager = dbManager;
        }

        public void ExportLogs(string filePath, DateTime startDate, DateTime endDate)
        {
            using (var workbook = new XLWorkbook())
            {
                // 导出积分变更日志
                var scoreSheet = workbook.Worksheets.Add("积分变更记录");
                ExportScoreLogs(scoreSheet, startDate, endDate);

                // 导出消费记录
                var consumeSheet = workbook.Worksheets.Add("消费记录");
                ExportConsumeLogs(consumeSheet, startDate, endDate);

                workbook.SaveAs(filePath);
            }
        }

        private void ExportScoreLogs(IXLWorksheet sheet, DateTime startDate, DateTime endDate)
        {
            // 设置表头
            sheet.Cell(1, 1).Value = "时间";
            sheet.Cell(1, 2).Value = "犯人编号";
            sheet.Cell(1, 3).Value = "犯人姓名";
            sheet.Cell(1, 4).Value = "变更积分";
            sheet.Cell(1, 5).Value = "变更原因";
            sheet.Cell(1, 6).Value = "操作人";

            var query = @"SELECT sl.operate_time, p.number, p.name, sl.change_score, sl.reason, s.name as staff_name 
                         FROM score_logs sl 
                         JOIN prisoners p ON sl.prisoner_id = p.id 
                         JOIN staffs s ON sl.staff_id = s.id 
                         WHERE sl.operate_time BETWEEN @startDate AND @endDate 
                         ORDER BY sl.operate_time DESC";

            var parameters = new Dictionary<string, object>
            {
                { "@startDate", startDate },
                { "@endDate", endDate }
            };

            int row = 2;
            var dataTable = _dbManager.ExecuteQuery(query, parameters);
            if (dataTable != null)
            {
                foreach (DataRow dataRow in dataTable.Rows)
                {
                    sheet.Cell(row, 1).Value = Convert.ToDateTime(dataRow["operate_time"]).ToString("yyyy-MM-dd HH:mm:ss");
                    sheet.Cell(row, 2).Value = dataRow["number"].ToString();
                    sheet.Cell(row, 3).Value = dataRow["name"].ToString();
                    sheet.Cell(row, 4).Value = Convert.ToInt32(dataRow["change_score"]);
                    sheet.Cell(row, 5).Value = dataRow["reason"].ToString();
                    sheet.Cell(row, 6).Value = dataRow["staff_name"].ToString();
                    row++;
                }
            }

            // 设置样式
            var range = sheet.Range(1, 1, row - 1, 6);
            range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            range.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            range.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

            // 设置最小列宽并自动调整
            var columns = sheet.Columns(1, 6);
            columns.Width = 25;
            columns.AdjustToContents(25, 100);

            // 单独设置时间列和原因列的宽度
            sheet.Column(1).Width = 35;  // 时间列
            sheet.Column(5).Width = 40;  // 原因列

            // 设置表头样式
            var headerRow = sheet.Row(1);
            headerRow.Style.Font.Bold = true;
            headerRow.Style.Fill.BackgroundColor = XLColor.LightGray;
        }

        private void ExportConsumeLogs(IXLWorksheet sheet, DateTime startDate, DateTime endDate)
        {
            // 设置表头
            sheet.Cell(1, 1).Value = "时间";
            sheet.Cell(1, 2).Value = "犯人编号";
            sheet.Cell(1, 3).Value = "犯人姓名";
            sheet.Cell(1, 4).Value = "项目名称";
            sheet.Cell(1, 5).Value = "消费积分";
            sheet.Cell(1, 6).Value = "审批人";

            var query = @"SELECT cl.consume_time, p.number, p.name, ei.name as item_name, ei.required_score, s.name as staff_name 
                         FROM consume_logs cl 
                         JOIN prisoners p ON cl.prisoner_id = p.id 
                         JOIN entertainment_items ei ON cl.id = ei.id 
                         JOIN staffs s ON cl.staff_id = s.id 
                         WHERE cl.consume_time BETWEEN @startDate AND @endDate 
                         ORDER BY cl.consume_time DESC";

            var parameters = new Dictionary<string, object>
            {
                { "@startDate", startDate },
                { "@endDate", endDate }
            };

            int row = 2;
            var dataTable = _dbManager.ExecuteQuery(query, parameters);
            if (dataTable != null)
            {
                foreach (DataRow dataRow in dataTable.Rows)
                {
                    sheet.Cell(row, 1).Value = Convert.ToDateTime(dataRow["consume_time"]).ToString("yyyy-MM-dd HH:mm:ss");
                    sheet.Cell(row, 2).Value = dataRow["number"].ToString();
                    sheet.Cell(row, 3).Value = dataRow["name"].ToString();
                    sheet.Cell(row, 4).Value = dataRow["item_name"].ToString();
                    sheet.Cell(row, 5).Value = Convert.ToInt32(dataRow["required_score"]);
                    sheet.Cell(row, 6).Value = dataRow["staff_name"].ToString();
                    row++;
                }
            }

            // 设置样式
            var range = sheet.Range(1, 1, row - 1, 6);
            range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            range.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            range.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

            // 设置最小列宽并自动调整
            var columns = sheet.Columns(1, 6);
            columns.Width = 25;
            columns.AdjustToContents(25, 100);

            // 单独设置时间列的宽度
            sheet.Column(1).Width = 35;  // 时间列

            // 设置表头样式
            var headerRow = sheet.Row(1);
            headerRow.Style.Font.Bold = true;
            headerRow.Style.Fill.BackgroundColor = XLColor.LightGray;
        }
    }
}
