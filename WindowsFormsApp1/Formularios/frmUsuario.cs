using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.Clases;

namespace WindowsFormsApp1
{
    public partial class frmUsuario : Form
    {
        public frmUsuario()
        {
            InitializeComponent();
            PropiedadesParaDgv();
        }

        bool ExisteData;

        private void frmUsuario_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true; //activamos la tecla de funciones
            this.Text = "Usuario";

            picUsuario.Image = Image.FromFile(Ruta.imagenDefault);
            ExisteData = false;
        }

        private void frmUsuario_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        //------------------------------
        //TEXTBOX
        //------------------------------

        private void txtUsuario_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F4)
            {
                btnUsuario.PerformClick();
            }
        }

        private void txtUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtUsuario.Text.Trim() != string.Empty)
                {
                    txtPassword.Focus();
                }
            }
        }

        private void txtUsuario_Leave(object sender, EventArgs e)
        {
            if (txtUsuario.Text.Trim() != string.Empty)
            {
                string usuario = txtUsuario.Text.Trim().ToUpper();

                // Validar formato: debe empezar con "USER" seguido de números
                if (!Busco.ValidarFormatoUsuario(usuario))
                {
                    MessageBox.Show("El usuario debe tener el formato: USER seguido de números (Ejemplo: USER01, USER123)",
                        "Formato Inválido",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtUsuario.Clear();
                    txtUsuario.Focus();
                    return;
                }

                
                txtUsuario.Text = usuario; 
                BuscarUsuario(usuario);
            }
        }

        //txtPasword

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtPassword.Text.Trim() != string.Empty)
                {
                    txtNombre.Focus();
                }
            }
        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
            if (txtPassword.Text.Trim() != string.Empty)
            {
                var (esValida, mensaje) = Busco.ValidarContraseñaSegura(txtPassword.Text);

                if (!esValida)
                {
                    MessageBox.Show(mensaje,
                        "Contraseña no segura",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                txtNombre.Focus();
            }
        }


        //txtNombre

        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtNombre.Text.Trim() != string.Empty)
                {
                    txtCorreo.Focus();
                }
            }
        }

        private void txtNombre_Leave(object sender, EventArgs e)
        {
            if (txtNombre.Text.Trim() != string.Empty)
            {
                txtCorreo.Focus();
            }
        }

        //txtCorreo

        private void txtCorreo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtCorreo.Text.Trim() != string.Empty)
                {
                    txtPosicion.Focus();
                }
            }
        }

        private void txtCorreo_Leave(object sender, EventArgs e)
        {
            if (txtCorreo.Text.Trim() != string.Empty)
            {
                string email = txtCorreo.Text.Trim().ToLower();

                // Validar correo
                var (esValido, mensaje) = Busco.ValidarCorreoElectronico(email);

                if (!esValido)
                {
                    MessageBox.Show(mensaje,
                        "Correo Inválido",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtCorreo.Clear();
                    txtCorreo.Focus();
                    return;
                }

                txtCorreo.Text = email;
                txtPosicion.Focus();
            }
        }
   
        //txtPosicion

        private void txtPosicion_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F4)
            {
                btnPosicion.PerformClick();
            }

        }

        private void txtPosicion_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtPosicion.Text.Trim() != string.Empty)
                {
                    txtSucursal.Focus();
                }
            }
        }

        private void txtPosicion_Leave(object sender, EventArgs e)
        {
            if (txtPosicion.Text.Trim() != string.Empty)
            {
                lblPosicion.Text = Busco.BuscaPuestoDeTrabajo(txtPosicion.Text, out bool found);

                if (!found)
                {
                    MessageBox.Show("La posicion digitada no existe", "PVTA",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    txtPosicion.Clear();
                    lblPosicion.Text = "";
                    txtPosicion.Focus();
                }
            }
        }

        //txtSucursal

        private void txtSucursal_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtSucursal.Text.Trim() != string.Empty)
                {
                    btnGuardar.Focus();
                }
            }
        }

        private void txtSucursal_Leave(object sender, EventArgs e)
        {
            if (txtSucursal.Text.Trim() != string.Empty)
            {
                lblSucursal.Text = Busco.BuscaSucursal(txtSucursal.Text, out bool found);

                if (!found)
                {
                    MessageBox.Show("La sucursal digitada no existe", "PVTA",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    txtSucursal.Clear();
                    lblSucursal.Text = "";
                    txtSucursal.Focus();
                }
            }
        }

        private void txtSucursal_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F4)
            {
                btnSucursal.PerformClick();
            }
        }

        //------------------------------------------
        //BOTONES DE VENTANAS CONSULTAS
        //------------------------------------------

        private void btnUsuario_Click(object sender, EventArgs e)
        {
            frmVENUSR frm = new frmVENUSR();
            frm.ShowDialog();

            if(frm.EData == true)
            {
                txtUsuario.Text = frm.var1;
                BuscarUsuario(txtUsuario.Text);
            }

        }

        private void PropiedadesParaDgv()
        {
            this.dgv.EnableHeadersVisualStyles = false;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.ColumnHeadersVisible = true;
            this.dgv.RowHeadersVisible = false;

            this.dgv.Columns.Add("A", "Opcion Menu");
            this.dgv.Columns.Add("B", "Descripcion");
            this.dgv.Columns.Add("C", "Habilitado");

            DataGridViewColumn
            column = dgv.Columns[00]; column.Width = 180;
            column = dgv.Columns[01]; column.Width = 500;
            column = dgv.Columns[02]; column.Width = 100;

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

        private void btnPosicion_Click(object sender, EventArgs e)
        {

            frmVENPOS frm = new frmVENPOS();
            frm.ShowDialog();

            if (frm.EData == true)
            {
                lblPosicion.Text = frm.var1;
                txtPosicion.Text = frm.var2;
            }

        }

        private void btnSucursal_Click(object sender, EventArgs e)
        {

            frmVENSUC frm = new frmVENSUC();
            frm.ShowDialog();

            if (frm.EData == true)
            {
                lblSucursal.Text = frm.var1;
                txtSucursal.Text = frm.var2;

            }

        }

        //------------------------------------------
        //BOTONES DE EJECUCION
        //------------------------------------------

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarFromulario())
                return;

            if (!ExisteData)
            {
                InsertaRegistro();
            }
            else
            {
                ActualizaRegistro();
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            txtUsuario.Focus();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if(ExisteData == true)
            {
                DialogResult dialogResult = MessageBox.Show("Deseas borrar el registro? :(", "POSS",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if(dialogResult == DialogResult.Yes)
                {
                    BorrarRegistro(txtUsuario.Text);

                    LimpiarFormulario();
                    txtUsuario.Focus();
                }


            }

        }

      

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        //--------------------------------------
        //Metodos
        //--------------------------------------

        private void LimpiarFormulario()
        {
            lblSecuencia.Text = "";
            txtUsuario.Clear();
            txtPassword.Clear();
            txtNombre.Clear();
            txtCorreo.Clear();
            txtPosicion.Clear();
            lblPosicion.Text = "";
            txtSucursal.Clear();
            lblSucursal.Text = "";
            txtDocumento.Clear();
            ExisteData = false;

            picUsuario.Image = null;
            picUsuario.Image = Image.FromFile(Ruta.imagenDefault);

            ExisteData = false;
        }

        private void LimpiarGrilla()
        {

            this.dgv.Rows.Clear();
            this.dgv.Refresh();
        }

        private void BuscarUsuario(string usuario)
        {
            string usuarioBuscado = usuario; // Guardamos antes de limpiar
            LimpiarFormulario();

            using (SqlConnection cxn = new SqlConnection(cnn.db))
            {
                cxn.Open();

                string query = @"
SELECT  T1.ID,
        T1.USERS,
        T1.CLAVE,
        T1.NOMBRE,
        T1.CORREO,
        T1.POSICION,
        T1.SUCURSAL,
        T1.FOTO,
        T1.DOCUMENTO,
        T2.NOMBREDEPOSICION,
        T3.NOMBREDESUCURSAL
FROM USUARIO T1
INNER JOIN POSICIONES T2 ON T1.POSICION = T2.IDPOSICION
INNER JOIN SUCURSALES T3 ON T1.SUCURSAL = T3.IDSUCURSAL
WHERE T1.USERS = @U AND T1.ACTIVO = 1";

                using (SqlCommand cmd = new SqlCommand(query, cxn))
                {
                    cmd.Parameters.AddWithValue("@U", usuarioBuscado);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            ExisteData = true;

                            lblSecuencia.Text = dr["ID"].ToString();
                            txtUsuario.Text = dr["USERS"].ToString();
                            txtPassword.Text = dr["CLAVE"].ToString();
                            txtNombre.Text = dr["NOMBRE"].ToString();
                            txtCorreo.Text = dr["CORREO"].ToString();
                            txtPosicion.Text = dr["NOMBREDEPOSICION"].ToString();
                            lblPosicion.Text = dr["POSICION"].ToString();
                            txtSucursal.Text = dr["NOMBREDESUCURSAL"].ToString();
                            lblSucursal.Text = dr["SUCURSAL"].ToString();
                            txtDocumento.Text = dr["DOCUMENTO"].ToString();

                            if (dr["FOTO"] != DBNull.Value)
                                picUsuario.Image = ConvertImage.ByteArrayToImage((byte[])dr["FOTO"]);
                        }
                        else
                        {
                            // NO EXISTE - modo INSERCIÓN
                            ExisteData = false;
                            txtUsuario.Text = usuarioBuscado; // Restauramos el usuario
                        }
                    }
                }
            }
        }



        private void BuscarOpcionesDelMenu(string usuario)
        {
            LimpiarGrilla();
        }

        private void picUsuario_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string _imagen = openFileDialog1.FileName;
                picUsuario.Image = Image.FromFile(_imagen);
            }
        }

        private void InsertaRegistro()
        {
            try
            {
                byte[] img = ConvertImage.ImageToByteArray(picUsuario.Image);

                string query = @"
INSERT INTO USUARIO
(USERS, CLAVE, NOMBRE, CORREO, POSICION, SUCURSAL, FOTO, DOCUMENTO, ACTIVO)
VALUES
(@USERS, @CLAVE, @NOMBRE, @CORREO, @POSICION, @SUCURSAL, @FOTO, @DOCUMENTO, 1)";

                using (SqlConnection cxn = new SqlConnection(cnn.db))
                {
                    cxn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, cxn))
                    {
                        cmd.Parameters.AddWithValue("@USERS", txtUsuario.Text.Trim());
                        cmd.Parameters.AddWithValue("@CLAVE", txtPassword.Text.Trim());
                        cmd.Parameters.AddWithValue("@NOMBRE", txtNombre.Text.Trim());
                        cmd.Parameters.AddWithValue("@CORREO", txtCorreo.Text.Trim());
                        cmd.Parameters.AddWithValue("@POSICION", lblPosicion.Text.Trim()); 
                        cmd.Parameters.AddWithValue("@SUCURSAL", lblSucursal.Text.Trim()); 
                        cmd.Parameters.AddWithValue("@DOCUMENTO", txtDocumento.Text.Trim());
                        cmd.Parameters.AddWithValue("@FOTO", img);

                        int filasAfectadas = cmd.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            MessageBox.Show("Usuario creado exitosamente",
                                "POSS",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            LimpiarFormulario();
                            txtUsuario.Focus();
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Error al insertar el usuario:\n{ex.Message}",
                    "Error de Base de Datos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }



        private void ActualizaRegistro()
        {
            try
            {
                byte[] img = ConvertImage.ImageToByteArray(picUsuario.Image);

                string query = @"
UPDATE USUARIO
SET NOMBRE = @NOMBRE,
    CLAVE = @CLAVE,
    POSICION = @POSICION,
    SUCURSAL = @SUCURSAL,
    FOTO = @FOTO,
    CORREO = @CORREO,
    DOCUMENTO = @DOCUMENTO
WHERE USERS = @USERS";

                using (SqlConnection cxn = new SqlConnection(cnn.db))
                {
                    cxn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, cxn))
                    {
                        cmd.Parameters.AddWithValue("@NOMBRE", txtNombre.Text.Trim());
                        cmd.Parameters.AddWithValue("@CLAVE", txtPassword.Text.Trim());
                        cmd.Parameters.AddWithValue("@POSICION", lblPosicion.Text.Trim()); 
                        cmd.Parameters.AddWithValue("@SUCURSAL", lblSucursal.Text.Trim()); 
                        cmd.Parameters.AddWithValue("@FOTO", img);
                        cmd.Parameters.AddWithValue("@CORREO", txtCorreo.Text.Trim());
                        cmd.Parameters.AddWithValue("@DOCUMENTO", txtDocumento.Text.Trim());
                        cmd.Parameters.AddWithValue("@USERS", txtUsuario.Text.Trim());

                        int filasAfectadas = cmd.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            MessageBox.Show("Usuario actualizado exitosamente",
                                "POSS",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            LimpiarFormulario();
                            txtUsuario.Focus();
                        }
                        else
                        {
                            MessageBox.Show("No se encontró el usuario para actualizar",
                                "POSS",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Error al actualizar el usuario:\n{ex.Message}",
                    "Error de Base de Datos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        private void BorrarRegistro(string usuario)
        {
            try
            {
                string query = @"UPDATE USUARIO SET ACTIVO = 0 WHERE USERS = @A1";

                using (SqlConnection cxn = new SqlConnection(cnn.db))
                {
                    cxn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, cxn))
                    {
                        cmd.Parameters.AddWithValue("@A1", usuario);

                        int filasAfectadas = cmd.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            MessageBox.Show("Usuario eliminado exitosamente",
                                "POSS",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("No se encontró el usuario para eliminar",
                                "POSS",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Error al eliminar el usuario:\n{ex.Message}",
                    "Error de Base de Datos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private bool ValidarFromulario()
        {
            if (string.IsNullOrEmpty(txtUsuario.Text)) { MostrarMensaje("Usuario"); return false; }
            if (string.IsNullOrEmpty(txtPassword.Text)) { MostrarMensaje("Password"); return false; }
            if (string.IsNullOrEmpty(txtNombre.Text)) { MostrarMensaje("Nombre"); return false; }
            if (string.IsNullOrEmpty(txtCorreo.Text)) { MostrarMensaje("Correo"); return false; }
            if (string.IsNullOrEmpty(txtPosicion.Text)) { MostrarMensaje("Posicion"); return false; }
            if (string.IsNullOrEmpty(txtSucursal.Text)) { MostrarMensaje("Sucursal"); return false; }
            if(string.IsNullOrWhiteSpace(txtDocumento.Text)) { MostrarMensaje("Documento"); return false; }

            return true;
        }


        private void MostrarMensaje(string _mensaje)
        {
            MessageBox.Show($"Faltael {_mensaje}", "POSS", 
                MessageBoxButtons.OK, 
                MessageBoxIcon.Information);
        }

        
    }
}
