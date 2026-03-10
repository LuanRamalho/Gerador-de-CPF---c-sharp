using System;
using System.Windows.Forms;
using System.Drawing;

namespace GeradorCPF
{
    public partial class Form1 : Form
    {
        private Button btnGerar;
        private TextBox txtCpf;
        private Label lblTitulo;

        public Form1()
        {
            ConfigurarInterface();
        }

        private void ConfigurarInterface()
        {
            // Configurações da Janela
            this.Text = "Gerador de CPF Profissional";
            this.Size = new Size(350, 250);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            lblTitulo = new Label() { Text = "Gerador de CPF", Top = 20, Left = 50, Width = 250, Font = new Font("Arial", 16, FontStyle.Bold) };
            
            txtCpf = new TextBox() { 
                Top = 70, Left = 50, Width = 230, 
                Font = new Font("Segoe UI", 14), 
                TextAlign = HorizontalAlignment.Center,
                ReadOnly = true 
            };

            btnGerar = new Button() { 
                Text = "Gerar Novo CPF", 
                Top = 120, Left = 50, Width = 230, Height = 45,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            btnGerar.Click += (s, e) => txtCpf.Text = GerarNovoCpf();

            this.Controls.Add(lblTitulo);
            this.Controls.Add(txtCpf);
            this.Controls.Add(btnGerar);
        }

        private string GerarNovoCpf()
        {
            Random random = new Random();
            int[] multiplicador1 = new int[9] { 10, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] multiplicador2 = new int[10] { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };

            string semente = "";
            for (int i = 0; i < 9; i++)
                semente += random.Next(0, 10).ToString();

            // Cálculo do Primeiro Dígito
            int soma = 0;
            for (int i = 0; i < 9; i++)
                soma += int.Parse(semente[i].ToString()) * multiplicador1[i];

            int resto = soma % 11;
            int d1 = resto < 2 ? 0 : 11 - resto;

            semente += d1.ToString();

            // Cálculo do Segundo Dígito
            soma = 0;
            for (int i = 0; i < 10; i++)
                soma += int.Parse(semente[i].ToString()) * multiplicador2[i];

            resto = soma % 11;
            int d2 = resto < 2 ? 0 : 11 - resto;

            semente += d2.ToString();

            // Formatação 000.000.000-00
            return long.Parse(semente).ToString(@"000\.000\.000\-00");
        }
    }
}