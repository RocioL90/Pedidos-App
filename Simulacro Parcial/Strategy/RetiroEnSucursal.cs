using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategy
{    
    public class RetiroEnSucursal : IEnvioStrategy
    {
        public string ObtenerNombre()
        {
            return "Retiro en Sucursal";
        }

        public decimal CalcularCosto(decimal subtotal)
        {
            
            return 0m;
        }

        public string ObtenerDescripcion()
        {
            return "Retirá tu pedido en nuestra sucursal - Sin costo";
        }
    }
}