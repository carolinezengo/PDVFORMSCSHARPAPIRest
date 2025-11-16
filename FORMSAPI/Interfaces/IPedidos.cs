using FORMSAPI.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FORMSAPI.Interfaces
{
    public interface IPedidos
    {
        Task<List<PedidoEntidade>> Todos();
        Task<PedidoEntidade> BuscarPorId(int id);
        Task<bool> Incluir(PedidoEntidade pedido);
        Task<bool> Atualizar(PedidoEntidade pedido, int codigo);
        Task<bool> Apagar(int codigo);
    }
}
