namespace Caixa_Simples
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblValorProduto = new Label();
            txtValorProduto = new TextBox();
            lblQuantidade = new Label();
            lblValorPago = new Label();
            txtQuantidade = new TextBox();
            txtValorPago = new TextBox();
            btnCalcular = new Button();
            lblTotal = new Label();
            lblTroco = new Label();
            txtTotal = new TextBox();
            txtTroco = new TextBox();
            btnNovaVenda = new Button();
            SuspendLayout();
            // 
            // lblValorProduto
            // 
            lblValorProduto.AutoSize = true;
            lblValorProduto.BackColor = Color.Transparent;
            lblValorProduto.Location = new Point(87, 43);
            lblValorProduto.Name = "lblValorProduto";
            lblValorProduto.Size = new Size(99, 15);
            lblValorProduto.TabIndex = 0;
            lblValorProduto.Text = "Valor do Produto:";
            // 
            // txtValorProduto
            // 
            txtValorProduto.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtValorProduto.Location = new Point(189, 35);
            txtValorProduto.Name = "txtValorProduto";
            txtValorProduto.Size = new Size(100, 29);
            txtValorProduto.TabIndex = 1;
            // 
            // lblQuantidade
            // 
            lblQuantidade.AutoSize = true;
            lblQuantidade.BackColor = Color.Transparent;
            lblQuantidade.Location = new Point(84, 80);
            lblQuantidade.Name = "lblQuantidade";
            lblQuantidade.Size = new Size(72, 15);
            lblQuantidade.TabIndex = 2;
            lblQuantidade.Text = "Quantidade:";
            // 
            // lblValorPago
            // 
            lblValorPago.AutoSize = true;
            lblValorPago.BackColor = Color.Transparent;
            lblValorPago.Location = new Point(87, 121);
            lblValorPago.Name = "lblValorPago";
            lblValorPago.Size = new Size(66, 15);
            lblValorPago.TabIndex = 3;
            lblValorPago.Text = "Valor Pago:";
            // 
            // txtQuantidade
            // 
            txtQuantidade.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtQuantidade.Location = new Point(162, 72);
            txtQuantidade.Name = "txtQuantidade";
            txtQuantidade.Size = new Size(100, 29);
            txtQuantidade.TabIndex = 4;
            // 
            // txtValorPago
            // 
            txtValorPago.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtValorPago.Location = new Point(156, 113);
            txtValorPago.Name = "txtValorPago";
            txtValorPago.Size = new Size(100, 29);
            txtValorPago.TabIndex = 5;
            // 
            // btnCalcular
            // 
            btnCalcular.BackColor = Color.Transparent;
            btnCalcular.FlatStyle = FlatStyle.Flat;
            btnCalcular.Location = new Point(87, 158);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(75, 50);
            btnCalcular.TabIndex = 6;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = false;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.BackColor = Color.Transparent;
            lblTotal.Location = new Point(168, 158);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(36, 15);
            lblTotal.TabIndex = 7;
            lblTotal.Text = "Total:";
            // 
            // lblTroco
            // 
            lblTroco.AutoSize = true;
            lblTroco.BackColor = Color.Transparent;
            lblTroco.Location = new Point(168, 193);
            lblTroco.Name = "lblTroco";
            lblTroco.Size = new Size(40, 15);
            lblTroco.TabIndex = 8;
            lblTroco.Text = "Troco:";
            // 
            // txtTotal
            // 
            txtTotal.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTotal.Location = new Point(207, 150);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(100, 29);
            txtTotal.TabIndex = 9;
            // 
            // txtTroco
            // 
            txtTroco.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTroco.Location = new Point(211, 185);
            txtTroco.Name = "txtTroco";
            txtTroco.Size = new Size(100, 29);
            txtTroco.TabIndex = 10;
            // 
            // btnNovaVenda
            // 
            btnNovaVenda.BackColor = Color.Transparent;
            btnNovaVenda.FlatStyle = FlatStyle.Flat;
            btnNovaVenda.ForeColor = Color.Black;
            btnNovaVenda.Location = new Point(87, 233);
            btnNovaVenda.Name = "btnNovaVenda";
            btnNovaVenda.Size = new Size(75, 50);
            btnNovaVenda.TabIndex = 11;
            btnNovaVenda.Text = "Nova Venda";
            btnNovaVenda.UseVisualStyleBackColor = false;
            btnNovaVenda.Click += btnNovaVenda_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Azure;
            ClientSize = new Size(371, 450);
            Controls.Add(btnNovaVenda);
            Controls.Add(txtTroco);
            Controls.Add(txtTotal);
            Controls.Add(lblTroco);
            Controls.Add(lblTotal);
            Controls.Add(btnCalcular);
            Controls.Add(txtValorPago);
            Controls.Add(txtQuantidade);
            Controls.Add(lblValorPago);
            Controls.Add(lblQuantidade);
            Controls.Add(txtValorProduto);
            Controls.Add(lblValorProduto);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblValorProduto;
        private TextBox txtValorProduto;
        private Label lblQuantidade;
        private Label lblValorPago;
        private TextBox txtQuantidade;
        private TextBox txtValorPago;
        private Button btnCalcular;
        private Label lblTotal;
        private Label lblTroco;
        private TextBox txtTotal;
        private TextBox txtTroco;
        private Button btnNovaVenda;
    }
}
