using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PROJECT_INSUMOS.Datos;
using PROJECT_INSUMOS.Models;
using ProjectInsumosCC___Migracion.Datos;
using ProjectInsumosCC___Migracion.Models;
using System.IO;
using System.Linq;

namespace ProjectInsumosCC___Migracion.Controllers
{
    public class ControlCalidadController : Controller
    {

        TransaccionesDatos _transaccionesDatos = new TransaccionesDatos();
        [Authorize]
        public IActionResult frmNUEVO()
        {
            return View();
        }

        [Authorize]
        public IActionResult frmBAHIA()
        {
            return View();
        }

        [Authorize]
        public IActionResult frmCOSMETICOS()
        {
            return View();
        }

        [Authorize]
        public IActionResult frmESTADO()
        {
            return View();
        }

        [Authorize]
        public IActionResult frmFLORESTA()
        {
            return View();
        }

        [Authorize]
        public IActionResult frmGALENICOS()
        {
            return View();
        }

        [Authorize]
        public IActionResult frmGENERICOS()
        {
            return View();
        }

        [Authorize]
        public IActionResult frmMAQUILA()
        {
            return View();
        }

        [Authorize]
        public IActionResult frmCOMERCIALOTCX()
        {
            return View();
        }

        [Authorize]
        public IActionResult frmCOMERCIALRX()
        {
            return View();
        }

        [Authorize]
        public IActionResult frmVARIOS()
        {
            return View();
        }

        [Authorize]
        public IActionResult frmGENERAL()
        {
            return View();
        }
        [Authorize]

        public IActionResult frmLOTE() 
        {
            return View();
        }

