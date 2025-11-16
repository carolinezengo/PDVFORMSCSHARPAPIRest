
namespace FORMSAPI
{
    partial class FrmCadastroProduto
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textFornecedor = new TextBox();
            label3 = new Label();
            label7 = new Label();
            listDescricao = new ListBox();
            textDataCadastro = new TextBox();
            textQuantidade = new TextBox();
            textNomeProduto = new TextBox();
            textCodigo = new TextBox();
            label6 = new Label();
            label4 = new Label();
            label2 = new Label();
            label1 = new Label();
            BtnBuscar = new Button();
            button5 = new Button();
            BtnExcluir = new Button();
            BtnAlterar = new Button();
            BtnSalvar = new Button();
            BtnNovo = new Button();
            textValorUnitario = new TextBox();
            label5 = new Label();
            SuspendLayout();
            // 
            // textFornecedor
            // 
            textFornecedor.Location = new Point(150, 224);
            textFornecedor.Margin = new Padding(4, 3, 4, 3);
            textFornecedor.Name = "textFornecedor";
            textFornecedor.Size = new Size(248, 23);
            textFornecedor.TabIndex = 30;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 224);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(70, 15);
            label3.TabIndex = 29;
            label3.Text = "Fornecedor:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(36, 157);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(61, 15);
            label7.TabIndex = 27;
            label7.Text = "Descriçao:";
            // 
            // listDescricao
            // 
            listDescricao.FormattingEnabled = true;
            listDescricao.ItemHeight = 15;
            listDescricao.Location = new Point(150, 153);
            listDescricao.Margin = new Padding(4, 3, 4, 3);
            listDescricao.Name = "listDescricao";
            listDescricao.Size = new Size(146, 49);
            listDescricao.TabIndex = 26;
            // 
            // textDataCadastro
            // 
            textDataCadastro.Location = new Point(150, 354);
            textDataCadastro.Margin = new Padding(4, 3, 4, 3);
            textDataCadastro.Name = "textDataCadastro";
            textDataCadastro.Size = new Size(116, 23);
            textDataCadastro.TabIndex = 25;
            // 
            // textQuantidade
            // 
            textQuantidade.Location = new Point(149, 262);
            textQuantidade.Margin = new Padding(4, 3, 4, 3);
            textQuantidade.Name = "textQuantidade";
            textQuantidade.Size = new Size(248, 23);
            textQuantidade.TabIndex = 24;
            // 
            // textNomeProduto
            // 
            textNomeProduto.Location = new Point(150, 108);
            textNomeProduto.Margin = new Padding(4, 3, 4, 3);
            textNomeProduto.Name = "textNomeProduto";
            textNomeProduto.Size = new Size(248, 23);
            textNomeProduto.TabIndex = 23;
            // 
            // textCodigo
            // 
            textCodigo.Location = new Point(150, 59);
            textCodigo.Margin = new Padding(4, 3, 4, 3);
            textCodigo.Name = "textCodigo";
            textCodigo.Size = new Size(248, 23);
            textCodigo.TabIndex = 22;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(36, 354);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(84, 15);
            label6.TabIndex = 21;
            label6.Text = "Data Cadastro:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(35, 270);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(72, 15);
            label4.TabIndex = 19;
            label4.Text = "Quantidade:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 108);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(53, 15);
            label2.TabIndex = 18;
            label2.Text = "Produto:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(36, 59);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(49, 15);
            label1.TabIndex = 17;
            label1.Text = "Codigo:";
            // 
            // BtnBuscar
            // 
            BtnBuscar.BackColor = SystemColors.Highlight;
            BtnBuscar.ForeColor = SystemColors.ButtonHighlight;
            BtnBuscar.Location = new Point(385, 385);
            BtnBuscar.Margin = new Padding(4, 3, 4, 3);
            BtnBuscar.Name = "BtnBuscar";
            BtnBuscar.Size = new Size(88, 27);
            BtnBuscar.TabIndex = 69;
            BtnBuscar.Text = "Buscar";
            BtnBuscar.UseVisualStyleBackColor = false;
            // 
            // button5
            // 
            button5.BackColor = SystemColors.Highlight;
            button5.ForeColor = SystemColors.ButtonHighlight;
            button5.Location = new Point(481, 385);
            button5.Margin = new Padding(4, 3, 4, 3);
            button5.Name = "button5";
            button5.Size = new Size(88, 27);
            button5.TabIndex = 68;
            button5.Text = "Sair";
            button5.UseVisualStyleBackColor = false;
            // 
            // BtnExcluir
            // 
            BtnExcluir.BackColor = SystemColors.Highlight;
            BtnExcluir.ForeColor = SystemColors.ButtonFace;
            BtnExcluir.Location = new Point(289, 385);
            BtnExcluir.Margin = new Padding(4, 3, 4, 3);
            BtnExcluir.Name = "BtnExcluir";
            BtnExcluir.Size = new Size(88, 27);
            BtnExcluir.TabIndex = 67;
            BtnExcluir.Text = "Excluir";
            BtnExcluir.UseVisualStyleBackColor = false;
            BtnExcluir.Click += BtnExcluir_Click;
            // 
            // BtnAlterar
            // 
            BtnAlterar.BackColor = SystemColors.Highlight;
            BtnAlterar.ForeColor = SystemColors.ButtonHighlight;
            BtnAlterar.Location = new Point(193, 385);
            BtnAlterar.Margin = new Padding(4, 3, 4, 3);
            BtnAlterar.Name = "BtnAlterar";
            BtnAlterar.Size = new Size(88, 27);
            BtnAlterar.TabIndex = 66;
            BtnAlterar.Text = "Alterar";
            BtnAlterar.UseVisualStyleBackColor = false;
            BtnAlterar.Click += BtnAlterar_Click;
            // 
            // BtnSalvar
            // 
            BtnSalvar.BackColor = SystemColors.Highlight;
            BtnSalvar.ForeColor = SystemColors.ButtonHighlight;
            BtnSalvar.Location = new Point(97, 385);
            BtnSalvar.Margin = new Padding(4, 3, 4, 3);
            BtnSalvar.Name = "BtnSalvar";
            BtnSalvar.Size = new Size(88, 27);
            BtnSalvar.TabIndex = 65;
            BtnSalvar.Text = "Salvar";
            BtnSalvar.UseVisualStyleBackColor = false;
            BtnSalvar.Click += BtnSalvar_Click;
            // 
            // BtnNovo
            // 
            BtnNovo.BackColor = SystemColors.Highlight;
            BtnNovo.ForeColor = SystemColors.ButtonHighlight;
            BtnNovo.Location = new Point(1, 385);
            BtnNovo.Margin = new Padding(4, 3, 4, 3);
            BtnNovo.Name = "BtnNovo";
            BtnNovo.Size = new Size(88, 27);
            BtnNovo.TabIndex = 64;
            BtnNovo.Text = "Novo";
            BtnNovo.UseVisualStyleBackColor = false;
            BtnNovo.Click += BtnNovo_Click;
            // 
            // textValorUnitario
            // 
            textValorUnitario.Location = new Point(148, 303);
            textValorUnitario.Margin = new Padding(4, 3, 4, 3);
            textValorUnitario.Name = "textValorUnitario";
            textValorUnitario.Size = new Size(248, 23);
            textValorUnitario.TabIndex = 71;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(34, 311);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(78, 15);
            label5.TabIndex = 70;
            label5.Text = "ValorUnitario:";
            // 
            // FrmCadastroProduto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(575, 415);
            Controls.Add(textValorUnitario);
            Controls.Add(label5);
            Controls.Add(BtnBuscar);
            Controls.Add(button5);
            Controls.Add(BtnExcluir);
            Controls.Add(BtnAlterar);
            Controls.Add(BtnSalvar);
            Controls.Add(BtnNovo);
            Controls.Add(textFornecedor);
            Controls.Add(label3);
            Controls.Add(label7);
            Controls.Add(listDescricao);
            Controls.Add(textDataCadastro);
            Controls.Add(textQuantidade);
            Controls.Add(textNomeProduto);
            Controls.Add(textCodigo);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            Margin = new Padding(4, 3, 4, 3);
            Name = "FrmCadastroProduto";
            Text = "CadastroProduto";
            Load += CadastroProduto_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox textFornecedor;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ListBox listDescricao;
        private System.Windows.Forms.TextBox textDataCadastro;
        private System.Windows.Forms.TextBox textQuantidade;
        private System.Windows.Forms.TextBox textNomeProduto;
        private System.Windows.Forms.TextBox textCodigo;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private Button BtnBuscar;
        private Button button5;
        private Button BtnExcluir;
        private Button BtnAlterar;
        private Button BtnSalvar;
        private Button BtnNovo;
        private TextBox textValorUnitario;
        private Label label5;
    }
}