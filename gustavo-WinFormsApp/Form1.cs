namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double peso = double.Parse(txtPeso.Text);
            double altura = double.Parse(txtAltura.Text);
            double imc = peso / (altura * altura);
            lblResultado.Text = $"Seu IMC é: {imc}";
            if (imc < 18.5)
            {
                lblSituacao.Text = "\nClassificação: Abaixo do peso";
            }
            else if (imc >= 18.5 && imc < 24.9)
            {
                lblSituacao.Text = "\nClassificação: Peso normal";
            }
            else if (imc >= 25 && imc < 29.9)
            {
                lblSituacao.Text = "\nClassificação: Sobrepeso";
            }
            else if (imc >= 30 && imc < 34.9)
            {
                lblSituacao.Text = "\nClassificação: Obesidade grau I";
            }
            else if (imc >= 35 && imc < 39.9)
            {
                lblSituacao.Text = "\nClassificação: Obesidade grau II";
            }
            else
            {
                lblSituacao.Text = "\nClassificação: Obesidade grau III";
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtPeso_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAltura_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
