using System;
using System.Drawing;
using System.Windows.Forms;

namespace JailMineSystem.Utils
{
    public static class GlassEffect
    {
        public static void ApplyGlassEffect(Control control)
        {
            control.BackColor = Color.FromArgb(17, 24, 39);
            
            if (control is Panel panel)
            {
                panel.Paint += (s, e) => {
                    using (var brush = new SolidBrush(Color.FromArgb(30, Color.White)))
                    {
                        e.Graphics.FillRectangle(brush, panel.ClientRectangle);
                    }
                };
            }

            // 递归应用到子控件
            foreach (Control child in control.Controls)
            {
                if (child is Panel || child is GroupBox)
                {
                    child.BackColor = Color.FromArgb(30, 41, 59, 180);
                    child.Paint += (s, e) => {
                        using (var brush = new SolidBrush(Color.FromArgb(20, Color.White)))
                        {
                            e.Graphics.FillRectangle(brush, child.ClientRectangle);
                        }
                    };
                }
                else if (child is TextBox || child is ComboBox)
                {
                    child.BackColor = Color.FromArgb(55, 65, 81);
                    child.ForeColor = Color.White;
                }
                else if (child is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.BackColor = Color.FromArgb(79, 70, 229);
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.BorderSize = 0;
                }
                else if (child is Label)
                {
                    child.BackColor = Color.Transparent;
                    child.ForeColor = Color.White;
                }
                else if (child is DataGridView grid)
                {
                    grid.BackgroundColor = Color.FromArgb(30, 41, 59);
                    grid.GridColor = Color.FromArgb(55, 65, 81);
                    grid.DefaultCellStyle.BackColor = Color.FromArgb(17, 24, 39);
                    grid.DefaultCellStyle.ForeColor = Color.White;
                    grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(55, 65, 81);
                    grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    grid.EnableHeadersVisualStyles = false;
                }
            }
        }
    }
}
