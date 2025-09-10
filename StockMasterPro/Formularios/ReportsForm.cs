using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StockMasterPro.Formularios
{
    public partial class ReportsForm : Form
    {
        private SqlConnection connection = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=StockMasterDB;Integrated Security=True");
        public ReportsForm()
        {
            InitializeComponent();
        }
        private void ReportsForm_Load(object sender, EventArgs e)
        {
            this.Text = "Reportes - StockMaster Pro";
            dtpFrom.Value = DateTime.Today.AddDays(-30);
            dtpTo.Value = DateTime.Today;
            LoadStockReport();
        }

        private void LoadStockReport()
        {
            try
            {
                connection.Open();
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM vwStockActual", connection);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvReport.DataSource = dt;
                FormatStockGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar reporte de stock: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        private void FormatStockGrid()
        {
            foreach (DataGridViewRow row in dgvReport.Rows)
            {
                if (row.Cells["estado_stock"].Value != null)
                {
                    string estado = row.Cells["estado_stock"].Value.ToString();
                    if (estado == "CRÍTICO")
                    {
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.LightCoral;
                    }
                    else if (estado == "BAJO")
                    {
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.LightYellow;
                    }
                }
            }
        }

        private void btnStockReport_Click(object sender, EventArgs e)
        {
            LoadStockReport();
            lblReportTitle.Text = "Reporte de Stock Actual";
        }

        private void btnMovementsReport_Click(object sender, EventArgs e)
        {
            LoadMovementsReport();
            lblReportTitle.Text = "Reporte de Movimientos";
        }

        private void LoadMovementsReport()
        {
            try
            {
                connection.Open();
                string query = @"SELECT m.fecha, p.nombre as producto, 
                                CASE m.tipo 
                                    WHEN 'E' THEN 'Entrada' 
                                    WHEN 'S' THEN 'Salida' 
                                    WHEN 'A' THEN 'Ajuste' 
                                END as tipo,
                                m.cantidad, m.usuario, m.justificacion
                                FROM Movimientos m
                                INNER JOIN Productos p ON m.id_producto = p.id_producto
                                WHERE m.fecha BETWEEN @from AND @to
                                ORDER BY m.fecha DESC";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@from", dtpFrom.Value);
                cmd.Parameters.AddWithValue("@to", dtpTo.Value.AddDays(1));

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvReport.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar reporte de movimientos: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportToExcel();
        }

        private void ExportToExcel()
        {
            try
            {
                // Crear un archivo CSV (simulando exportación a Excel)
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Archivo CSV (*.csv)|*.csv";
                saveFileDialog.Title = "Exportar reporte";
                saveFileDialog.FileName = "Reporte_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter writer = new StreamWriter(saveFileDialog.FileName, false, System.Text.Encoding.UTF8))
                    {
                        // Escribir encabezados
                        for (int i = 0; i < dgvReport.Columns.Count; i++)
                        {
                            writer.Write(dgvReport.Columns[i].HeaderText);
                            if (i < dgvReport.Columns.Count - 1)
                            {
                                writer.Write(",");
                            }
                        }
                        writer.WriteLine();

                        // Escribir datos
                        foreach (DataGridViewRow row in dgvReport.Rows)
                        {
                            for (int i = 0; i < dgvReport.Columns.Count; i++)
                            {
                                if (row.Cells[i].Value != null)
                                {
                                    writer.Write("\"" + row.Cells[i].Value.ToString().Replace("\"", "\"\"") + "\"");
                                }

                                if (i < dgvReport.Columns.Count - 1)
                                {
                                    writer.Write(",");
                                }
                            }
                            writer.WriteLine();
                        }
                    }

                    MessageBox.Show("Reporte exportado correctamente.", "Éxito",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Abrir el archivo exportado
                    Process.Start(saveFileDialog.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al exportar reporte: " + ex.Message);
            }
        }

        private void btnExportPDF_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Funcionalidad de exportación a PDF en desarrollo.", "Información",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            if (lblReportTitle.Text == "Reporte de Movimientos")
            {
                LoadMovementsReport();
            }
        }
    }
}