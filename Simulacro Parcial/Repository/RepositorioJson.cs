using Models;
using Repository;
using System;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Repository
{
    public class RepositorioJson : IRepositorio<Pedido>
    {
        private readonly string _rutaArchivo;
        private readonly JsonSerializerOptions _opciones;

        public RepositorioJson(string rutaArchivo = "pedidos.json")
        {
            _rutaArchivo = rutaArchivo;
            _opciones = new JsonSerializerOptions
            {
                WriteIndented = true, 
                PropertyNameCaseInsensitive = true
            };
        }
                
        public void Guardar(Pedido entidad)
        {
            try
            {
                List<Pedido> pedidos = ObtenerTodos();
                pedidos.Add(entidad);
                GuardarTodos(pedidos);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al guardar el pedido: {ex.Message}", ex);
            }
        }

        public List<Pedido> ObtenerTodos()
        {
            try
            {
                if (!File.Exists(_rutaArchivo))
                {
                    return new List<Pedido>();
                }

                string json = File.ReadAllText(_rutaArchivo);

                if (string.IsNullOrWhiteSpace(json))
                {
                    return new List<Pedido>();
                }

                return JsonSerializer.Deserialize<List<Pedido>>(json, _opciones) ?? new List<Pedido>();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al leer los pedidos: {ex.Message}", ex);
            }
        }

        public void GuardarTodos(List<Pedido> entidades)
        {
            try
            {
                string json = JsonSerializer.Serialize(entidades, _opciones);
                File.WriteAllText(_rutaArchivo, json);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al guardar todos los pedidos: {ex.Message}", ex);
            }
        }
    }
}
