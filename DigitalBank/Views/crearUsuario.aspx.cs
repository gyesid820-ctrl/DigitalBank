using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DigitalBank.Views
{
    public partial class crearUsuario : System.Web.UI.Page
    {
        private int IdUsuarioEditar
        {
            get { return ViewState["IdUsuarioEditar"] != null ? (int)ViewState["IdUsuarioEditar"] : 0; }
            set { ViewState["IdUsuarioEditar"] = value; }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (ddlSexo.Items.Count == 0)
            {
                ddlSexo.Items.Clear();
                ddlSexo.Items.Add(new ListItem("Masculino", "M"));
                ddlSexo.Items.Add(new ListItem("Femenino", "F"));
            }

            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    int id = Convert.ToInt32(Request.QueryString["id"]);
                    IdUsuarioEditar = id;

                    CargarUsuarioParaEditar(id);

                    btnGuardar.Text = "Actualizar Usuario";
                }
            }
        }
        private void CargarUsuarioParaEditar(int id)
        {
            try
            {
                ServicioUsuario.UsuarioServicesClient cliente = new ServicioUsuario.UsuarioServicesClient();
                ServicioUsuario.Usuario usuario = cliente.ConsultarUsuarioPorId(id);
                cliente.Close();

                if (usuario != null)
                {
                    txtNombre.Text = usuario.Nombre;
                    txtFechaNacimiento.Text = usuario.FechaNacimiento.ToString("yyyy-MM-dd");
                    ddlSexo.SelectedValue = usuario.Sexo;
                }
            }
            catch (Exception ex)
            {
                lblMensajes.ForeColor = System.Drawing.Color.Red;
                lblMensajes.Text = "Error al cargar usuario: " + ex.Message;
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtFechaNacimiento.Text))
            {
                lblMensajes.ForeColor = System.Drawing.Color.Red;
                lblMensajes.Text = "Por favor, complete todos los campos.";
                return;
            }

            try
            {
                string nombre = txtNombre.Text.Trim();
                DateTime fecha = Convert.ToDateTime(txtFechaNacimiento.Text);
                string sexo = ddlSexo.SelectedValue;

                ServicioUsuario.UsuarioServicesClient cliente = new ServicioUsuario.UsuarioServicesClient();

                if (IdUsuarioEditar > 0)
                {
                    bool exito = cliente.ModificarUsuario(IdUsuarioEditar, nombre, fecha, sexo);
                    cliente.Close();

                    if (exito)
                    {
                        Response.Redirect("consultaUsuarios.aspx");
                    }
                }
                else
                {
                    int idNuevo = cliente.AgregarUsuario(nombre, fecha, sexo);
                    cliente.Close();

                    lblMensajes.ForeColor = System.Drawing.Color.Green;
                    lblMensajes.Text = $"¡Usuario creado exitosamente con el ID: {idNuevo}!";

                    txtNombre.Text = "";
                    txtFechaNacimiento.Text = "";
                    ddlSexo.SelectedIndex = 0;
                }
            }
            catch (System.ServiceModel.FaultException ex)
            {
                lblMensajes.ForeColor = System.Drawing.Color.Red;
                lblMensajes.Text = "Error: " + ex.Message;
            }
            catch (Exception ex)
            {
                lblMensajes.ForeColor = System.Drawing.Color.Red;
                lblMensajes.Text = "Error inesperado: " + ex.Message;
            }
        }
    }
}