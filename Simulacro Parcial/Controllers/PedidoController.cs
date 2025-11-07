using Builder;
using Models;
using Services;
using Strategy;
using System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers
{    
    public class PedidoController
    {
        private readonly PedidoService _pedidoService;
        private readonly IPedidoBuilder _builder;
        private IEnvioStrategy _estrategiaEnvio;

        // Constructor con inyección de dependencias
        public PedidoController(PedidoService pedidoService, IPedidoBuilder builder)
        {
            _pedidoService = pedidoService;
            _builder = builder;
        }

        public void EstablecerEstrategiaEnvio(IEnvioStrategy estrategia)
        {
            _estrategiaEnvio = estrategia;
        }

        public void AgregarProducto(string nombre, decimal precio, int cantidad)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(nombre))
                {
                    throw new ArgumentException("El nombre del producto no puede estar vacío");
                }

                if (precio <= 0)
                {
                    throw new ArgumentException("El precio debe ser mayor a 0");
                }

                if (cantidad <= 0)
                {
                    throw new ArgumentException("La cantidad debe ser mayor a 0");
                }

                var producto = new Producto(nombre, precio, cantidad);
                _builder.AgregarProducto(producto);

                Console.WriteLine($"✅ Producto agregado: {producto}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al agregar producto: {ex.Message}");
                throw;
            }
        }

       
        public void EstablecerDatosCliente(string cliente, string direccion)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(cliente))
                {
                    throw new ArgumentException("El nombre del cliente no puede estar vacío");
                }

                if (string.IsNullOrWhiteSpace(direccion))
                {
                    throw new ArgumentException("La dirección no puede estar vacía");
                }

                _builder.AgregarCliente(cliente).AgregarDireccion(direccion);

                Console.WriteLine($"✅ Datos del cliente establecidos");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al establecer datos del cliente: {ex.Message}");
                throw;
            }
        }

        /// Calcula los totales del pedido usando la estrategia de envío seleccionada

        public decimal CalcularTotales(decimal subtotal)
        {
            if (_estrategiaEnvio == null)
            {
                throw new InvalidOperationException("Debe seleccionar un tipo de envío antes de calcular totales");
            }

            decimal costoEnvio = _estrategiaEnvio.CalcularCosto(subtotal);
            return subtotal + costoEnvio;
        }        
       
        
        public void ConfirmarPedido()
        {
            try
            {
                if (_estrategiaEnvio == null)
                {
                    throw new InvalidOperationException("Debe seleccionar un tipo de envío antes de confirmar el pedido");
                }

                // Construir el pedido con el Builder
                decimal costoEnvio = _estrategiaEnvio.CalcularCosto(0); // Se recalculará dentro del builder
                _builder.EstablecerTipoEnvio(_estrategiaEnvio.ObtenerNombre());

                // Primero calcula el subtotal temporalmente
                var pedidoTemp = _builder.Construir();
                pedidoTemp.CalcularSubtotal();

                // Recalcula el costo de envío con el subtotal real
                costoEnvio = _estrategiaEnvio.CalcularCosto(pedidoTemp.Subtotal);

                // Reconstruye el pedido con el costo 
                foreach (var prod in pedidoTemp.Productos)
                {
                    _builder.AgregarProducto(prod);
                }
                _builder.AgregarCliente(pedidoTemp.Cliente)
                        .AgregarDireccion(pedidoTemp.Direccion)
                        .EstablecerTipoEnvio(_estrategiaEnvio.ObtenerNombre())
                        .CalcularTotales(costoEnvio);

                Pedido pedido = _builder.Construir();

                // Mostrar resumen antes de confirmar
                Console.WriteLine(pedido.ToString());

                // Confirmar a través del servicio 
                _pedidoService.ConfirmarPedido(pedido);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al confirmar pedido: {ex.Message}");
                throw;
            }
        }        
        /// Muestra todos los pedidos guardados
        
        public void MostrarPedidosGuardados()
        {
            try
            {
                var pedidos = _pedidoService.ObtenerTodosLosPedidos();

                if (pedidos.Count == 0)
                {
                    Console.WriteLine("\nNo hay pedidos guardados.");
                    return;
                }

                Console.WriteLine($"\n===== PEDIDOS GUARDADOS ({pedidos.Count}) =====");
                foreach (var pedido in pedidos)
                {
                    Console.WriteLine(pedido.ToString());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al mostrar pedidos: {ex.Message}");
            }
        }
    }
}
