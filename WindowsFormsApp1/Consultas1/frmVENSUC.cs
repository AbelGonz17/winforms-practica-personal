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
    public partial class frmVENSUC : Form
    {
        public frmVENSUC()
        {
            InitializeComponent();
            PropiedadesParaDgv();
        }

        public Boolean EData;
        public string var1;
        public string var2;


        private void frmVENSUC_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.Text = "Consulta";

            EData = false;

        }

        //-----------------------------
        //BOTONES
        //-----------------------------
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            BuscarLasSucursales(txtBuscar.Text);
        }

        private void btnBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {
           
        }

        private void btnBuscar_Leave(object sender, EventArgs e)
        {
            btnBuscar.PerformClick();
        }

        private void btnSelecciona_Click(object sender, EventArgs e)
        {
            if (dgv.RowCount > 0)
            {
                EData = true;
                var1 = dgv.CurrentRow.Cells[0].Value.ToString();
                var2 = dgv.CurrentRow.Cells[1].Value.ToString();

                this.Close();
            }
        }


        //-----------------------------
        //FUNCIONES
        //-----------------------------
        private void BuscarLasSucursales(string _usuario)
        {
            LimpiarGrilla();

            using (SqlConnection cxn = new SqlConnection(cnn.db))
            {
                cxn.Open();

                string query = @"SELECT IDSUCURSAL, NOMBREDESUCURSAL
                 FROM SUCURSALES   
                 WHERE NOMBREDESUCURSAL LIKE @busca";


                using (SqlCommand cmd = new SqlCommand(query, cxn))
                {
                    cmd.Parameters.AddWithValue("@busca", "%" + _usuario + "%");

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            int xrow = dgv.Rows.Add();
                            dgv[0, xrow].Value = dr["IDSUCURSAL"].ToString();
                            dgv[1, xrow].Value = dr["NOMBREDESUCURSAL"].ToString();
                        }
                    }
                }
            }
        }

        private void PropiedadesParaDgv()
        {
            this.dgv.EnableHeadersVisualStyles = false;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.ColumnHeadersVisible = true;
            this.dgv.RowHeadersVisible = false;

            this.dgv.Columns.Add("A", "IDSUCURSAL");
            this.dgv.Columns.Add("B", "NOMBRE DE LA SUCURSAL");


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
