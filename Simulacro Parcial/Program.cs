using Builder;
using Controllers;
using Models;
using Observer;
using Repository;
using Services;
using Views;
using System;

namespace PedidosApp
{   
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Configuración de Inyección de Dependencias
                // Crea el repositorio
                IRepositorio<Pedido> repositorio = new RepositorioJson("pedidos.json");

                // Crea el servicio con el repositorio
                PedidoService pedidoService = new PedidoService(repositorio);

                // Agrega observadores al servicio
                pedidoService.AgregarObservador(new ClienteObservador());
                pedidoService.AgregarObservador(new LogisticaObservador());

                // Crea el builder
                IPedidoBuilder builder = new PedidoBuilder();

                // Crea el controlador con las dependencias
                PedidoController controller = new PedidoController(pedidoService, builder);

                // Crea la vista con el controlador
                MenuView menu = new MenuView(controller);

                // Inicia la aplicación
                menu.MostrarMenu();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error fatal en la aplicación: {ex.Message}");
                Console.WriteLine("\nPresione cualquier tecla para salir...");
                Console.ReadKey();
            }
        }
    }
}
