namespace ProjectInsumosCC___Migracion.Models
{
    public class ProductosModel
    {


        public long IDproducto { get; set; }
        public string? IDusuario { get; set; }
        public int IDtipoEstado { get; set; }
        public string? CodigoProducto { get; set; }
        public string? ProductoNombre { get; set; }
        public string? Lote { get; set; }
        public DateTime? FechaIngreso { get; set; }

        public int? Estado { get; set; }
        public string? Mensaje { get; set; }
        public string? CodMensaje { get; set; }
        public string? UsuarioNombre { get; set; }
        public byte[]? RowVersion { get; set; }
        public string? RowVersionString { get; set; }
        public string? MotivoCambio { get; set; }
        public string? Ruta { get; set; }
        public string? Archivo { get; set; }
        public string? Codigo { get; set; }
        public string? CodigoProd { get; set; }
        public string? IDcategoria { get; set; }
        public string? DescCategoria { get; set; }
        public string? Producto { get; set; }
        public string? Descripcion { get; set; }

        // Campos nuevos del formulario "Cargar protocolo".
        // Pais: país elegido en el combo cboPais (obligatorio, uno solo).
        // Observaciones: texto opcional escrito por el usuario.
        public string? Pais { get; set; }
        public string? Observaciones { get; set; }

        public byte[]? PDF { get; set; }

    }
}
