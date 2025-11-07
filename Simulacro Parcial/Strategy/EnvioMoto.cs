using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategy
{    
    public class EnvioMoto : IEnvioStrategy
    {
        public string ObtenerNombre()
        {
            return "Envío por Moto";
        }

        public decimal CalcularCosto(decimal subtotal)
        {
            
            return 500m;
        }

        public string ObtenerDescripcion()
        {
            return "Entrega rápida en el día - Costo fijo: $500";
        }
    }
}
