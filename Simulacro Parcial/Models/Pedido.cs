using Models;
using System;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{    
    public class Pedido
    {
        public string Cliente { get; set; }
        public string Direccion { get; set; }
        public List<Producto> Productos { get; set; }
        public decimal Subtotal { get; set; }
        public decimal CostoEnvio { get; set; }
        public decimal Total { get; set; }
        public string TipoEnvio { get; set; }
        public DateTime FechaCreacion { get; set; }

        public Pedido()
        {
            Productos = new List<Producto>();
            FechaCreacion = DateTime.Now;
        }
                
        public void CalcularSubtotal()
        {
            Subtotal = Productos.Sum(p => p.CalcularSubtotal());
        }
       
        public void CalcularTotal()
        {
            Total = Subtotal + CostoEnvio;
        }
        
        public bool EsValido()
        {
            return !string.IsNullOrWhiteSpace(Cliente) &&
                   !string.IsNullOrWhiteSpace(Direccion) &&
                   Productos.Count > 0;
        }

        public override string ToString()
        {
            string detalle = $"\n===== PEDIDO =====\n";
            detalle += $"Cliente: {Cliente}\n";
            detalle += $"Dirección: {Direccion}\n";
            detalle += $"Tipo de Envío: {TipoEnvio}\n";
            detalle += $"Fecha: {FechaCreacion:dd/MM/yyyy HH:mm}\n\n";
            detalle += "Productos:\n";
            foreach (var producto in Productos)
            {
                detalle += $"  - {producto}\n";
            }
            detalle += $"\nSubtotal: ${Subtotal}\n";
            detalle += $"Costo de Envío: ${CostoEnvio}\n";
            detalle += $"TOTAL: ${Total}\n";
            detalle += "==================\n";
            return detalle;
        }
    }
}
