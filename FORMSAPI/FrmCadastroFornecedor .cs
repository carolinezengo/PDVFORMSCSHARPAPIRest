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
    public partial class FrmCadastroFornecedor : Form
    {
        public FrmCadastroFornecedor()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void BtnNovo_Click(object sender, EventArgs e)
        {
            textCodigo.Text = "";
            textNomeFantasia.Text = "";
            textRazao.Text = "";
            textEmail.Text = "";
            textCNPJ.Text = "";
            listEnd.Text = "";



        }

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            try
            {

                FornecedorEntidade fornecedor = new FornecedorEntidade
                {

                    Codigo = Convert.ToInt32(textCodigo.Text),
                    Nome = textNomeFantasia.Text,
                    RazaoSocial = textRazao.Text,
                    Email = textEmail.Text,
                    CNPJ = textCNPJ.Text,
                    Endereco = listEnd.Text

                };




                var acessaAPI = new Fornecedor();
                bool resposta = await acessaAPI.Incluir(fornecedor);
                if (resposta == true)
                {
                    textCodigo.Text = "";
                    textNomeFantasia.Text = "";
                    textRazao.Text = "";
                    textEmail.Text = "";
                    textCNPJ.Text = "";
                    listEnd.Text = "";


                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro : " + ex.Message);
            }
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
        }

        private async void BtnAlterar_Click(object sender, EventArgs e)
        {
            try
            {


                FornecedorEntidade fornecedor = new FornecedorEntidade
                {

                    Codigo = Convert.ToInt32(textCodigo.Text),
                    Nome = textNomeFantasia.Text,
                    RazaoSocial = textRazao.Text,
                    Email = textEmail.Text,
                    CNPJ = textCNPJ.Text,
                    Endereco = listEnd.Text

                };


                int codigo = Convert.ToInt32(textCodigo.Text);





                var acessaAPI = new Fornecedor();
                bool resposta = await acessaAPI.Atualizar(fornecedor, codigo);
                if (resposta == true)
                {
                    textCodigo.Text = "";
                    textNomeFantasia.Text = "";
                    textRazao.Text = "";
                    textEmail.Text = "";
                    textCNPJ.Text = "";
                    listEnd.Text = "";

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

                var acessaAPI = new Fornecedor();
                bool resposta = await acessaAPI.Apagar(codigo);
                if (resposta == true)
                {
                    textCodigo.Text = "";
                    textNomeFantasia.Text = "";
                    textRazao.Text = "";
                    textEmail.Text = "";
                    textCNPJ.Text = "";
                    listEnd.Text = "";

                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro : " + ex.Message);
            }
        }
    }
}
