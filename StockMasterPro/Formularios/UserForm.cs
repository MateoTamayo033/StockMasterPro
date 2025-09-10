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
    public partial class UserForm : Form
    {
        private SqlConnection connection = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=StockMasterDB;Integrated Security=True");
        public UserForm()
        {
            InitializeComponent();
        }
        private void UserForm_Load(object sender, EventArgs e)
        {
            this.Text = "Gestión de Usuarios - StockMaster Pro";
            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                connection.Open();
                SqlDataAdapter adapter = new SqlDataAdapter(
                    "SELECT id_usuario, username, nombre, email, " +
                    "CASE nivel_permisos " +
                    "   WHEN 1 THEN 'Usuario' " +
                    "   WHEN 2 THEN 'Supervisor' " +
                    "   WHEN 3 THEN 'Administrador' " +
                    "END as permisos " +
                    "FROM Usuarios WHERE activo = 1", connection);

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvUsers.DataSource = dt;
                dgvUsers.Columns["id_usuario"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar usuarios: " + ex.Message);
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
                SaveUser();
                MessageBox.Show("Usuario guardado correctamente.", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                EnableControls(false);
                LoadUsers();
            }
        }

        private bool ValidateData()
        {
            if (string.IsNullOrEmpty(txtUsername.Text))
            {
                MessageBox.Show("El nombre de usuario es obligatorio.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrEmpty(txtName.Text))
            {
                MessageBox.Show("El nombre completo es obligatorio.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("La contraseña es obligatoria.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Las contraseñas no coinciden.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void SaveUser()
        {
            try
            {
                connection.Open();

                int permissionLevel = cmbPermissionLevel.SelectedIndex + 1;

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Usuarios (username, password, nombre, email, nivel_permisos) " +
                    "VALUES (@username, @password, @nombre, @email, @nivel_permisos)",
                    connection);

                cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                // En una aplicación real, aquí deberías hashear la contraseña
                cmd.Parameters.AddWithValue("@password", txtPassword.Text);
                cmd.Parameters.AddWithValue("@nombre", txtName.Text);
                cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@nivel_permisos", permissionLevel);

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar usuario: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        private void EnableControls(bool enable)
        {
            txtUsername.Enabled = enable;
            txtPassword.Enabled = enable;
            txtConfirmPassword.Enabled = enable;
            txtName.Enabled = enable;
            txtEmail.Enabled = enable;
            cmbPermissionLevel.Enabled = enable;
            btnSave.Enabled = enable;
            btnCancel.Enabled = enable;
        }

        private void ClearForm()
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            txtName.Clear();
            txtEmail.Clear();
            cmbPermissionLevel.SelectedIndex = 0;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            EnableControls(false);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchUsers();
        }

        private void SearchUsers()
        {
            try
            {
                connection.Open();
                string query = "SELECT id_usuario, username, nombre, email, " +
                    "CASE nivel_permisos " +
                    "   WHEN 1 THEN 'Usuario' " +
                    "   WHEN 2 THEN 'Supervisor' " +
                    "   WHEN 3 THEN 'Administrador' " +
                    "END as permisos " +
                    "FROM Usuarios WHERE activo = 1 AND nombre LIKE @search";

                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvUsers.DataSource = dt;
                dgvUsers.Columns["id_usuario"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar usuarios: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        private void dgvUsers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvUsers.Rows[e.RowIndex];
                txtUsername.Text = row.Cells["username"].Value.ToString();
                txtName.Text = row.Cells["nombre"].Value.ToString();
                txtEmail.Text = row.Cells["email"].Value.ToString();

                string permission = row.Cells["permisos"].Value.ToString();
                cmbPermissionLevel.SelectedIndex = permission == "Usuario" ? 0 :
                                                 (permission == "Supervisor" ? 1 : 2);

                txtPassword.Text = "********";
                txtConfirmPassword.Text = "********";
                txtPassword.Enabled = false;
                txtConfirmPassword.Enabled = false;

                EnableControls(true);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null)
            {
                if (MessageBox.Show("¿Está seguro de eliminar este usuario?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int userId = Convert.ToInt32(dgvUsers.CurrentRow.Cells["id_usuario"].Value);
                    DeleteUser(userId);
                }
            }
        }

        private void DeleteUser(int userId)
        {
            try
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Usuarios SET activo = 0 WHERE id_usuario = @id", connection);
                cmd.Parameters.AddWithValue("@id", userId);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Usuario eliminado correctamente.", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar usuario: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null)
            {
                if (MessageBox.Show("¿Está seguro de resetear la contraseña de este usuario?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string newPassword = "123456"; // Contraseña por defecto
                    int userId = Convert.ToInt32(dgvUsers.CurrentRow.Cells["id_usuario"].Value);

                    ResetPassword(userId, newPassword);
                    MessageBox.Show($"Contraseña reseteada a: {newPassword}", "Éxito",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void ResetPassword(int userId, string newPassword)
        {
            try
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Usuarios SET password = @password WHERE id_usuario = @id", connection);
                cmd.Parameters.AddWithValue("@password", newPassword);
                cmd.Parameters.AddWithValue("@id", userId);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al resetear contraseña: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }
    }
} 