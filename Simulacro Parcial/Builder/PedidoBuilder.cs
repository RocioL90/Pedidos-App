using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Builder
{    
    public class PedidoBuilder : IPedidoBuilder
    {
        private Pedido _pedido;

        public PedidoBuilder()
        {
            Reset();
        }

        public void Reset()
        {
            _pedido = new Pedido();
        }

        public IPedidoBuilder AgregarCliente(string cliente)
        {
            _pedido.Cliente = cliente;
            return this;
        }

        public IPedidoBuilder AgregarDireccion(string direccion)
        {
            _pedido.Direccion = direccion;
            return this;
        }

        public IPedidoBuilder AgregarProducto(Producto producto)
        {
            _pedido.Productos.Add(producto);
            return this;
        }

        public IPedidoBuilder EstablecerTipoEnvio(string tipoEnvio)
        {
            _pedido.TipoEnvio = tipoEnvio;
            return this;
        }

        public IPedidoBuilder CalcularTotales(decimal costoEnvio)
        {
            _pedido.CalcularSubtotal();
            _pedido.CostoEnvio = costoEnvio;
            _pedido.CalcularTotal();
            return this;
        }

        public Pedido Construir()
        {
            Pedido resultado = _pedido;
            Reset(); 
            return resultado;
        }
    }
}
