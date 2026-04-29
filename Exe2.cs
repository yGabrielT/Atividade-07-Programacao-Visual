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
    public partial class Exe2 : Form
    {
        public Exe2()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
			// Matriz 4x4: 4 alunos x 4 notas
			double[,] notas =
			{
				{ double.Parse(nmrAluno1Nota1.Text), double.Parse(nmrAluno1Nota2.Text), double.Parse(nmrAluno1Nota3.Text), double.Parse(nmrAluno1Nota4.Text) },
				{ double.Parse(nmrAluno2Nota1.Text), double.Parse(nmrAluno2Nota2.Text), double.Parse(nmrAluno2Nota3.Text), double.Parse(nmrAluno2Nota4.Text) },
				{ double.Parse(nmrAluno3Nota1.Text), double.Parse(nmrAluno3Nota2.Text), double.Parse(nmrAluno3Nota3.Text), double.Parse(nmrAluno3Nota4.Text) },
				{ double.Parse(nmrAluno4Nota1.Text), double.Parse(nmrAluno4Nota2.Text), double.Parse(nmrAluno4Nota3.Text), double.Parse(nmrAluno4Nota4.Text) }
			};

			lstResultados.Items.Clear();

			// Calcular média de cada aluno
			string[] alunos = { "Aluno 1", "Aluno 2", "Aluno 3", "Aluno 4" };
			double maiorMedia = 0;
			int alunoMelhor = 0;

			for (int i = 0; i < 4; i++)
			{
				double somaAluno = 0;
				for (int j = 0; j < 4; j++)
				{
					somaAluno += notas[i, j];
				}
				double mediaAluno = somaAluno / 4;

				if (mediaAluno > maiorMedia)
				{
					maiorMedia = mediaAluno;
					alunoMelhor = i;
				}

				lstResultados.Items.Add($"{alunos[i]}: {mediaAluno:F2}");
			}

			lblResultado.Text = $"Melhor Aluno: {alunos[alunoMelhor]} ({maiorMedia:F2})\n" +
					  $"Consulte as notas na lista ao lado.";
		}
    }
}
