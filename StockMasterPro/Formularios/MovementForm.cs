using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StockMasterPro.Formularios
{
    public partial class MovementForm : Form
    {
        private SqlConnection connection = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=StockMasterDB;Integrated Security=True");
        public MovementForm()
        {
            InitializeComponent();
        }
        private void MovementForm_Load(object sender, EventArgs e)
        {
            this.Text = "Gestión de Movimientos - StockMaster Pro";
            LoadProducts();
            LoadMovements();
            dtpFrom.Value = DateTime.Today.AddDays(-30);
            dtpTo.Value = DateTime.Today;
        }

        private void LoadProducts()
        {
            try
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("SELECT id_producto, nombre FROM Productos WHERE activo = 1", connection);
                SqlDataReader reader = cmd.ExecuteReader();

                cmbProduct.Items.Clear();
                while (reader.Read())
                {
                    cmbProduct.Items.Add(new
                    {
                        Id = reader["id_producto"],
                        Name = reader["nombre"].ToString()
                    });
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        private void LoadMovements()
        {
            try
            {
                connection.Open();
                string query = @"SELECT m.id_movimiento, p.nombre as producto, 
                                CASE m.tipo 
                                    WHEN 'E' THEN 'Entrada' 
                                    WHEN 'S' THEN 'Salida' 
                                    WHEN 'A' THEN 'Ajuste' 
                                END as tipo,
                                m.cantidad, m.fecha, m.usuario, m.justificacion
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

                dgvMovements.DataSource = dt;
                dgvMovements.Columns["id_movimiento"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar movimientos: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateData())
            {
                SaveMovement();
                MessageBox.Show("Movimiento registrado correctamente.", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadMovements();
            }
        }

        private bool ValidateData()
        {
            if (cmbProduct.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un producto.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("La cantidad debe ser un valor numérico mayor a cero.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrEmpty(txtJustification.Text) && rbAdjustment.Checked)
            {
                MessageBox.Show("La justificación es obligatoria para ajustes.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void SaveMovement()
        {
            try
            {
                connection.Open();

                dynamic selectedProduct = cmbProduct.SelectedItem;
                string movementType = rbEntry.Checked ? "E" : (rbExit.Checked ? "S" : "A");

                // Registrar movimiento
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Movimientos (id_producto, tipo, cantidad, usuario, justificacion) " +
                    "VALUES (@id_producto, @tipo, @cantidad, @usuario, @justificacion)",
                    connection);

                cmd.Parameters.AddWithValue("@id_producto", selectedProduct.Id);
                cmd.Parameters.AddWithValue("@tipo", movementType);
                cmd.Parameters.AddWithValue("@cantidad", int.Parse(txtQuantity.Text));
                cmd.Parameters.AddWithValue("@usuario", "admin"); // En una app real, usaríamos el usuario autenticado
                cmd.Parameters.AddWithValue("@justificacion", txtJustification.Text);

                cmd.ExecuteNonQuery();

                // Actualizar stock del producto
                string updateQuery = movementType == "E"
                    ? "UPDATE Productos SET stock_actual = stock_actual + @cantidad WHERE id_producto = @id_producto"
                    : "UPDATE Productos SET stock_actual = stock_actual - @cantidad WHERE id_producto = @id_producto";

                SqlCommand updateCmd = new SqlCommand(updateQuery, connection);
                updateCmd.Parameters.AddWithValue("@cantidad", int.Parse(txtQuantity.Text));
                updateCmd.Parameters.AddWithValue("@id_producto", selectedProduct.Id);

                updateCmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar movimiento: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        private void ClearForm()
        {
            cmbProduct.SelectedIndex = -1;
            txtQuantity.Clear();
            txtJustification.Clear();
            rbEntry.Checked = true;
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            LoadMovements();
        }

        private void rbAdjustment_CheckedChanged(object sender, EventArgs e)
        {
            txtJustification.Enabled = rbAdjustment.Checked;
            if (!rbAdjustment.Checked)
            {
                txtJustification.Clear();
            }
        }
    }
} 