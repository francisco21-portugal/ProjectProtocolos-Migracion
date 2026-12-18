using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PROJECT_INSUMOS.Datos;
using PROJECT_INSUMOS.Models;
using ProjectInsumosCC___Migracion.Models;
using System.Data;

namespace ProjectInsumosCC___Migracion.Datos
{
    public class TransaccionesDatos
    {
        Conexion cn = new Conexion();
        UsuarioModel _Model2 = new UsuarioModel();


        public UsuarioModel CC_Usuarios_Sincronizar_Datos(UsuarioModel model)
        {
            // Reiniciar modelo de respuesta
            _Model2 = new UsuarioModel();

            try
            {
                using (var conexion = new SqlConnection(cn.GetCadenaSQL()))
                using (var cmd = new SqlCommand("usp_UsuarioSincronizar", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    // Asignación segura de parámetros
                    cmd.Parameters.AddWithValue("@Usuario", string.IsNullOrWhiteSpace(model.Usuario) ? (object)DBNull.Value : model.Usuario);
                    cmd.Parameters.AddWithValue("@NroDocumento", string.IsNullOrWhiteSpace(model.NroDocumento) ? (object)DBNull.Value : model.NroDocumento);
                    cmd.Parameters.AddWithValue("@Nombres", string.IsNullOrWhiteSpace(model.Nombres) ? (object)DBNull.Value : model.Nombres);
                    cmd.Parameters.AddWithValue("@Apellidos", string.IsNullOrWhiteSpace(model.Apellidos) ? (object)DBNull.Value : model.Apellidos);
                    cmd.Parameters.AddWithValue("@Correo", string.IsNullOrWhiteSpace(model.Correo) ? (object)DBNull.Value : model.Correo);
                    // Area es opcional
                    cmd.Parameters.AddWithValue("@Area", string.IsNullOrWhiteSpace(model.Area) ? (object)DBNull.Value : model.Area);
                    conexion.Open();
                    using (var vr = cmd.ExecuteReader())
                    {
                        if (vr.Read())
                        {
                            _Model2.CodMensaje = vr["CodMensaje"] != DBNull.Value ? vr["CodMensaje"].ToString() : "0";
                            _Model2.Mensaje = vr["Mensaje"] != DBNull.Value ? vr["Mensaje"].ToString() : string.Empty;
                        }
                        else
                        {
                            _Model2.CodMensaje = "0";
                            _Model2.Mensaje = "No se pudo completar la operación";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _Model2.CodMensaje = "0";
                _Model2.Mensaje = "Error: " + ex.Message;
            }

            return _Model2;
        }

        public UsuarioModel CC_UsuariosObtener_Datos(string dni)
        {
            // Reiniciar modelo de respuesta
            _Model2 = new UsuarioModel();

            try
            {
                using (var conexion = new SqlConnection(cn.GetCadenaSQL()))
                using (var cmd = new SqlCommand("usp_UsuarioObtener", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    // Asignación segura de parámetros

                    cmd.Parameters.AddWithValue("@NroDocumento", string.IsNullOrWhiteSpace(dni) ? (object)DBNull.Value : dni);
                    conexion.Open();
                    using (var vr = cmd.ExecuteReader())
                    {
                        if (vr.Read())
                        {
                            _Model2.Usuario = vr["Usuario"].ToString();
                            _Model2.NroDocumento = vr["NroDocumento"].ToString();
                            _Model2.Nombres = vr["Nombres"].ToString();
                            _Model2.Apellidos = vr["Apellidos"].ToString();
                            _Model2.Correo = vr["Correo"].ToString();
                            _Model2.Area = vr["Area"].ToString();
                            _Model2.Estado = Convert.ToBoolean(vr["Estado"].ToString());
                            _Model2.FechaIngreso = Convert.ToDateTime(vr["FechaIngreso"].ToString());
                            _Model2.CodMensaje = vr["CodMensaje"] != DBNull.Value ? vr["CodMensaje"].ToString() : "0";
                            _Model2.Mensaje = vr["Mensaje"] != DBNull.Value ? vr["Mensaje"].ToString() : string.Empty;
                        }
                        else
                        {
                            _Model2.CodMensaje = "0";
                            _Model2.Mensaje = "No se pudo completar la operación";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _Model2.CodMensaje = "0";
                _Model2.Mensaje = "Error: " + ex.Message;
            }

            return _Model2;
        }


        public IEnumerable<ProductosModel> CC_ListarProductosPorCategoria(int? idCategoria = null)
        {
            using (var conexion = new SqlConnection(cn.GetCadenaSQL()))
            {
                conexion.Open();

                using var cmd = new SqlCommand("ListarProductos", conexion)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 300
                };
                cmd.Parameters.Clear();
                cmd.Parameters.Add("@idCategoria", SqlDbType.Int).Value = idCategoria;
                //cmd.Parameters.Add("@FechaFin", SqlDbType.Date).Value = FechaFin.HasValue ? FechaFin.Value.ToDateTime(TimeOnly.MinValue) : DBNull.Value;


                using var rd = cmd.ExecuteReader(CommandBehavior.CloseConnection);

                if (!rd.HasRows)
                {
                    yield return new ProductosModel
                    {
                        CodMensaje = "0",
                        Mensaje = "No hay movimientos de columnas para mostrar."
                    };

                    yield break;
                }
                //int xIDproducto = rd.GetOrdinal("IDproducto");
                int xProducto = rd.GetOrdinal("Producto");
                int xCodigo = rd.GetOrdinal("Codigo");
                int xFechaRegistro = rd.GetOrdinal("FechaRegistro");
                int xIDusuario = rd.GetOrdinal("IDusuario");
                int xDescCategoria = rd.GetOrdinal("Descripcion");

                // Bandera para saber si ya se envió el primer registro
                //bool primerRegistro = true;

                while (rd.Read())
                {
                    var registro = new ProductosModel
                    {
                        // IDproducto = rd.IsDBNull(xIDproducto) ? 0 : rd.GetInt64(xIDproducto),
                        ProductoNombre = rd.IsDBNull(xProducto) ? "--" : rd.GetString(xProducto),
                        CodigoProducto = rd.IsDBNull(xCodigo) ? "--" : rd.GetString(xCodigo),
                        FechaIngreso = rd.IsDBNull(xFechaRegistro) ? (DateTime?)null : rd.GetDateTime(xFechaRegistro),
                        IDusuario = rd.IsDBNull(xIDusuario) ? "--" : rd.GetString(xIDusuario),
                        DescCategoria= rd.IsDBNull(xDescCategoria) ? "--" : rd.GetString(xDescCategoria)
                    };

                    //if (primerRegistro)
                    //{
                    //    registro.CodMensaje = 1;
                    //    registro.Mensaje = string.Empty;
                    //    primerRegistro = false;
                    //}

                    yield return registro;
                }

            }
        }

        public ProductosModel? CC_ObtenerDatoProducto_Dato(string codigo)
        {
            using var conexion = new SqlConnection(cn.GetCadenaSQL());
            using var cmd = new SqlCommand("usp_ObtenerDatoProducto", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@Codigo", SqlDbType.VarChar, 50).Value = codigo.Trim();
            conexion.Open();
            using var reader = cmd.ExecuteReader();

            if (!reader.Read())
                return null;

            return new ProductosModel
            {
                Producto = Convert.ToString(reader["Producto"]) ?? string.Empty,
                Codigo = Convert.ToString(reader["Codigo"]) ?? string.Empty,
                IDcategoria = reader["IDcategoria"] == DBNull.Value ? "--" : Convert.ToString(reader["IDcategoria"]),
                Descripcion = Convert.ToString(reader["Descripcion"]) ?? string.Empty
            };
        }


        public IEnumerable<ProductosModel> CC_BuscarProtocolosPorProducto(string Codigo)
        {
            using (var conexion = new SqlConnection(cn.GetCadenaSQL()))
            {
                conexion.Open();

                using var cmd = new SqlCommand("usp_ObtenerProtocolos", conexion)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 300
                };
                cmd.Parameters.Clear();
                cmd.Parameters.Add("@Codigo", SqlDbType.VarChar, 50).Value = Codigo;
                //cmd.Parameters.Add("@FechaFin", SqlDbType.Date).Value = FechaFin.HasValue ? FechaFin.Value.ToDateTime(TimeOnly.MinValue) : DBNull.Value;


                using var rd = cmd.ExecuteReader(CommandBehavior.CloseConnection);

                // Antes se devolvía una fila "aviso" con CodMensaje = 0 cuando el
                // reader no traía filas. DataTables la pintaba como una línea vacía
                // (parecía que existía un registro). Si no hay filas, no se devuelve
                // nada y el idioma "emptyTable" muestra el mensaje correcto.
                int xIDproducto = rd.GetOrdinal("IDproducto");
                int xRuta = rd.GetOrdinal("Ruta");
                int xArchivo = rd.GetOrdinal("Archivo");
                int xCodigoProd = rd.GetOrdinal("CodigoProd");
                int xLote = rd.GetOrdinal("Lote");
                int xidCategoria = rd.GetOrdinal("IDcategoria");
                int xDescCategoria= rd.GetOrdinal("Descripcion");
                int xActivo = rd.GetOrdinal("Activo");
                int xFechaRegistro = rd.GetOrdinal("FechaRegistro");

                // Bandera para saber si ya se envió el primer registro
                //bool primerRegistro = true;

                while (rd.Read())
                {
                    var registro = new ProductosModel
                    {
                        IDproducto = rd.IsDBNull(xIDproducto) ? 0 : rd.GetInt64(xIDproducto),
                        Ruta = rd.IsDBNull(xRuta) ? "--" : rd.GetString(xRuta),
                        Archivo = rd.IsDBNull(xArchivo) ? "--" : rd.GetString(xArchivo),
                        Codigo = rd.IsDBNull(xCodigoProd) ? "--" : rd.GetString(xCodigoProd),
                        Lote = rd.IsDBNull(xLote) ? "--" : rd.GetString(xLote),
                        IDcategoria = rd.IsDBNull(xidCategoria) ? "--" : rd.GetString(xidCategoria),
                        DescCategoria = rd.IsDBNull(xDescCategoria) ? "--" : rd.GetString(xDescCategoria),
                        Estado = rd.IsDBNull(xActivo) ? 0 : rd.GetInt32(xActivo),
                        FechaIngreso = rd.IsDBNull(xFechaRegistro) ? null : rd.GetDateTime(xFechaRegistro),
                    };
                    yield return registro;
                }

            }
        }
        public IEnumerable<ProductosModel> CC_ConsultarLoteProtocolo(string lote)
        {
            using (var conexion = new SqlConnection(cn.GetCadenaSQL()))
            {
                conexion.Open();

                using var cmd = new SqlCommand("usp_ConsultarLoteProtocolo", conexion)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 300
                };
                cmd.Parameters.Clear();
                cmd.Parameters.Add("@Lote", SqlDbType.VarChar, 20).Value = lote;
                //cmd.Parameters.Add("@FechaFin", SqlDbType.Date).Value = FechaFin.HasValue ? FechaFin.Value.ToDateTime(TimeOnly.MinValue) : DBNull.Value;


                using var rd = cmd.ExecuteReader(CommandBehavior.CloseConnection);

                if (!rd.HasRows)
                {
                    yield return new ProductosModel
                    {
                        CodMensaje = "0",
                        Mensaje = "No hay protocolos para mostrar."
                    };

                    yield break;
                }
                int xIDproducto = rd.GetOrdinal("IDproducto");
                int xRuta = rd.GetOrdinal("Ruta");
                int xArchivo = rd.GetOrdinal("Archivo");
                int xCodigo = rd.GetOrdinal("CodigoProd");
                int xProducto = rd.GetOrdinal("Producto");
                int xLote = rd.GetOrdinal("Lote");
                int xidCategoria = rd.GetOrdinal("IdCategoria");
                int xDescCategoria = rd.GetOrdinal("Descripcion");
                int xFechaRegistro = rd.GetOrdinal("FechaRegistro");

                // Bandera para saber si ya se envió el primer registro
                //bool primerRegistro = true;

                while (rd.Read())
                {
                    var registro = new ProductosModel
                    {
                        IDproducto = rd.IsDBNull(xIDproducto) ? 0 : rd.GetInt64(xIDproducto),
                        Ruta = rd.IsDBNull(xRuta) ? "--" : rd.GetString(xRuta),
                        Archivo = rd.IsDBNull(xArchivo) ? "--" : rd.GetString(xArchivo),
                        Codigo = rd.IsDBNull(xCodigo) ? "--" : rd.GetString(xCodigo),
                        Producto = rd.IsDBNull(xProducto) ? "--" : rd.GetString(xProducto),
                        Lote = rd.IsDBNull(xLote) ? "--" : rd.GetString(xLote),
                        IDcategoria = rd.IsDBNull(xidCategoria) ? "--" : rd.GetString(xidCategoria),
                        DescCategoria = rd.IsDBNull(xDescCategoria) ? "--" : rd.GetString(xDescCategoria),
                        FechaIngreso = rd.IsDBNull(xFechaRegistro) ? null : rd.GetDateTime(xFechaRegistro),
                    };

                    //if (primerRegistro)
                    //{
                    //    registro.CodMensaje = 1;
                    //    registro.Mensaje = string.Empty;
                    //    primerRegistro = false;
                    //}

                    yield return registro;
                }

            }
        }
        public async Task<ProductosModel?> ObtenerPDF(long IDproducto)
        {

            using var conexion = new SqlConnection(cn.GetCadenaSQL());
            using var cmd = new SqlCommand("usp_VerProtocoloPDF", conexion);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@IDproducto", SqlDbType.BigInt).Value = IDproducto;

            await conexion.OpenAsync();

            using var rd = await cmd.ExecuteReaderAsync();

            if (!await rd.ReadAsync())
                return null;

            return new ProductosModel
            {
                PDF = rd.IsDBNull(rd.GetOrdinal("PDF")) ? null : rd.GetFieldValue<byte[]>(rd.GetOrdinal("PDF")),

                Archivo = rd.IsDBNull(rd.GetOrdinal("Archivo")) ? null : rd.GetString(rd.GetOrdinal("Archivo"))
            };
        }

        public ProductosModel CC_AgregarProtocoloPortugal_Dato(ProductosModel _model)
        {
            using var conexion = new SqlConnection(cn.GetCadenaSQL());
            using var cmd = new SqlCommand("usp_AgregarProtocoloPortugal", conexion);

            conexion.Open();
            cmd.Parameters.Clear();
            cmd.Parameters.Add("@Ruta", SqlDbType.NVarChar, 1000).Value = (object?)_model.Ruta ?? DBNull.Value;
            cmd.Parameters.Add("@Archivo", SqlDbType.NVarChar, 1000).Value = (object?)_model.Archivo ?? DBNull.Value;
            cmd.Parameters.Add("@CodigoProd", SqlDbType.VarChar, 50).Value = (object?)_model.CodigoProd ?? DBNull.Value;
            cmd.Parameters.Add("@Lote", SqlDbType.VarChar, 50).Value = (object?)_model.Lote ?? DBNull.Value;
            cmd.Parameters.Add("@PDF", SqlDbType.VarBinary, -1).Value = (object?)_model.PDF ?? DBNull.Value;
            cmd.Parameters.Add("@IDusuario", SqlDbType.VarChar,20).Value = (object?)_model.IDusuario ?? DBNull.Value;
            cmd.Parameters.Add("@PaisDestino", SqlDbType.VarChar,50).Value = (object?)_model.Pais ?? DBNull.Value;
            cmd.Parameters.Add("@Observaciones", SqlDbType.VarChar, 200).Value = (object?)_model.Observaciones ?? DBNull.Value;
            cmd.CommandType = CommandType.StoredProcedure;

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                _model.Mensaje = Convert.ToString(reader["Mensaje"]) ?? string.Empty;
                _model.CodMensaje = Convert.ToString(reader["CodMensaje"]);
            }
            else
            {
                _model.Mensaje = "El procedimiento no devolvió respuesta.";
                _model.CodMensaje = "0";
            }
            return _model;
          
        }

        // Elimina un protocolo usando el procedure usp_EliminarProtocoloPortugal.
        // La misma validación que hacen los demás métodos: parámetros recortados
        // y lectura de Mensaje / CodMensaje del SELECT final del procedure.
        public ProductosModel CC_EliminarProtocolo_Dato(ProductosModel model)
        {
            using var conexion = new SqlConnection(cn.GetCadenaSQL());
            using var cmd = new SqlCommand("usp_EliminarProtocoloPortugal", conexion)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 300
            };

            cmd.Parameters.Clear();
            cmd.Parameters.Add("@IDproducto", SqlDbType.BigInt).Value = model.IDproducto;
            cmd.Parameters.Add("@IDusuario", SqlDbType.VarChar, 20).Value =
                string.IsNullOrWhiteSpace(model.IDusuario)
                    ? DBNull.Value
                    : (object)model.IDusuario!.Trim();
            cmd.Parameters.Add("@MotivoCambio", SqlDbType.VarChar, 200).Value =
                string.IsNullOrWhiteSpace(model.MotivoCambio)
                    ? DBNull.Value
                    : (object)model.MotivoCambio.Trim();

            conexion.Open();
            using var reader = cmd.ExecuteReader();

            var resultado = new ProductosModel();
            if (reader.Read())
            {
                resultado.Mensaje = Convert.ToString(reader["Mensaje"]) ?? string.Empty;
                resultado.CodMensaje = Convert.ToString(reader["CodMensaje"]);
            }
            else
            {
                resultado.Mensaje = "El procedimiento no devolvió respuesta.";
                resultado.CodMensaje = "0";
            }

            return resultado;
        }
    }
}
