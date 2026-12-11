using DigitalBankService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace DigitalBankService
{
    [ServiceContract]
    public interface IUsuarioServices
    {
        [OperationContract]
        int AgregarUsuario(string nombre, DateTime fechaNacimiento, string sexo);

        [OperationContract]
        bool ModificarUsuario(int id, string nombre, DateTime fechaNacimiento, string sexo);

        [OperationContract]
        List<Usuario> ConsultarUsuarios();

        [OperationContract]
        Usuario ConsultarUsuarioPorId(int id); 

        [OperationContract]
        bool EliminarUsuario(int id);
    }


}
