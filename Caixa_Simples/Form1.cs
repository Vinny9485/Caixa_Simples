using System.Globalization;

namespace Caixa_Simples
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                var cultura = new CultureInfo("pt-BR");

                decimal valorProduto = decimal.Parse(txtValorProduto.Text, cultura);
                int quantidade = int.Parse(txtQuantidade.Text, cultura);
                decimal valorPago = decimal.Parse(txtValorPago.Text, cultura);

                decimal total = valorProduto * quantidade;
                decimal troco = valorPago - total;

                txtTotal.Text = $"R$ {total}";
                txtTroco.Text = troco >= 0
                    ? $"R$ {troco}"
                    : $"Valor insuficiente para o pagamento.";
            }
            catch
            {
                MessageBox.Show("Por favor, insira valores válidos nos campos.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnNovaVenda_Click(object sender, EventArgs e)
        {
            txtValorPago.Clear();
            txtValorProduto.Clear();
            txtQuantidade.Clear();
            txtTotal.Clear();
            txtTroco.Clear();
            txtValorProduto.Focus();
        }
    }
}
