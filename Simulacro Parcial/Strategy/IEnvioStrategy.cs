using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategy
{    
    public interface IEnvioStrategy
    {
        string ObtenerNombre();
        decimal CalcularCosto(decimal subtotal);
        string ObtenerDescripcion();
    }
}
