using DigitalBankService.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace DigitalBankService
{
    public class UsuarioService : IUsuarioServices
    {
        private readonly string cadenaConexion = ConfigurationManager.ConnectionStrings["stringConnection"].ConnectionString;
        public int AgregarUsuario(string nombre, DateTime fechaNacimiento, string sexo)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(cadenaConexion))
                {
                    using (SqlCommand cmd = new SqlCommand("dbo.sp_Usuario_CRUD", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@Operacion", SqlDbType.VarChar, 10).Value = "INSERT";
                        cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = nombre;
                        cmd.Parameters.Add("@FechaNacimiento", SqlDbType.Date).Value = fechaNacimiento;
                        cmd.Parameters.Add("@Sexo", SqlDbType.Char, 1).Value = sexo;

                        cn.Open();

                        object resultado = cmd.ExecuteScalar();
                        int idNuevo = resultado != null ? Convert.ToInt32(resultado) : 0;
                        return idNuevo;
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new FaultException(ex.Message);
            }
            catch (Exception ex)
            {
                throw new FaultException("Error al agregar usuario: " + ex.Message);
            }
        }

        public bool ModificarUsuario(int id, string nombre, DateTime fechaNacimiento, string sexo)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(cadenaConexion))
                {
                    using (SqlCommand cmd = new SqlCommand("dbo.sp_Usuario_CRUD", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@Operacion", SqlDbType.VarChar, 10).Value = "UPDATE";
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                        cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = nombre;
                        cmd.Parameters.Add("@FechaNacimiento", SqlDbType.Date).Value = fechaNacimiento;
                        cmd.Parameters.Add("@Sexo", SqlDbType.Char, 1).Value = sexo;

                        cn.Open();

                        cmd.ExecuteNonQuery();

                        return true;
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new FaultException(ex.Message);
            }
            catch (Exception ex)
            {
                throw new FaultException("Error al modificar usuario: " + ex.Message);
            }
        }
        public List<Usuario> ConsultarUsuarios()
        {
            try
            {
                List<Usuario> lista = new List<Usuario>();

                using (SqlConnection cn = new SqlConnection(cadenaConexion))
                {
                    using (SqlCommand cmd = new SqlCommand("dbo.sp_Usuario_CRUD", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@Operacion", SqlDbType.VarChar, 10).Value = "SELECT";

                        cn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Usuario u = new Usuario
                                {
                                    Id = Convert.ToInt32(reader["idUsuario"]),
                                    Nombre = reader["Nombre"].ToString(),
                                    FechaNacimiento = Convert.ToDateTime(reader["FechaNacimiento"]),
                                    Sexo = reader["Sexo"].ToString()
                                };
                                lista.Add(u);
                            }
                        }
                    }
                }

                return lista;
            }
            catch (SqlException ex)
            {
                throw new FaultException(ex.Message);
            }
            catch (Exception ex)
            {
                throw new FaultException("Error al consultar usuarios: " + ex.Message);
            }
        }

        public Usuario ConsultarUsuarioPorId(int id)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(cadenaConexion))
                {
                    using (SqlCommand cmd = new SqlCommand("dbo.sp_Usuario_CRUD", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@Operacion", SqlDbType.VarChar, 10).Value = "SELECT";
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                        cn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Usuario u = new Usuario
                                {
                                    Id = Convert.ToInt32(reader["idUsuario"]),
                                    Nombre = reader["Nombre"].ToString(),
                                    FechaNacimiento = Convert.ToDateTime(reader["FechaNacimiento"]),
                                    Sexo = reader["Sexo"].ToString()
                                };
                                return u;
                            }
                        }
                    }
                }
                return null;
            }
            catch (SqlException ex)
            {
                throw new FaultException(ex.Message);
            }
            catch (Exception ex)
            {
                throw new FaultException("Error al consultar usuario: " + ex.Message);
            }
        }

        public bool EliminarUsuario(int id)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(cadenaConexion))
                {
                    using (SqlCommand cmd = new SqlCommand("dbo.sp_Usuario_CRUD", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@Operacion", SqlDbType.VarChar, 10).Value = "DELETE";
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                        cn.Open();

                        int filasAfectadas = cmd.ExecuteNonQuery();
                        return filasAfectadas > 0;
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new FaultException(ex.Message);
            }
            catch (Exception ex)
            {
                throw new FaultException("Error al eliminar usuario: " + ex.Message);
            }
        }
    }
}
