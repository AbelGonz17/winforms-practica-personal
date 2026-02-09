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
    public partial class frmVENUSR : Form
    {
        public frmVENUSR()
        {
            InitializeComponent();
            PropiedadesParaDgv();
        }

        public Boolean EData;
        public string var1;
        public string var2;

        private void frmVENUSR_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true; 
            this.Text = "Consulta";

            EData = false;

        }

        private void frmVENUSR_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Escape)
            {
                this.Close(); 
            }
        }

        //-----------------------------
        //TEXTBOX BUSCAR
        //-----------------------------
        private void txtBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {
           
           

        }

        private void txtBuscar_Leave(object sender, EventArgs e)
        {
            btnBuscar.PerformClick();
        }

        //-----------------------------
        //BOTONES
        //-----------------------------

        private void btnBuscar_Click(object sender, EventArgs e)
        { 
            BuscarLosUsuario(txtBuscar.Text);

        }

        private void BuscarLosUsuario(string _usuario)
        {
            LimpiarGrilla();

            using (SqlConnection cxn = new SqlConnection(cnn.db))
            {
                cxn.Open();

                string query = @"SELECT USERS, NOMBRE 
                         FROM USUARIO 
                         WHERE ACTIVO = 1 
                         AND (USERS LIKE @busca OR NOMBRE LIKE @busca)";

                using (SqlCommand cmd = new SqlCommand(query, cxn))
                {
                    cmd.Parameters.AddWithValue("@busca", "%" + _usuario + "%");

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            int xrow = dgv.Rows.Add();
                            dgv[0, xrow].Value = dr["USERS"].ToString();
                            dgv[1, xrow].Value = dr["NOMBRE"].ToString();
                        }
                    }
                }
            }
        }

        private void btnSelecciona_Click(object sender, EventArgs e)
        {
            if(dgv.RowCount > 0)
            {
                EData = true;
                var1 = dgv.CurrentRow.Cells[0].Value.ToString();
                var2 = dgv.CurrentRow.Cells[1].Value.ToString();

                this.Close();
            }

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarGrilla();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
           this.Close();
        }

        private void dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnSelecciona.PerformClick();
        }

        //-----------------------------
        //Metodos
        //-----------------------------

        private void PropiedadesParaDgv()
        {
            this.dgv.EnableHeadersVisualStyles = false;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.ColumnHeadersVisible = true;
            this.dgv.RowHeadersVisible = false;

            this.dgv.Columns.Add("A", "USUARIO");
            this.dgv.Columns.Add("B", "NOMBRES Y APELLIDOS");
      

            DataGridViewColumn
            column = dgv.Columns[00]; column.Width = 180;
            column = dgv.Columns[01]; column.Width = 500;

            this.dgv.BorderStyle = BorderStyle.FixedSingle;
            this.dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249);
            this.dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv.DefaultCellStyle.SelectionBackColor = Color.DarkTurquoise;
            this.dgv.DefaultCellStyle.SelectionForeColor = Color.WhiteSmoke;
            this.dgv.BackgroundColor = Color.White;

            this.dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(0, 6, 0, 6);
            this.dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.CornflowerBlue;
            this.dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        }

        private void LimpiarGrilla()
        {
            this.dgv.Rows.Clear();
            this.dgv.Refresh();
        }
    }
}
