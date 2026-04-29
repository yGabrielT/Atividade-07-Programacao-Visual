using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Atividade_07
{
    public partial class Exe1 : Form
    {
        public Exe1()
        {
            InitializeComponent();
        }

        private void lblSomaTotal_Click(object sender, EventArgs e)
        {

        }

        private void btnProcessar_Click(object sender, EventArgs e)
        {
			double[] notas = new double[5];

			// Ler dados dos textboxes
			notas[0] = double.Parse(nmrNota1.Text);
			notas[1] = double.Parse(nmrNota2.Text);
			notas[2] = double.Parse(nmrNota3.Text);
			notas[3] = double.Parse(nmrNota4.Text);
			notas[4] = double.Parse(nmrNota5.Text);

			// Calcular soma e encontrar maior/menor
			double soma = 0;
			double maior = notas[0];
			double menor = notas[0];

			foreach (double nota in notas)
			{
				soma += nota;
				if (nota > maior) maior = nota;
				if (nota < menor) menor = nota;
			}

			double media = soma / notas.Length;

			// Exibir resultados
			lblSomaResult.Text = $"{soma:F2}";
			lblMediaResult.Text = $"{media:F2}";
			lblMaiorNotaResult.Text = $"{maior:F2}";
			lblMenorNotaResult.Text = $"{menor:F2}";
		}
    }
}
