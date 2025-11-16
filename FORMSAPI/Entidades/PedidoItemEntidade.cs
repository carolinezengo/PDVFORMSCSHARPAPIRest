using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FORMSAPI.Entidades
{
    public class PedidoItemEntidade
    {
        public int PedidoId { get; set; }
        public int ProdutoId { get; set; }
        public ProdutoEntidade Produto { get; set; }    
        public int Quantidade { get; set; }
        public decimal ValorUnitario { get; set; }
      //  public decimal? DescontoPercentual { get; set; } // Opcional
      //  public decimal? ValorDesconto { get; set; } // Opcional
        public decimal ValorTotalProduto { get; set; }
    }
}
