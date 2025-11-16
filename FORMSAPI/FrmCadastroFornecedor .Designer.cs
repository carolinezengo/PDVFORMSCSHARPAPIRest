
namespace FORMSAPI
{
    partial class FrmCadastroFornecedor
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            textCodigo = new TextBox();
            textNomeFantasia = new TextBox();
            textCNPJ = new TextBox();
            textDataCadastro = new TextBox();
            listEnd = new ListBox();
            textRazao = new TextBox();
            label7 = new Label();
            textEmail = new TextBox();
            label3 = new Label();
            BtnNovo = new Button();
            BtnAlterar = new Button();
            BtnSalvar = new Button();
            BtnBuscar = new Button();
            button5 = new Button();
            BtnExcluir = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 39);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(49, 15);
            label1.TabIndex = 0;
            label1.Text = "Codigo:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 89);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 1;
            label2.Text = "Nome:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(14, 267);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(37, 15);
            label4.TabIndex = 3;
            label4.Text = "CNPJ:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(14, 305);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(59, 15);
            label5.TabIndex = 4;
            label5.Text = "Endereço:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(14, 350);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(84, 15);
            label6.TabIndex = 5;
            label6.Text = "Data Cadastro:";
            // 
            // textCodigo
            // 
            textCodigo.Location = new Point(128, 39);
            textCodigo.Margin = new Padding(4, 3, 4, 3);
            textCodigo.Name = "textCodigo";
            textCodigo.Size = new Size(116, 23);
            textCodigo.TabIndex = 6;
            // 
            // textNomeFantasia
            // 
            textNomeFantasia.Location = new Point(128, 89);
            textNomeFantasia.Margin = new Padding(4, 3, 4, 3);
            textNomeFantasia.Name = "textNomeFantasia";
            textNomeFantasia.Size = new Size(248, 23);
            textNomeFantasia.TabIndex = 7;
            // 
            // textCNPJ
            // 
            textCNPJ.Location = new Point(128, 258);
            textCNPJ.Margin = new Padding(4, 3, 4, 3);
            textCNPJ.Name = "textCNPJ";
            textCNPJ.Size = new Size(248, 23);
            textCNPJ.TabIndex = 9;
            // 
            // textDataCadastro
            // 
            textDataCadastro.Location = new Point(128, 350);
            textDataCadastro.Margin = new Padding(4, 3, 4, 3);
            textDataCadastro.Name = "textDataCadastro";
            textDataCadastro.Size = new Size(116, 23);
            textDataCadastro.TabIndex = 11;
            // 
            // listEnd
            // 
            listEnd.FormattingEnabled = true;
            listEnd.ItemHeight = 15;
            listEnd.Location = new Point(128, 293);
            listEnd.Margin = new Padding(4, 3, 4, 3);
            listEnd.Name = "listEnd";
            listEnd.Size = new Size(146, 49);
            listEnd.TabIndex = 12;
            // 
            // textRazao
            // 
            textRazao.Location = new Point(128, 137);
            textRazao.Margin = new Padding(4, 3, 4, 3);
            textRazao.Name = "textRazao";
            textRazao.Size = new Size(248, 23);
            textRazao.TabIndex = 14;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(14, 137);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(75, 15);
            label7.TabIndex = 13;
            label7.Text = "Razão Social:";
            // 
            // textEmail
            // 
            textEmail.Location = new Point(128, 190);
            textEmail.Margin = new Padding(4, 3, 4, 3);
            textEmail.Name = "textEmail";
            textEmail.Size = new Size(248, 23);
            textEmail.TabIndex = 16;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(14, 190);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 15;
            label3.Text = "Email:";
            // 
            // BtnNovo
            // 
            BtnNovo.BackColor = SystemColors.Highlight;
            BtnNovo.ForeColor = SystemColors.ButtonHighlight;
            BtnNovo.Location = new Point(10, 389);
            BtnNovo.Margin = new Padding(4, 3, 4, 3);
            BtnNovo.Name = "BtnNovo";
            BtnNovo.Size = new Size(88, 27);
            BtnNovo.TabIndex = 59;
            BtnNovo.Text = "Novo";
            BtnNovo.UseVisualStyleBackColor = false;
            BtnNovo.Click += BtnNovo_Click;
            // 
            // BtnAlterar
            // 
            BtnAlterar.BackColor = SystemColors.Highlight;
            BtnAlterar.ForeColor = SystemColors.ButtonHighlight;
            BtnAlterar.Location = new Point(198, 389);
            BtnAlterar.Margin = new Padding(4, 3, 4, 3);
            BtnAlterar.Name = "BtnAlterar";
            BtnAlterar.Size = new Size(88, 27);
            BtnAlterar.TabIndex = 62;
            BtnAlterar.Text = "Alterar";
            BtnAlterar.UseVisualStyleBackColor = false;
            BtnAlterar.Click += BtnAlterar_Click;
            // 
            // BtnSalvar
            // 
            BtnSalvar.BackColor = SystemColors.Highlight;
            BtnSalvar.ForeColor = SystemColors.ButtonHighlight;
            BtnSalvar.Location = new Point(102, 389);
            BtnSalvar.Margin = new Padding(4, 3, 4, 3);
            BtnSalvar.Name = "BtnSalvar";
            BtnSalvar.Size = new Size(88, 27);
            BtnSalvar.TabIndex = 61;
            BtnSalvar.Text = "Salvar";
            BtnSalvar.UseVisualStyleBackColor = false;
            BtnSalvar.Click += BtnSalvar_Click;
            // 
            // BtnBuscar
            // 
            BtnBuscar.BackColor = SystemColors.Highlight;
            BtnBuscar.ForeColor = SystemColors.ButtonHighlight;
            BtnBuscar.Location = new Point(386, 389);
            BtnBuscar.Margin = new Padding(4, 3, 4, 3);
            BtnBuscar.Name = "BtnBuscar";
            BtnBuscar.Size = new Size(88, 27);
            BtnBuscar.TabIndex = 66;
            BtnBuscar.Text = "Buscar";
            BtnBuscar.UseVisualStyleBackColor = false;
            BtnBuscar.Click += BtnBuscar_Click;
            // 
            // button5
            // 
            button5.BackColor = SystemColors.Highlight;
            button5.ForeColor = SystemColors.ButtonHighlight;
            button5.Location = new Point(482, 389);
            button5.Margin = new Padding(4, 3, 4, 3);
            button5.Name = "button5";
            button5.Size = new Size(88, 27);
            button5.TabIndex = 65;
            button5.Text = "Sair";
            button5.UseVisualStyleBackColor = false;
            // 
            // BtnExcluir
            // 
            BtnExcluir.BackColor = SystemColors.Highlight;
            BtnExcluir.ForeColor = SystemColors.ButtonFace;
            BtnExcluir.Location = new Point(290, 389);
            BtnExcluir.Margin = new Padding(4, 3, 4, 3);
            BtnExcluir.Name = "BtnExcluir";
            BtnExcluir.Size = new Size(88, 27);
            BtnExcluir.TabIndex = 64;
            BtnExcluir.Text = "Excluir";
            BtnExcluir.UseVisualStyleBackColor = false;
            BtnExcluir.Click += BtnExcluir_Click;
            // 
            // FrmCadastroFornecedor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(602, 428);
            Controls.Add(BtnBuscar);
            Controls.Add(button5);
            Controls.Add(BtnExcluir);
            Controls.Add(BtnAlterar);
            Controls.Add(BtnSalvar);
            Controls.Add(BtnNovo);
            Controls.Add(textEmail);
            Controls.Add(label3);
            Controls.Add(textRazao);
            Controls.Add(label7);
            Controls.Add(listEnd);
            Controls.Add(textDataCadastro);
            Controls.Add(textCNPJ);
            Controls.Add(textNomeFantasia);
            Controls.Add(textCodigo);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            Margin = new Padding(4, 3, 4, 3);
            Name = "FrmCadastroFornecedor";
            Text = "Cadastro Fornecedor";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textCodigo;
        private System.Windows.Forms.TextBox textNomeFantasia;
        private System.Windows.Forms.TextBox textCNPJ;
        private System.Windows.Forms.TextBox textDataCadastro;
        private System.Windows.Forms.ListBox listEnd;
        private System.Windows.Forms.TextBox textRazao;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textEmail;
        private System.Windows.Forms.Label label3;
        private Button BtnNovo;
        private Button BtnAlterar;
        private Button BtnSalvar;
        private Button BtnBuscar;
        private Button button5;
        private Button BtnExcluir;
    }
}

