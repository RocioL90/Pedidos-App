using Controllers;
using Strategy;
using System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Views
{    
    public class MenuView
    {
        private readonly PedidoController _controller;

        public MenuView(PedidoController controller)
        {
            _controller = controller;
        }
       
        public void MostrarMenu()
        {
            bool salir = false;

            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("╔════════════════════════════════════════╗");
                Console.WriteLine("║   SISTEMA DE GESTIÓN DE PEDIDOS        ║");
                Console.WriteLine("╚════════════════════════════════════════╝");
                Console.WriteLine("\n1. Crear nuevo pedido");
                Console.WriteLine("2. Ver pedidos guardados");
                Console.WriteLine("3. Salir");
                Console.Write("\nSeleccione una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        CrearNuevoPedido();
                        break;
                    case "2":
                        _controller.MostrarPedidosGuardados();
                        Console.WriteLine("\nPresione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;
                    case "3":
                        salir = true;
                        Console.WriteLine("\n¡Hasta luego!");
                        break;
                    default:
                        Console.WriteLine("\n❌ Opción inválida. Presione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            }
        }
       
        private void CrearNuevoPedido()
        {
            try
            {
                Console.Clear();
                Console.WriteLine("╔════════════════════════════════════════╗");
                Console.WriteLine("║       CREAR NUEVO PEDIDO               ║");
                Console.WriteLine("╚════════════════════════════════════════╝\n");

                // Paso 1: Datos del cliente
                Console.WriteLine("--- DATOS DEL CLIENTE ---");
                Console.Write("Nombre del cliente: ");
                string cliente = Console.ReadLine();

                Console.Write("Dirección de entrega: ");
                string direccion = Console.ReadLine();

                _controller.EstablecerDatosCliente(cliente, direccion);

                // Paso 2: Agregar productos
                Console.WriteLine("\n--- AGREGAR PRODUCTOS ---");
                bool agregarMas = true;

                while (agregarMas)
                {
                    try
                    {
                        Console.Write("\nNombre del producto: ");
                        string nombre = Console.ReadLine();

                        Console.Write("Precio: $");
                        if (!decimal.TryParse(Console.ReadLine(), out decimal precio))
                        {
                            Console.WriteLine("❌ Precio inválido. Intente nuevamente.");
                            continue;
                        }

                        Console.Write("Cantidad: ");
                        if (!int.TryParse(Console.ReadLine(), out int cantidad))
                        {
                            Console.WriteLine("❌ Cantidad inválida. Intente nuevamente.");
                            continue;
                        }

                        _controller.AgregarProducto(nombre, precio, cantidad);

                        Console.Write("\n¿Desea agregar otro producto? (s/n): ");
                        agregarMas = Console.ReadLine()?.ToLower() == "s";
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"❌ Error: {ex.Message}");
                        Console.Write("¿Desea intentar agregar otro producto? (s/n): ");
                        agregarMas = Console.ReadLine()?.ToLower() == "s";
                    }
                }

                
                SeleccionarTipoEnvio();

                
                Console.Write("\n¿Confirmar el pedido? (s/n): ");
                if (Console.ReadLine()?.ToLower() == "s")
                {
                    _controller.ConfirmarPedido();
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }
                else
                {
                    Console.WriteLine("\n❌ Pedido cancelado.");
                    Console.WriteLine("Presione cualquier tecla para continuar...");
                    Console.ReadKey();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ Error al crear el pedido: {ex.Message}");
                Console.WriteLine("Presione cualquier tecla para continuar...");
                Console.ReadKey();
            }
        }

        
        private void SeleccionarTipoEnvio()
        {
            Console.WriteLine("\n--- SELECCIONAR TIPO DE ENVÍO ---");
            Console.WriteLine("1. Envío por Moto (Costo fijo: $500)");
            Console.WriteLine("2. Envío por Correo (10% del subtotal, mín. $300)");
            Console.WriteLine("3. Retiro en Sucursal (Sin costo)");
            Console.Write("\nSeleccione una opción: ");

            string opcion = Console.ReadLine();
            IEnvioStrategy estrategia = null;

            switch (opcion)
            {
                case "1":
                    estrategia = new EnvioMoto();
                    break;
                case "2":
                    estrategia = new EnvioCorreo();
                    break;
                case "3":
                    estrategia = new RetiroEnSucursal();
                    break;
                default:
                    Console.WriteLine("❌ Opción inválida. Se seleccionará Retiro en Sucursal por defecto.");
                    estrategia = new RetiroEnSucursal();
                    break;
            }

            _controller.EstablecerEstrategiaEnvio(estrategia);
            Console.WriteLine($"✅ Tipo de envío seleccionado: {estrategia.ObtenerNombre()}");
            Console.WriteLine($"   {estrategia.ObtenerDescripcion()}");
        }
    }
}
