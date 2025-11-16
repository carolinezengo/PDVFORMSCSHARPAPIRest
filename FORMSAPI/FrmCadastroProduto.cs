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
using Produto = FORMSAPI.Metodos.Produto;

namespace FORMSAPI
{
    public partial class FrmCadastroProduto : Form
    {
        public FrmCadastroProduto()
        {
            InitializeComponent();
        }

        private void CadastroProduto_Load(object sender, EventArgs e)
        {

        }





        private void BtnNovo_Click(object sender, EventArgs e)
        {
            textCodigo.Text = "";
            textNomeProduto.Text = "";
            listDescricao.Text = "";
            textFornecedor.Text = "";
            textQuantidade.Text = "";
            textDataCadastro.Text = "";
        }

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            try
            {

                ProdutoEntidade produto = new ProdutoEntidade
                {

                    Codigo = Convert.ToInt32(textCodigo.Text),
                    Nome = textNomeProduto.Text,
                    Descricao = listDescricao.Text,
                    CodigoFornecedor = Convert.ToInt32(textFornecedor.Text),
                    Quantidade = Convert.ToInt32(textQuantidade.Text),
                    ValorUnitario = Convert.ToDouble(textValorUnitario.Text)


                };





                var acessaAPI = new Produto();
                bool resposta = await acessaAPI.Incluir(produto);
                if (resposta == true)
                {
                    textCodigo.Text = "";
                    textNomeProduto.Text = "";
                    listDescricao.Text = "";
                    textFornecedor.Text = "";
                    textQuantidade.Text = "";
                    textValorUnitario.Text = "";
                    textDataCadastro.Text = "";

                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro : " + ex.Message);
            }
        }

        private async void BtnAlterar_Click(object sender, EventArgs e)
        {
            try
            {

                ProdutoEntidade produto = new ProdutoEntidade
                {

                    Codigo = Convert.ToInt32(textCodigo.Text),
                    Nome = textNomeProduto.Text,
                    Descricao = listDescricao.Text,
                    CodigoFornecedor = Convert.ToInt32(textFornecedor.Text),
                    Quantidade = Convert.ToInt32(textQuantidade.Text),
                    ValorUnitario = Convert.ToDouble(textValorUnitario.Text)

                };


                int codigo = Convert.ToInt32(textCodigo.Text);





                var acessaAPI = new Produto();
                bool resposta = await acessaAPI.Atualizar(produto, codigo);
                if (resposta == true)
                {
                    textCodigo.Text = "";
                    textNomeProduto.Text = "";
                    listDescricao.Text = "";
                    textFornecedor.Text = "";
                    textQuantidade.Text = "";
                    textValorUnitario.Text = "";
                    textDataCadastro.Text = "";

                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro : " + ex.Message);
            }
        }

        private async void BtnExcluir_Click(object sender, EventArgs e)
        {
            try
            {


                int codigo = Convert.ToInt32(textCodigo.Text);

                var acessaAPI = new Produto();
                bool resposta = await acessaAPI.Apagar(codigo);
                if (resposta == true)
                {
                    textCodigo.Text = "";
                    textNomeProduto.Text = "";
                    listDescricao.Text = "";
                    textFornecedor.Text = "";
                    textQuantidade.Text = "";
                    textValorUnitario.Text = "";
                    textDataCadastro.Text = "";

                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro : " + ex.Message);

            }
        }
    }
}
