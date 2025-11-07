using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Builder
{    
    public interface IPedidoBuilder
    {
        IPedidoBuilder AgregarCliente(string cliente);
        IPedidoBuilder AgregarDireccion(string direccion);
        IPedidoBuilder AgregarProducto(Producto producto);
        IPedidoBuilder CalcularTotales(decimal costoEnvio);
        IPedidoBuilder EstablecerTipoEnvio(string tipoEnvio);
        Pedido Construir();
        void Reset();
    }
}
