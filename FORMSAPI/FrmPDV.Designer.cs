
namespace FORMSAPI
{
    partial class FrmPDV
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
            textBox6 = new TextBox();
            textBox1 = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label2 = new Label();
            label1 = new Label();
            label4 = new Label();
            textBox4 = new TextBox();
            textBox7 = new TextBox();
            label7 = new Label();
            BtnBuscar = new Button();
            button5 = new Button();
            BtnExcluir = new Button();
            BtnAlterar = new Button();
            BtnSalvar = new Button();
            BtnNovo = new Button();
            dgvProdutoOrcamento = new DataGridView();
            label8 = new Label();
            listCliente = new ListBox();
            listProduto = new ListBox();
            adicionar = new Button();
            remover = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProdutoOrcamento).BeginInit();
            SuspendLayout();
            // 
            // textBox6
            // 
            textBox6.Location = new Point(578, 21);
            textBox6.Margin = new Padding(4, 3, 4, 3);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(116, 23);
            textBox6.TabIndex = 25;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(116, 31);
            textBox1.Margin = new Padding(4, 3, 4, 3);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(248, 23);
            textBox1.TabIndex = 22;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(462, 21);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(80, 15);
            label6.TabIndex = 21;
            label6.Text = "Data Compra:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(26, 143);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(53, 15);
            label5.TabIndex = 20;
            label5.Text = "Produto:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(23, 89);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(83, 15);
            label2.TabIndex = 18;
            label2.Text = "Nome Cliente:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 39);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(49, 15);
            label1.TabIndex = 17;
            label1.Text = "Codigo:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(584, 158);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(72, 15);
            label4.TabIndex = 19;
            label4.Text = "Quantidade:";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(584, 176);
            textBox4.Margin = new Padding(4, 3, 4, 3);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(61, 23);
            textBox4.TabIndex = 24;
            // 
            // textBox7
            // 
            textBox7.Location = new Point(578, 392);
            textBox7.Margin = new Padding(4, 3, 4, 3);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(116, 23);
            textBox7.TabIndex = 31;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(513, 395);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(64, 15);
            label7.TabIndex = 30;
            label7.Text = "Valor Total:";
            // 
            // BtnBuscar
            // 
            BtnBuscar.BackColor = SystemColors.Highlight;
            BtnBuscar.ForeColor = SystemColors.ButtonHighlight;
            BtnBuscar.Location = new Point(454, 430);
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
            button5.Location = new Point(578, 430);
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
            BtnExcluir.Location = new Point(339, 430);
            BtnExcluir.Margin = new Padding(4, 3, 4, 3);
            BtnExcluir.Name = "BtnExcluir";
            BtnExcluir.Size = new Size(88, 27);
            BtnExcluir.TabIndex = 67;
            BtnExcluir.Text = "Excluir";
            BtnExcluir.UseVisualStyleBackColor = false;
            // 
            // BtnAlterar
            // 
            BtnAlterar.BackColor = SystemColors.Highlight;
            BtnAlterar.ForeColor = SystemColors.ButtonHighlight;
            BtnAlterar.Location = new Point(225, 430);
            BtnAlterar.Margin = new Padding(4, 3, 4, 3);
            BtnAlterar.Name = "BtnAlterar";
            BtnAlterar.Size = new Size(88, 27);
            BtnAlterar.TabIndex = 66;
            BtnAlterar.Text = "Alterar";
            BtnAlterar.UseVisualStyleBackColor = false;
            // 
            // BtnSalvar
            // 
            BtnSalvar.BackColor = SystemColors.Highlight;
            BtnSalvar.ForeColor = SystemColors.ButtonHighlight;
            BtnSalvar.Location = new Point(116, 430);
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
            BtnNovo.Location = new Point(13, 430);
            BtnNovo.Margin = new Padding(4, 3, 4, 3);
            BtnNovo.Name = "BtnNovo";
            BtnNovo.Size = new Size(88, 27);
            BtnNovo.TabIndex = 64;
            BtnNovo.Text = "Novo";
            BtnNovo.UseVisualStyleBackColor = false;
            // 
            // dgvProdutoOrcamento
            // 
            dgvProdutoOrcamento.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProdutoOrcamento.Location = new Point(116, 247);
            dgvProdutoOrcamento.Margin = new Padding(4, 3, 4, 3);
            dgvProdutoOrcamento.Name = "dgvProdutoOrcamento";
            dgvProdutoOrcamento.Size = new Size(461, 121);
            dgvProdutoOrcamento.TabIndex = 71;
            dgvProdutoOrcamento.CellContentClick += dgvProdutoOrcamento_CellContentClick;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(23, 229);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(113, 15);
            label8.TabIndex = 70;
            label8.Text = "ProdutoOrcamento:";
            // 
            // listCliente
            // 
            listCliente.FormattingEnabled = true;
            listCliente.ItemHeight = 15;
            listCliente.Location = new Point(116, 85);
            listCliente.Name = "listCliente";
            listCliente.Size = new Size(311, 19);
            listCliente.TabIndex = 72;
            // 
            // listProduto
            // 
            listProduto.FormattingEnabled = true;
            listProduto.ItemHeight = 15;
            listProduto.Location = new Point(116, 143);
            listProduto.Name = "listProduto";
            listProduto.Size = new Size(461, 79);
            listProduto.TabIndex = 73;
            // 
            // adicionar
            // 
            adicionar.Location = new Point(581, 225);
            adicionar.Name = "adicionar";
            adicionar.Size = new Size(32, 23);
            adicionar.TabIndex = 74;
            adicionar.Text = "+";
            adicionar.UseVisualStyleBackColor = true;
            adicionar.Click += adicionar_Click;
            // 
            // remover
            // 
            remover.Location = new Point(627, 225);
            remover.Name = "remover";
            remover.Size = new Size(39, 23);
            remover.TabIndex = 76;
            remover.Text = "-";
            remover.UseVisualStyleBackColor = true;
            // 
            // FrmPDV
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(696, 454);
            Controls.Add(remover);
            Controls.Add(adicionar);
            Controls.Add(listProduto);
            Controls.Add(listCliente);
            Controls.Add(dgvProdutoOrcamento);
            Controls.Add(label8);
            Controls.Add(BtnBuscar);
            Controls.Add(button5);
            Controls.Add(BtnExcluir);
            Controls.Add(BtnAlterar);
            Controls.Add(BtnSalvar);
            Controls.Add(BtnNovo);
            Controls.Add(textBox7);
            Controls.Add(label7);
            Controls.Add(textBox6);
            Controls.Add(textBox4);
            Controls.Add(textBox1);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            Margin = new Padding(4, 3, 4, 3);
            Name = "FrmPDV";
            Text = "PDV";
            Load += PDV_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProdutoOrcamento).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.TextBox textBox6;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.TextBox textBox7;
        private System.Windows.Forms.Label label7;
        private Button BtnBuscar;
        private Button button5;
        private Button BtnExcluir;
        private Button BtnAlterar;
        private Button BtnSalvar;
        private Button BtnNovo;
        private DataGridView dgvProdutoOrcamento;
        private Label label8;
        private ListBox listCliente;
        private ListBox listProduto;
        private Button adicionar;
        private Button remover;
    }
}