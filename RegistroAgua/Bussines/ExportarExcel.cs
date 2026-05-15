using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClosedXML.Excel;


namespace RegistroAgua.Bussines
{
    public class ExportarExcel
    {
        public void ExportarDataGridViewAExcel(DataGridView dgv, string rutaArchivo)
        {
            var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Datos");

            // Encabezados
            for (int col = 0; col < dgv.Columns.Count; col++)
            {
                ws.Cell(1, col + 1).Value = dgv.Columns[col].HeaderText;
                ws.Cell(1, col + 1).Style.Font.Bold = true;
            }

            // Filas
            for (int row = 0; row < dgv.Rows.Count; row++)
            {
                for (int col = 0; col < dgv.Columns.Count; col++)
                {
                    if (!dgv.Rows[row].IsNewRow)
                    {
                        ws.Cell(row + 2, col + 1).Value = dgv.Rows[row].Cells[col].Value?.ToString();
                    }
                }
            }

            // Autoajustar anchos
            ws.Columns().AdjustToContents();

            // Guardar archivo
            wb.SaveAs(rutaArchivo);

            MessageBox.Show("Exportación a Excel completada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

    }
}