        [Authorize]
        [HttpGet]
        public IActionResult CC_ListarProductosPorCategoria_Controller(int? idCategoria = null)
        {
            try
            {
                var datos = _transaccionesDatos.CC_ListarProductosPorCategoria(idCategoria);

                // Si no hay registros, devuelve 200 OK con data vacía.
                return Ok(new
                {
                    data = datos
                });
            }
            catch (Exception ex)
            {
                // Este bloque solo se ejecuta si existe un error real
                // de conexión, SQL o ejecución del procedimiento.
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    data = Array.Empty<ProductosModel>(),
                    codMensaje = 0,
                    mensaje = "Ocurrió un error al consultar los movimientos."
                });
            }
        }

        [Authorize]

        [HttpGet]
        public IActionResult CC_ObtenerDatoProducto_Controller([FromQuery] string codigo)
        {
            try
            {
                var producto = _transaccionesDatos.CC_ObtenerDatoProducto_Dato(codigo);

                if (producto is null)
                {
                    return NotFound(new
                    {
                        CodMensaje = 0,
                        Mensaje = "No se encontró un producto con ese código."
                    });
                }

                return Ok(new
                {
                    CodMensaje = 1,
                    Mensaje = "Producto encontrado.",
                    Datos = producto
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    CodMensaje = 0,
                    Mensaje = "Ocurrió un error al consultar el producto."
                });
            }
        }
        [Authorize]
        [HttpGet]
        public IActionResult CC_BuscarProtocolosPorProducto_Controller(string Codigo)
        {
            try
            {
                var datos = _transaccionesDatos.CC_BuscarProtocolosPorProducto(Codigo).ToList();

                return Ok(new { data = datos }); // Si no hay filas: data = []
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    data = Array.Empty<ProductosModel>(),
                    codMensaje = 0,
                    mensaje = "Ocurrió un error al consultar los protocolos."
                });
            }
        }
        [Authorize]
        [HttpGet]
        public IActionResult CC_ConsultarLoteProtocolo_Controller(string lote)
        {
            try
            {
                var registros = _transaccionesDatos.CC_ConsultarLoteProtocolo(lote).ToList();

                var respuestaSinRegistros = registros.FirstOrDefault(registro => registro.CodMensaje == "0");

                if (respuestaSinRegistros != null)
                {
                    return Ok(new
                    {
                        data = Array.Empty<ProductosModel>(),
                        codMensaje = respuestaSinRegistros.CodMensaje,
                        mensaje = respuestaSinRegistros.Mensaje
                    });
                }

                return Ok(new
                {
                    data = registros
                });
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    data = Array.Empty<ProductosModel>(),
                    codMensaje = "0",
                    mensaje = "Ocurrió un error al consultar los protocolos."
                });
            }
        }
        [Authorize]

        [HttpGet]
        public async Task<IActionResult> VerPDF_Controller(long IDproducto)
        {
            var producto = await _transaccionesDatos.ObtenerPDF(IDproducto);

            if (producto == null || producto.PDF == null)
                return NotFound("No se encontró el archivo PDF.");

            return File(producto.PDF, "application/pdf");
        }

        // =====================================================================
        // ENDPOINT DE PRUEBA PARA EL REGISTRO DE PROTOCOLOS (AJAX)

        [Authorize]
        [HttpPost]
        public IActionResult CC_AgregarProtocoloPortugal_Controller([FromBody]ProductosModel model)
        {
            if (model is null)
            {
                return BadRequest(new
                {
                    CodMensaje = 0,
                    Mensaje = "No se recibieron los datos del protocolo."
                });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    CodMensaje = 0,
                    Mensaje = "Los datos recibidos no son válidos."
                });
            }

            try
            {
                ProductosModel resultado =_transaccionesDatos.CC_AgregarProtocoloPortugal_Dato(model);

                return Json(new
                {
                    CodMensaje = resultado.CodMensaje,
                    Mensaje = resultado.Mensaje
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    CodMensaje = 0,
                    Mensaje = "Ocurrió un error interno al registrar el protocolo."
                });
            }
        }

        // =====================================================================
        // ELIMINAR PROTOCOLO (solo frmGENERAL)
        // El procedure usp_EliminarProtocoloPortugal exige IDusuario y MotivoCambio.
        // =====================================================================
        [Authorize]
        [HttpPost]
        public IActionResult CC_EliminarProtocolo_Controller([FromBody] ProductosModel model)
        {
            if (model is null || model.IDproducto <= 0)
            {
                return BadRequest(new
                {
                    CodMensaje = 0,
                    Mensaje = "No se recibió un protocolo válido."
                });
            }

            if (string.IsNullOrWhiteSpace(model.IDusuario))
            {
                return BadRequest(new
                {
                    CodMensaje = 0,
                    Mensaje = "El usuario es obligatorio."
                });
            }

            if (string.IsNullOrWhiteSpace(model.MotivoCambio) || model.MotivoCambio.Trim().Length > 200)
            {
                return BadRequest(new
                {
                    CodMensaje = 0,
                    Mensaje = "El motivo de eliminación es obligatorio (máximo 200 caracteres)."
                });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    CodMensaje = 0,
                    Mensaje = "Los datos recibidos no son válidos."
                });
            }

            try
            {
                model.IDusuario = model.IDusuario.Trim();
                model.MotivoCambio = model.MotivoCambio.Trim();

                ProductosModel resultado = _transaccionesDatos.CC_EliminarProtocolo_Dato(model);

                return Json(new
                {
                    CodMensaje = resultado.CodMensaje,
                    Mensaje = resultado.Mensaje
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    CodMensaje = 0,
                    Mensaje = "Ocurrió un error interno al eliminar el protocolo."
                });
            }
        }
        
        [Authorize]
        [HttpPost]
        public IActionResult ListarPdf(string ruta)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ruta))
                {
                    return Json(new
                    {
                        success = false,
                        mensaje = "Debe ingresar una ruta."
                    });
                }

                // Validar que la carpeta exista
                if (!Directory.Exists(ruta))
                {
                    return Json(new
                    {
                        success = false,
                        mensaje = "La carpeta indicada no existe o no es accesible."
                    });
                }

                // Buscar todos los archivos PDF
                var archivos = Directory.GetFiles(
                    ruta,
                    "*.pdf",
                    SearchOption.TopDirectoryOnly
                );

                var resultado = archivos.Select((archivo, index) => new
                {
                    idArchivo = index + 1,
                    nombre = Path.GetFileName(archivo),
                    ruta = archivo
                }).ToList();

                return Json(new
                {
                    success = true,
                    mensaje = $"{resultado.Count} documentos encontrados.",
                    archivos = resultado
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    mensaje = ex.Message
                });
            }
        }

    }
}
