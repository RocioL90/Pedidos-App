using Models;
using Observer;
using System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Observer
{   
    public class LogisticaObservador : IObservador
    {
        public void Notificar(Pedido pedido)
        {
            Console.WriteLine("\n📦 NOTIFICACIÓN PARA LOGÍSTICA:");
            Console.WriteLine($"Nuevo pedido para procesar - Cliente: {pedido.Cliente}");
            Console.WriteLine($"Dirección de entrega: {pedido.Direccion}");
            Console.WriteLine($"Tipo de envío: {pedido.TipoEnvio}");
            Console.WriteLine($"Cantidad de productos: {pedido.Productos.Count}");
            Console.WriteLine($"Fecha de creación: {pedido.FechaCreacion:dd/MM/yyyy HH:mm}");
            Console.WriteLine("Pedido listo para preparar y despachar.");
        }
    }
}