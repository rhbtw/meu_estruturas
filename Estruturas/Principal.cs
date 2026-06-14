namespace Estruturas
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void btnTestar_Click(object sender, EventArgs e)
        {
            string usuario = "admin";
            string senha = "Tente123@";

            if (usuario == txtUsuario.Text & senha == txtSenha.Text)
            {
                frmCadastro cadastro = new frmCadastro();
                cadastro.FormBorderStyle = FormBorderStyle.None;
                cadastro.Bounds = Screen.PrimaryScreen.Bounds;
                cadastro.TopMost = true;
                cadastro.ShowDialog();
            }
            else
            {
                MessageBox.Show("Usuário ou senha incorretos!!", "Verificação",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question
                );
                txtUsuario.Focus();
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtUsuario.Clear();
            txtSenha.Clear();
            txtUsuario.Focus();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnWhile_Click(object sender, EventArgs e)
        {
            int cont = 5;
            lsbMostra.Items.Clear();
            double fatorial = 1;

            while (cont <= 5 & cont >= 1)
            {
                fatorial *= cont;
                cont--;
                lsbMostra.Items.Add(fatorial.ToString());
            }

        }

        private void btnQuadrado_Click(object sender, EventArgs e)
        {
            lsbMostra.Items.Clear();

            for (int i = 1; i <= 100; i++)
            {
                lsbMostra.Items.Add($"O quadrado de {i} é {i * i}");
            }
        }

        private void btnTabuada_Click(object sender, EventArgs e)
        {
            int numero = 7; // Aqui você pode fixar um número ou pegar de um TextBox depois
            lsbMostra.Items.Clear();

            lsbMostra.Items.Add($"--- TABUADA DO {numero} ---");

            for (int i = 1; i <= 10; i++)
            {
                lsbMostra.Items.Add($"{numero} x {i} = {numero * i}");
            }
        }

        private void btnForEach_Click(object sender, EventArgs e)
        {
            // Array ou vetor é uma estrutura de dados que armazena
            // valores que podem ser acessados por uma posição
            // frutas[0] = "Maça", frutas[1] = "Mamão",.....
            string[] frutas = ["Maça", "Mamão", "Abacaxi", "Limão"];

            lsbMostra.Items.Clear();
            // lsbMostra.Items.Add(frutas[0]);
            // lsbMostra.Items.Add(frutas[1]);

            foreach (string coisas in frutas)
            {
                lsbMostra.Items.Add(coisas);
            }
        }

        private void btnBreak_Click(object sender, EventArgs e)
        {
            int cont = 5;
            lsbMostra.Items.Clear();
            double fatorial = 1;

            while (cont <= 5 & cont >= 1)
            {
                fatorial *= cont;
                cont--;
                if (cont == 2)
                {
                    break;
                }
                lsbMostra.Items.Add(fatorial.ToString());
            }
        }

        private void btnContinue_Click(object sender, EventArgs e)
        {
            int cont = 5;
            lsbMostra.Items.Clear();
            double fatorial = 1;

            while (cont <= 5 & cont >= 1)
            {
                fatorial *= cont;
                cont--;

                if (cont == 2)
                {
                    continue;
                }
                lsbMostra.Items.Add(fatorial.ToString());
            }
        }
    }
}
