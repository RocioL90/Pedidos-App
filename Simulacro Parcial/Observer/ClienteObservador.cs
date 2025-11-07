using Models;
using Observer;
using Models;
using System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Observer
{   
    public class ClienteObservador : IObservador
    {
        public void Notificar(Pedido pedido)
        {
            Console.WriteLine("\n📧 NOTIFICACIÓN PARA EL CLIENTE:");
            Console.WriteLine($"Hola {pedido.Cliente}!");
            Console.WriteLine($"Tu pedido ha sido confirmado exitosamente.");
            Console.WriteLine($"Total a pagar: ${pedido.Total}");
            Console.WriteLine($"Tipo de envío: {pedido.TipoEnvio}");
            Console.WriteLine($"Dirección: {pedido.Direccion}");
            Console.WriteLine("¡Gracias por tu compra!");
        }
    }
}
