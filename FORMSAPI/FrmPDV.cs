using FORMSAPI.Entidades;
using FORMSAPI.Metodos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FORMSAPI
{
    public partial class FrmPDV : Form
    {
        PedidoEntidade pedido = new PedidoEntidade();
        private List<PedidoItemEntidade> produtosSelecionados = new List<PedidoItemEntidade>();

        public void RenomearDataGridProdutoOrcamento()
        {
            dgvProdutoOrcamento.Columns.Add("Quantidade", "Quantidade");
            dgvProdutoOrcamento.Columns.Add("Nome", "Nome");
            dgvProdutoOrcamento.Columns.Add("Nome", "Valor Unitario");
            dgvProdutoOrcamento.Columns.Add("Nome", "Valor Total");
        }
        public FrmPDV()
        {
            InitializeComponent();
            //listCliente.Text = pedido.Cliente.Nome;
            //

            listCliente.DisplayMember = "Nome"; // Propriedade a ser exibida no ListBox
            listCliente.ValueMember = "Id";
            listProduto.DataSource = pedido.Itens;

            listProduto.DisplayMember = "Nome"; // Propriedade a ser exibida no ListBox
            listProduto.ValueMember = "Id";
            RenomearDataGridProdutoOrcamento();
        }

        private void PDV_Load(object sender, EventArgs e)
        {


        }

        private void BtnSalvar_Click(object sender, EventArgs e)
        {


        }

        private void dgvProdutoOrcamento_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void adicionar_Click(object sender, EventArgs e)
        {
          
        // Obtém o objeto Produto selecionado no ListBox
        PedidoItemEntidade produtoSelecionado = (PedidoItemEntidade)listProduto.SelectedItem;

            if (produtoSelecionado != null && !produtosSelecionados.Contains(produtoSelecionado))
            {
                produtosSelecionados.Add(produtoSelecionado);

                // Atualiza o DataGridView com a nova lista
                AtualizarDataGridView();
            }
        }

        private void AtualizarDataGridView()
        {
            // Limpa a fonte de dados atual e atribui a nova lista
            dgvProdutoOrcamento.DataSource = null;
            dgvProdutoOrcamento.DataSource = produtosSelecionados;
        }
    }
}
