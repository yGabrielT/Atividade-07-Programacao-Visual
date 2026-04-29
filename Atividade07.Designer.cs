namespace Atividade_07
{
    partial class Atividade07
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
			this.btnExe01 = new System.Windows.Forms.Button();
			this.btnExe02 = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// btnExe01
			// 
			this.btnExe01.Font = new System.Drawing.Font("Arial", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnExe01.Location = new System.Drawing.Point(96, 159);
			this.btnExe01.Name = "btnExe01";
			this.btnExe01.Size = new System.Drawing.Size(231, 123);
			this.btnExe01.TabIndex = 0;
			this.btnExe01.Text = "Exercício 01";
			this.btnExe01.UseVisualStyleBackColor = true;
			this.btnExe01.Click += new System.EventHandler(this.btnExe01_Click);
			// 
			// btnExe02
			// 
			this.btnExe02.Font = new System.Drawing.Font("Arial", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnExe02.Location = new System.Drawing.Point(371, 159);
			this.btnExe02.Name = "btnExe02";
			this.btnExe02.Size = new System.Drawing.Size(231, 123);
			this.btnExe02.TabIndex = 0;
			this.btnExe02.Text = "Exercício 02";
			this.btnExe02.UseVisualStyleBackColor = true;
			this.btnExe02.Click += new System.EventHandler(this.btnExe02_Click);
			// 
			// Atividade07
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(700, 450);
			this.Controls.Add(this.btnExe02);
			this.Controls.Add(this.btnExe01);
			this.Name = "Atividade07";
			this.Text = "Atividade 07";
			this.Load += new System.EventHandler(this.Form1_Load);
			this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnExe01;
        private System.Windows.Forms.Button btnExe02;
    }
}

