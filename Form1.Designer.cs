namespace Compras
{
    partial class Form1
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
            this.LTBPRODUTO = new System.Windows.Forms.ListBox();
            this.CBBPRECO = new System.Windows.Forms.ComboBox();
            this.LBL2 = new System.Windows.Forms.Label();
            this.LBL1 = new System.Windows.Forms.Label();
            this.GRBVENDA = new System.Windows.Forms.GroupBox();
            this.TXTQUANT = new System.Windows.Forms.TextBox();
            this.TXTTOTAL = new System.Windows.Forms.TextBox();
            this.TXTPRECO = new System.Windows.Forms.TextBox();
            this.LBLPRECO = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.LBL3 = new System.Windows.Forms.Label();
            this.TXTPRODUTO = new System.Windows.Forms.TextBox();
            this.BTNCALCULAR = new System.Windows.Forms.Button();
            this.LTBCARRINHO = new System.Windows.Forms.ListBox();
            this.BTNVISCAR = new System.Windows.Forms.Button();
            this.BTNLIMPAR = new System.Windows.Forms.Button();
            this.BTNSAIR = new System.Windows.Forms.Button();
            this.BTNENV = new System.Windows.Forms.Button();
            this.GRBVENDA.SuspendLayout();
            this.SuspendLayout();
            // 
            // LTBPRODUTO
            // 
            this.LTBPRODUTO.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LTBPRODUTO.FormattingEnabled = true;
            this.LTBPRODUTO.ItemHeight = 19;
            this.LTBPRODUTO.Items.AddRange(new object[] {
            "BOLO",
            "COXINHA",
            "COCA-COLA",
            "BOLACHA"});
            this.LTBPRODUTO.Location = new System.Drawing.Point(208, 143);
            this.LTBPRODUTO.Name = "LTBPRODUTO";
            this.LTBPRODUTO.Size = new System.Drawing.Size(123, 327);
            this.LTBPRODUTO.TabIndex = 0;
            this.LTBPRODUTO.SelectedIndexChanged += new System.EventHandler(this.LTBPRODUTO_SelectedIndexChanged);
            // 
            // CBBPRECO
            // 
            this.CBBPRECO.FormattingEnabled = true;
            this.CBBPRECO.Items.AddRange(new object[] {
            "R$ 15,59",
            "R$ 5,00",
            "R$ 9,59",
            "R$ 4,59"});
            this.CBBPRECO.Location = new System.Drawing.Point(375, 143);
            this.CBBPRECO.Name = "CBBPRECO";
            this.CBBPRECO.Size = new System.Drawing.Size(121, 21);
            this.CBBPRECO.TabIndex = 1;
            this.CBBPRECO.SelectedIndexChanged += new System.EventHandler(this.CBBPRECO_SelectedIndexChanged);
            // 
            // LBL2
            // 
            this.LBL2.AutoSize = true;
            this.LBL2.Location = new System.Drawing.Point(378, 112);
            this.LBL2.Name = "LBL2";
            this.LBL2.Size = new System.Drawing.Size(118, 13);
            this.LBL2.TabIndex = 2;
            this.LBL2.Text = "SELECIONE O PREÇO";
            // 
            // LBL1
            // 
            this.LBL1.AutoSize = true;
            this.LBL1.Location = new System.Drawing.Point(205, 112);
            this.LBL1.Name = "LBL1";
            this.LBL1.Size = new System.Drawing.Size(135, 13);
            this.LBL1.TabIndex = 3;
            this.LBL1.Text = "SELECIONE O PRODUTO";
            // 
            // GRBVENDA
            // 
            this.GRBVENDA.Controls.Add(this.BTNENV);
            this.GRBVENDA.Controls.Add(this.BTNLIMPAR);
            this.GRBVENDA.Controls.Add(this.BTNCALCULAR);
            this.GRBVENDA.Controls.Add(this.TXTQUANT);
            this.GRBVENDA.Controls.Add(this.TXTTOTAL);
            this.GRBVENDA.Controls.Add(this.TXTPRECO);
            this.GRBVENDA.Controls.Add(this.LBLPRECO);
            this.GRBVENDA.Controls.Add(this.label2);
            this.GRBVENDA.Controls.Add(this.label1);
            this.GRBVENDA.Controls.Add(this.LBL3);
            this.GRBVENDA.Controls.Add(this.TXTPRODUTO);
            this.GRBVENDA.Location = new System.Drawing.Point(529, 133);
            this.GRBVENDA.Name = "GRBVENDA";
            this.GRBVENDA.Size = new System.Drawing.Size(277, 349);
            this.GRBVENDA.TabIndex = 4;
            this.GRBVENDA.TabStop = false;
            this.GRBVENDA.Text = "groupBox1";
            // 
            // TXTQUANT
            // 
            this.TXTQUANT.Location = new System.Drawing.Point(148, 111);
            this.TXTQUANT.Name = "TXTQUANT";
            this.TXTQUANT.Size = new System.Drawing.Size(100, 20);
            this.TXTQUANT.TabIndex = 11;
            this.TXTQUANT.Text = "0";
            // 
            // TXTTOTAL
            // 
            this.TXTTOTAL.Enabled = false;
            this.TXTTOTAL.Location = new System.Drawing.Point(148, 157);
            this.TXTTOTAL.Name = "TXTTOTAL";
            this.TXTTOTAL.Size = new System.Drawing.Size(100, 20);
            this.TXTTOTAL.TabIndex = 10;
            // 
            // TXTPRECO
            // 
            this.TXTPRECO.Enabled = false;
            this.TXTPRECO.Location = new System.Drawing.Point(148, 63);
            this.TXTPRECO.Name = "TXTPRECO";
            this.TXTPRECO.Size = new System.Drawing.Size(100, 20);
            this.TXTPRECO.TabIndex = 9;
            this.TXTPRECO.Text = "0";
            // 
            // LBLPRECO
            // 
            this.LBLPRECO.AutoSize = true;
            this.LBLPRECO.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLPRECO.Location = new System.Drawing.Point(6, 66);
            this.LBLPRECO.Name = "LBLPRECO";
            this.LBLPRECO.Size = new System.Drawing.Size(49, 17);
            this.LBLPRECO.TabIndex = 8;
            this.LBLPRECO.Text = "PREÇO";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(6, 160);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 17);
            this.label2.TabIndex = 7;
            this.label2.Text = "TOTAL";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(6, 111);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(94, 17);
            this.label1.TabIndex = 7;
            this.label1.Text = "QUANTIDADE";
            // 
            // LBL3
            // 
            this.LBL3.AutoSize = true;
            this.LBL3.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBL3.Location = new System.Drawing.Point(6, 22);
            this.LBL3.Name = "LBL3";
            this.LBL3.Size = new System.Drawing.Size(71, 17);
            this.LBL3.TabIndex = 5;
            this.LBL3.Text = "PRODUTO";
            // 
            // TXTPRODUTO
            // 
            this.TXTPRODUTO.Enabled = false;
            this.TXTPRODUTO.Location = new System.Drawing.Point(148, 19);
            this.TXTPRODUTO.Name = "TXTPRODUTO";
            this.TXTPRODUTO.Size = new System.Drawing.Size(100, 20);
            this.TXTPRODUTO.TabIndex = 6;
            // 
            // BTNCALCULAR
            // 
            this.BTNCALCULAR.BackColor = System.Drawing.Color.MediumSpringGreen;
            this.BTNCALCULAR.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNCALCULAR.Location = new System.Drawing.Point(9, 212);
            this.BTNCALCULAR.Name = "BTNCALCULAR";
            this.BTNCALCULAR.Size = new System.Drawing.Size(91, 30);
            this.BTNCALCULAR.TabIndex = 5;
            this.BTNCALCULAR.Text = "CALCULAR";
            this.BTNCALCULAR.UseVisualStyleBackColor = false;
            this.BTNCALCULAR.Click += new System.EventHandler(this.BTNCALCULAR_Click);
            // 
            // LTBCARRINHO
            // 
            this.LTBCARRINHO.FormattingEnabled = true;
            this.LTBCARRINHO.Location = new System.Drawing.Point(839, 172);
            this.LTBCARRINHO.Name = "LTBCARRINHO";
            this.LTBCARRINHO.Size = new System.Drawing.Size(213, 342);
            this.LTBCARRINHO.TabIndex = 5;
            // 
            // BTNVISCAR
            // 
            this.BTNVISCAR.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNVISCAR.Location = new System.Drawing.Point(895, 141);
            this.BTNVISCAR.Name = "BTNVISCAR";
            this.BTNVISCAR.Size = new System.Drawing.Size(89, 25);
            this.BTNVISCAR.TabIndex = 6;
            this.BTNVISCAR.Text = "CARRINHO";
            this.BTNVISCAR.UseVisualStyleBackColor = true;
            this.BTNVISCAR.Click += new System.EventHandler(this.BTNVISCAR_Click);
            // 
            // BTNLIMPAR
            // 
            this.BTNLIMPAR.BackColor = System.Drawing.Color.Salmon;
            this.BTNLIMPAR.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNLIMPAR.Location = new System.Drawing.Point(9, 248);
            this.BTNLIMPAR.Name = "BTNLIMPAR";
            this.BTNLIMPAR.Size = new System.Drawing.Size(91, 42);
            this.BTNLIMPAR.TabIndex = 7;
            this.BTNLIMPAR.Text = "LIMPAR ITENS";
            this.BTNLIMPAR.UseVisualStyleBackColor = false;
            this.BTNLIMPAR.Click += new System.EventHandler(this.BTNLIMPAR_Click);
            // 
            // BTNSAIR
            // 
            this.BTNSAIR.BackColor = System.Drawing.Color.IndianRed;
            this.BTNSAIR.Font = new System.Drawing.Font("Microsoft YaHei UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNSAIR.Location = new System.Drawing.Point(208, 511);
            this.BTNSAIR.Name = "BTNSAIR";
            this.BTNSAIR.Size = new System.Drawing.Size(123, 47);
            this.BTNSAIR.TabIndex = 12;
            this.BTNSAIR.Text = "SAIR";
            this.BTNSAIR.UseVisualStyleBackColor = false;
            this.BTNSAIR.Click += new System.EventHandler(this.BTNSAIR_Click);
            // 
            // BTNENV
            // 
            this.BTNENV.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.BTNENV.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNENV.Location = new System.Drawing.Point(9, 296);
            this.BTNENV.Name = "BTNENV";
            this.BTNENV.Size = new System.Drawing.Size(91, 41);
            this.BTNENV.TabIndex = 13;
            this.BTNENV.Text = "COLOCAR NO CARRINHO";
            this.BTNENV.UseVisualStyleBackColor = false;
            this.BTNENV.Click += new System.EventHandler(this.BTNENV_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1480, 847);
            this.Controls.Add(this.BTNSAIR);
            this.Controls.Add(this.BTNVISCAR);
            this.Controls.Add(this.LTBCARRINHO);
            this.Controls.Add(this.GRBVENDA);
            this.Controls.Add(this.LBL1);
            this.Controls.Add(this.LBL2);
            this.Controls.Add(this.CBBPRECO);
            this.Controls.Add(this.LTBPRODUTO);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.GRBVENDA.ResumeLayout(false);
            this.GRBVENDA.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox LTBPRODUTO;
        private System.Windows.Forms.ComboBox CBBPRECO;
        private System.Windows.Forms.Label LBL2;
        private System.Windows.Forms.Label LBL1;
        private System.Windows.Forms.GroupBox GRBVENDA;
        private System.Windows.Forms.Label LBL3;
        private System.Windows.Forms.Label LBLPRECO;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TXTPRODUTO;
        private System.Windows.Forms.TextBox TXTQUANT;
        private System.Windows.Forms.TextBox TXTTOTAL;
        private System.Windows.Forms.TextBox TXTPRECO;
        private System.Windows.Forms.Button BTNCALCULAR;
        private System.Windows.Forms.ListBox LTBCARRINHO;
        private System.Windows.Forms.Button BTNVISCAR;
        private System.Windows.Forms.Button BTNLIMPAR;
        private System.Windows.Forms.Button BTNSAIR;
        private System.Windows.Forms.Button BTNENV;
    }
}

