using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DigitalBank.Views
{
    public partial class consultaUsuarios : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                cargarDatos();
            }
        }
        private void cargarDatos()
        {
            try
            {
                // Instanciar el cliente WCF (reemplaza 'ServicioUsuario' por tu namespace)
                ServicioUsuario.UsuarioServicesClient cliente = new ServicioUsuario.UsuarioServicesClient();

                // Llamar al método que trae la lista
                List<ServicioUsuario.Usuario> lista = cliente.ConsultarUsuarios().ToList();

                cliente.Close();

                // Enlazar a la grilla
                gvUsuarios.DataSource = lista;
                gvUsuarios.DataBind();
            }
            catch (Exception ex)
            {
                lblMensajes.ForeColor = System.Drawing.Color.Red;
                lblMensajes.Text = "Error al cargar la lista: " + ex.Message;
            }
        }
        protected void gvUsuarios_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Modificar")
            {
                string idUsuario = e.CommandArgument.ToString();
                Response.Redirect("crearUsuario.aspx?id=" + idUsuario);
            }
            else if (e.CommandName == "Eliminar")
            {
                try
                {
                    int id = Convert.ToInt32(e.CommandArgument);

                    // Asegúrate de que el nombre 'ServicioUsuario' coincida con tu referencia
                    ServicioUsuario.UsuarioServicesClient cliente = new ServicioUsuario.UsuarioServicesClient();
                    bool exito = cliente.EliminarUsuario(id);
                    cliente.Close();

                    if (exito)
                    {
                        lblMensajes.ForeColor = System.Drawing.Color.Green;
                        lblMensajes.Text = "Usuario eliminado correctamente.";
                    }

                    cargarDatos(); // Vuelve a cargar los datos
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
}