using Models;
using Observer;
using Repository;
using System;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class PedidoService
    {
        private readonly IRepositorio<Pedido> _repositorio;
        private readonly List<IObservador> _observadores;

        public PedidoService(IRepositorio<Pedido> repositorio)
        {
            _repositorio = repositorio;
            _observadores = new List<IObservador>();
        }

        
        public void AgregarObservador(IObservador observador)
        {
            _observadores.Add(observador);
        }

        
        public void ConfirmarPedido(Pedido pedido)
        {
            if (pedido == null)
            {
                throw new ArgumentNullException(nameof(pedido), "El pedido no puede ser nulo");
            }

            if (!pedido.EsValido())
            {
                throw new InvalidOperationException("El pedido no es válido. Verifique que tenga cliente, dirección y al menos un producto.");
            }

            try
            {
                // Guarda el pedido en el repositorio
                _repositorio.Guardar(pedido);

                // Notifica a todos los observadores
                NotificarObservadores(pedido);

                Console.WriteLine("\n✅ Pedido confirmado y guardado exitosamente!");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al confirmar el pedido: {ex.Message}", ex);
            }
        }

        
        private void NotificarObservadores(Pedido pedido)
        {
            foreach (var observador in _observadores)
            {
                observador.Notificar(pedido);
            }
        }

        
        public List<Pedido> ObtenerTodosLosPedidos()
        {
            return _repositorio.ObtenerTodos();
        }
    }
}
