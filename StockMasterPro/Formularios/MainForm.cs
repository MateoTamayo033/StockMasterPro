using StockMasterPro.Formularios;
using System;
using System.Windows.Forms;

namespace StockMasterPro
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            this.Text = "StockMaster Pro - Sistema de Gestión de Inventarios";
            this.WindowState = FormWindowState.Maximized;
            toolStripStatusLabel.Text = "Sistema listo | Usuario: Admin";
        }


        private void btnProducts_Click_1(object sender, EventArgs e)
        {
            productosToolStripMenuItem_Click_1(sender, e);
        }

        private void btnSuppliers_Click_1(object sender, EventArgs e)
        {
            proveedoresToolStripMenuItem_Click_1(sender, e);
        }

        private void btnMovements_Click_1(object sender, EventArgs e)
        {
            movimientosToolStripMenuItem_Click_1(sender, e);
        }

        private void btnReports_Click_1(object sender, EventArgs e)
        {
            reportesToolStripMenuItem1_Click(sender, e);
        }

        private void btnCategories_Click_1(object sender, EventArgs e)
        {
            categoríasToolStripMenuItem_Click_1(sender, e);
        }

        private void btnUsers_Click_1(object sender, EventArgs e)
        {
            usuariosToolStripMenuItem_Click_1(sender, e);
        }

        private void archivoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void salirToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void usuariosToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            UserForm userForm = new UserForm();
            userForm.MdiParent = this;
            userForm.Show();
        }

        private void categoríasToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            CategoryForm categoryForm = new CategoryForm();
            categoryForm.MdiParent = this;
            categoryForm.Show();
        }

        private void productosToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            ProductForm productForm = new ProductForm();
            productForm.MdiParent = this;
            productForm.Show();
        }

        private void proveedoresToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            SupplierForm supplierForm = new SupplierForm();
            supplierForm.MdiParent = this;
            supplierForm.Show();
        }

        private void movimientosToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            MovementForm movementForm = new MovementForm();
            movementForm.MdiParent = this;
            movementForm.Show();
        }

        private void reportesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ReportsForm reportsForm = new ReportsForm();
            reportsForm.MdiParent = this;
            reportsForm.Show();
        }
    }
}
