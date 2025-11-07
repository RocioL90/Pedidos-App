using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Strategy
{   
    public class EnvioCorreo : IEnvioStrategy
    {
        public string ObtenerNombre()
        {
            return "Envío por Correo";
        }

        public decimal CalcularCosto(decimal subtotal)
        {
            
            decimal costo = subtotal * 0.10m;
            return costo < 300m ? 300m : costo;
        }

        public string ObtenerDescripcion()
        {
            return "Entrega en 3-5 días - Costo: 10% del subtotal (mínimo $300)";
        }
    }
}