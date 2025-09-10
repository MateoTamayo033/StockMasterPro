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
using System.Xml.Linq;

namespace StockMasterPro.Formularios
{
    public partial class SupplierForm : Form
    {
        private SqlConnection connection = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=StockMasterDB;Integrated Security=True");
        public SupplierForm()
        {
            InitializeComponent();
        }
        private void SupplierForm_Load(object sender, EventArgs e)
        {
            this.Text = "Gestión de Proveedores - StockMaster Pro";
            LoadSuppliers();
        }

        private void LoadSuppliers()
        {
            try
            {
                connection.Open();
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT id_proveedor, nombre, contacto, telefono, email, direccion FROM Proveedores WHERE activo = 1", connection);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvSuppliers.DataSource = dt;
                dgvSuppliers.Columns["id_proveedor"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar proveedores: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            EnableControls(true);
            ClearForm();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateData())
            {
                SaveSupplier();
                MessageBox.Show("Proveedor guardado correctamente.", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                EnableControls(false);
                LoadSuppliers();
            }
        }

        private bool ValidateData()
        {
            if (string.IsNullOrEmpty(txtName.Text))
            {
                MessageBox.Show("El nombre del proveedor es obligatorio.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void SaveSupplier()
        {
            try
            {
                connection.Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Proveedores (nombre, contacto, telefono, email, direccion) " +
                    "VALUES (@nombre, @contacto, @telefono, @email, @direccion)",
                connection);

                cmd.Parameters.AddWithValue("@nombre", txtName.Text);
                cmd.Parameters.AddWithValue("@contacto", txtContact.Text);
                cmd.Parameters.AddWithValue("@telefono", txtPhone.Text);
                cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@direccion", txtAddress.Text);

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar proveedor: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        private void EnableControls(bool enable)
        {
            txtName.Enabled = enable;
            txtContact.Enabled = enable;
            txtPhone.Enabled = enable;
            txtEmail.Enabled = enable;
            txtAddress.Enabled = enable;
            btnSave.Enabled = enable;
            btnCancel.Enabled = enable;
        }

        private void ClearForm()
        {
            txtName.Clear();
            txtContact.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            EnableControls(false);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchSuppliers();
        }

        private void SearchSuppliers()
        {
            try
            {
                connection.Open();
                string query = "SELECT id_proveedor, nombre, contacto, telefono, email, direccion " +
                               "FROM Proveedores WHERE activo = 1 AND nombre LIKE @search";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvSuppliers.DataSource = dt;
                dgvSuppliers.Columns["id_proveedor"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar proveedores: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        private void dgvSuppliers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSuppliers.Rows[e.RowIndex];
                txtName.Text = row.Cells["nombre"].Value.ToString();
                txtContact.Text = row.Cells["contacto"].Value.ToString();
                txtPhone.Text = row.Cells["telefono"].Value.ToString();
                txtEmail.Text = row.Cells["email"].Value.ToString();
                txtAddress.Text = row.Cells["direccion"].Value.ToString();

                EnableControls(true);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvSuppliers.CurrentRow != null)
            {
                if (MessageBox.Show("¿Está seguro de eliminar este proveedor?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int supplierId = Convert.ToInt32(dgvSuppliers.CurrentRow.Cells["id_proveedor"].Value);
                    DeleteSupplier(supplierId);
                }
            }
        }

        private void DeleteSupplier(int supplierId)
        {
            try
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Proveedores SET activo = 0 WHERE id_proveedor = @id", connection);
                cmd.Parameters.AddWithValue("@id", supplierId);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Proveedor eliminado correctamente.", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadSuppliers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar proveedor: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }
    }
}           