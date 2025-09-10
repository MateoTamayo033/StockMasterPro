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
    public partial class ProductForm : Form
    {
        private SqlConnection connection = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=StockMasterDB;Integrated Security=True");
        public ProductForm()

        {
            InitializeComponent();
        }
        private void ProductForm_Load(object sender, EventArgs e)
        {
            this.Text = "Gestión de Productos - StockMaster Pro";
            LoadCategories();
            LoadSuppliers();
            LoadProducts();
        }

        private void LoadCategories()
        {
            try
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("SELECT id_categoria, nombre FROM Categorias WHERE activo = 1", connection);
                SqlDataReader reader = cmd.ExecuteReader();

                cmbCategory.Items.Clear();
                while (reader.Read())
                {
                    cmbCategory.Items.Add(new
                    {
                        Id = reader["id_categoria"],
                        Name = reader["nombre"].ToString()
                    });
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar categorías: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        private void LoadSuppliers()
        {
            try
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("SELECT id_proveedor, nombre FROM Proveedores WHERE activo = 1", connection);
                SqlDataReader reader = cmd.ExecuteReader();

                cmbSupplier.Items.Clear();
                while (reader.Read())
                {
                    cmbSupplier.Items.Add(new
                    {
                        Id = reader["id_proveedor"],
                        Name = reader["nombre"].ToString()
                    });
                }
                reader.Close();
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

        private void LoadProducts()
        {
            try
            {
                connection.Open();
                string query = @"SELECT p.id_producto, p.nombre, p.descripcion, c.nombre as categoria, 
                                prov.nombre as proveedor, p.precio, p.stock_actual, p.stock_minimo, p.codigo_barras
                                FROM Productos p
                                INNER JOIN Categorias c ON p.id_categoria = c.id_categoria
                                INNER JOIN Proveedores prov ON p.id_proveedor = prov.id_proveedor
                                WHERE p.activo = 1";

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvProducts.DataSource = dt;
                dgvProducts.Columns["id_producto"].Visible = false;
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

        private void btnNew_Click(object sender, EventArgs e)
        {
            EnableControls(true);
            ClearForm();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateData())
            {
                SaveProduct();
                MessageBox.Show("Producto guardado correctamente.", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                EnableControls(false);
                LoadProducts();
            }
        }

        private bool ValidateData()
        {
            if (string.IsNullOrEmpty(txtName.Text))
            {
                MessageBox.Show("El nombre del producto es obligatorio.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (cmbCategory.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar una categoría.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (cmbSupplier.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un proveedor.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("El precio debe ser un valor numérico mayor a cero.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void SaveProduct()
        {
            try
            {
                connection.Open();

                dynamic selectedCategory = cmbCategory.SelectedItem;
                dynamic selectedSupplier = cmbSupplier.SelectedItem;

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Productos (nombre, descripcion, id_categoria, id_proveedor, precio, stock_actual, stock_minimo, codigo_barras) " +
                    "VALUES (@nombre, @descripcion, @id_categoria, @id_proveedor, @precio, @stock_actual, @stock_minimo, @codigo_barras)",
                connection);

                cmd.Parameters.AddWithValue("@nombre", txtName.Text);
                cmd.Parameters.AddWithValue("@descripcion", txtDescription.Text);
                cmd.Parameters.AddWithValue("@id_categoria", selectedCategory.Id);
                cmd.Parameters.AddWithValue("@id_proveedor", selectedSupplier.Id);
                cmd.Parameters.AddWithValue("@precio", decimal.Parse(txtPrice.Text));
                cmd.Parameters.AddWithValue("@stock_actual", int.Parse(txtStock.Text));
                cmd.Parameters.AddWithValue("@stock_minimo", int.Parse(txtMinStock.Text));
                cmd.Parameters.AddWithValue("@codigo_barras", txtBarcode.Text);

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar producto: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        private void EnableControls(bool enable)
        {
            txtName.Enabled = enable;
            txtDescription.Enabled = enable;
            cmbCategory.Enabled = enable;
            cmbSupplier.Enabled = enable;
            txtPrice.Enabled = enable;
            txtStock.Enabled = enable;
            txtMinStock.Enabled = enable;
            txtBarcode.Enabled = enable;
            btnSave.Enabled = enable;
            btnCancel.Enabled = enable;
        }

        private void ClearForm()
        {
            txtName.Clear();
            txtDescription.Clear();
            cmbCategory.SelectedIndex = -1;
            cmbSupplier.SelectedIndex = -1;
            txtPrice.Clear();
            txtStock.Text = "0";
            txtMinStock.Text = "5";
            txtBarcode.Clear();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            EnableControls(false);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchProducts();
        }

        private void SearchProducts()
        {
            try
            {
                connection.Open();
                string query = @"SELECT p.id_producto, p.nombre, p.descripcion, c.nombre as categoria, 
                                prov.nombre as proveedor, p.precio, p.stock_actual, p.stock_minimo, p.codigo_barras
                                FROM Productos p
                                INNER JOIN Categorias c ON p.id_categoria = c.id_categoria
                                INNER JOIN Proveedores prov ON p.id_proveedor = prov.id_proveedor
                                WHERE p.activo = 1 AND p.nombre LIKE @search";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvProducts.DataSource = dt;
                dgvProducts.Columns["id_producto"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar productos: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        private void dgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvProducts.Rows[e.RowIndex];
                txtName.Text = row.Cells["nombre"].Value.ToString();
                txtDescription.Text = row.Cells["descripcion"].Value.ToString();
                // Seleccionar categoría y proveedor correspondientes
                // ...

                EnableControls(true);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow != null)
            {
                if (MessageBox.Show("¿Está seguro de eliminar este producto?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int productId = Convert.ToInt32(dgvProducts.CurrentRow.Cells["id_producto"].Value);
                    DeleteProduct(productId);
                }
            }
        }

        private void DeleteProduct(int productId)
        {
            try
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Productos SET activo = 0 WHERE id_producto = @id", connection);
                cmd.Parameters.AddWithValue("@id", productId);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Producto eliminado correctamente.", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar producto: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }
    }
}