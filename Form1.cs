namespace Excecao
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        

        private void btnDividir_Click_1(object sender, EventArgs e)
        {
            lstLog.Items.Clear();

            try
            {
                lstLog.Items.Add("Entrou no bloco TRY...");

                int numero1 = Convert.ToInt32(txtNumero1.Text);
                int numero2 = Convert.ToInt32(txtNumero2.Text);

                int resultado = numero1 / numero2;

                lblResultado.Text = "Resultado: " + resultado;
                lstLog.Items.Add("Divisão realizada com sucesso!");
            }
            catch (DivideByZeroException)
            {
                lstLog.Items.Add("Entrou no bloco CATCH...");
                lstLog.Items.Add("Erro: Não é possível dividir por zero!");
                lblResultado.Text = "Erro: divisão por zero!";
            }
            catch (FormatException)
            {
                lstLog.Items.Add("Entrou no bloco CATCH...");
                lstLog.Items.Add("Erro: Digite apenas números válidos!");
                lblResultado.Text = "Erro: formato inválido!";
            }
            finally
            {
                lstLog.Items.Add("Entrou no bloco FINALLY...");
                lstLog.Items.Add("Processo finalizado.");
            }
        }
    }
}
