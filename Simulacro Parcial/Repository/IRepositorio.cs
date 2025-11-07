using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Repository
{
    public interface IRepositorio<T>
    {
        void Guardar(T entidad);
        List<T> ObtenerTodos();
        void GuardarTodos(List<T> entidades);
    }
}
