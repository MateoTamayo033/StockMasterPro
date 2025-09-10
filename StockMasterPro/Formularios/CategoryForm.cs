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
    public partial class CategoryForm : Form
    {
        private SqlConnection connection = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=StockMasterDB;Integrated Security=True");
        public CategoryForm()
        {
            InitializeComponent();
        }
        private void CategoryForm_Load(object sender, EventArgs e)
        {
            this.Text = "Gestión de Categorías - StockMaster Pro";
            LoadCategories();
        }

        private void LoadCategories()
        {
            try
            {
                connection.Open();
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT id_categoria, nombre, descripcion FROM Categorias WHERE activo = 1", connection);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvCategories.DataSource = dt;
                dgvCategories.Columns["id_categoria"].Visible = false;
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

        private void btnNew_Click(object sender, EventArgs e)
        {
            EnableControls(true);
            ClearForm();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateData())
            {
                SaveCategory();
                MessageBox.Show("Categoría guardada correctamente.", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                EnableControls(false);
                LoadCategories();
            }
        }

        private bool ValidateData()
        {
            if (string.IsNullOrEmpty(txtName.Text))
            {
                MessageBox.Show("El nombre de la categoría es obligatorio.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void SaveCategory()
        {
            try
            {
                connection.Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Categorias (nombre, descripcion) VALUES (@nombre, @descripcion)",
                connection);

                cmd.Parameters.AddWithValue("@nombre", txtName.Text);
                cmd.Parameters.AddWithValue("@descripcion", txtDescription.Text);

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar categoría: " + ex.Message);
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
            btnSave.Enabled = enable;
            btnCancel.Enabled = enable;
        }

        private void ClearForm()
        {
            txtName.Clear();
            txtDescription.Clear();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            EnableControls(false);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchCategories();
        }

        private void SearchCategories()
        {
            try
            {
                connection.Open();
                string query = "SELECT id_categoria, nombre, descripcion " +
                               "FROM Categorias WHERE activo = 1 AND nombre LIKE @search";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvCategories.DataSource = dt;
                dgvCategories.Columns["id_categoria"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar categorías: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        private void dgvCategories_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCategories.Rows[e.RowIndex];
                txtName.Text = row.Cells["nombre"].Value.ToString();
                txtDescription.Text = row.Cells["descripcion"].Value.ToString();

                EnableControls(true);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCategories.CurrentRow != null)
            {
                if (MessageBox.Show("¿Está seguro de eliminar esta categoría?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int categoryId = Convert.ToInt32(dgvCategories.CurrentRow.Cells["id_categoria"].Value);
                    DeleteCategory(categoryId);
                }
            }
        }

        private void DeleteCategory(int categoryId)
        {
            try
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Categorias SET activo = 0 WHERE id_categoria = @id", connection);
                cmd.Parameters.AddWithValue("@id", categoryId);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Categoría eliminada correctamente.", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCategories();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar categoría: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }
    }
}