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
using WindowsFormsApp1.Clases;

namespace WindowsFormsApp1
{
    public partial class frmMenu : Form
    {
        public frmMenu()
        {
            InitializeComponent();
        }

        private void frmMenu_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true; //activamos la tecla de funciones
            this.Text = "Menu";

            timer1.Enabled = true;

            lblUsuario.Text = cnn.miNombre;
            AplicarPermisos(cnn.miUsuario);  
        }

        private void frmMenu_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) 
            {
                this.Close();
            }
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblFecha.Text = DateTime.Now.ToShortDateString();
            lblHora.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void AplicarPermisos(string usuarioID)
        {
            DataTable permisos = ObtenerPermisos(usuarioID);

            foreach ( ToolStripMenuItem item in menuStrip1.Items)
            {
                AplicarPermisosMenuItem(item, permisos);
            }
        }
    
        private void AplicarPermisosMenuItem(ToolStripMenuItem menuItem, DataTable permisos)
        {
            DataRow[] filas = permisos.Select("OpcionMenu='" + menuItem.Name + "'");
            if(filas.Length > 0)
            {
                menuItem.Enabled = Convert.ToBoolean(filas[0]["Habilitado"]);
            }

            foreach(ToolStripMenuItem subItem in menuItem.DropDownItems.OfType<ToolStripMenuItem>())
            {
                AplicarPermisosMenuItem(subItem, permisos);
            }
           
        }

        private DataTable ObtenerPermisos(string usuarioID)
        {
            string query = "SELECT OpcionMenu, Habilitado FROM USUARIOSPERMISOS WHERE users =@UsuarioID";

            using (SqlConnection conn = new SqlConnection(cnn.db))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UsuarioID", usuarioID);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }

        }

        private void usuarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUsuario frm = new frmUsuario();
            frm.ShowDialog();
        }
    }
}
