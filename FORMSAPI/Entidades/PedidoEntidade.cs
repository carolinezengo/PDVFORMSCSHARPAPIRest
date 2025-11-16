using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FORMSAPI.Entidades
{
    public class PedidoEntidade
    {
        public int NumeroPedido { get; set; }

        public int IdCliente { get; set; }

        public double ValorTotalPedido { get; set; }

        public ClienteEntindade Cliente { get; set; }

        
       public ICollection<ClienteEntindade> ListaCliente { get; set; }
        public ICollection<ProdutoEntidade> ItensPedido {  get; set; }
        public List<PedidoItemEntidade> Itens { get; set; }

    }
}
