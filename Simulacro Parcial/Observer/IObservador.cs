using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Observer
{    
    public interface IObservador
    {
        void Notificar(Pedido pedido);
    }
}
