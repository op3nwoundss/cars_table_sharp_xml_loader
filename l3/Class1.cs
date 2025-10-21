using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace l3
{
    public class DataGridViewProgressBarColumn : DataGridViewColumn
    {
        public DataGridViewProgressBarColumn() : base(new DataGridViewProgressBarCell())
        {
        }
    }

    public class DataGridViewProgressBarCell : DataGridViewTextBoxCell
    {
        protected override void Paint(Graphics graphics, Rectangle clipBounds, Rectangle cellBounds,
            int rowIndex, DataGridViewElementStates cellState, object value, object formattedValue,
            string errorText, DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle advancedBorderStyle,
            DataGridViewPaintParts paintParts)
        {
            base.Paint(graphics, clipBounds, cellBounds, rowIndex, cellState, value, formattedValue, errorText,
                cellStyle, advancedBorderStyle, paintParts);

            int progressValue = value != null ? Convert.ToInt32(value) : 0;
            float percentage = progressValue / 100.0f;

            Rectangle barBounds = new Rectangle(cellBounds.X + 2, cellBounds.Y + 2,
                (int)((cellBounds.Width - 4) * percentage), cellBounds.Height - 4);

            Rectangle barBounds2 = new Rectangle(cellBounds.X, cellBounds.Y, (int)((cellBounds.Width)*percentage), cellBounds.Height);

            using (Brush brush2 = new SolidBrush(Color.Black))
            {
                graphics.FillRectangle(brush2, barBounds2);
            }

            using (Brush brush = new SolidBrush(Color.LimeGreen))
            {
                graphics.FillRectangle(brush, barBounds);
            }

            string text = $"{progressValue}%";
            TextRenderer.DrawText(graphics, text, cellStyle.Font, cellBounds, cellStyle.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
