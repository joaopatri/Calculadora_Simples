namespace Calculadora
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
			this.grpAritmetica = new System.Windows.Forms.GroupBox();
			this.rdbSomar = new System.Windows.Forms.RadioButton();
			this.rdbSubtrair = new System.Windows.Forms.RadioButton();
			this.rdbMultiplicar = new System.Windows.Forms.RadioButton();
			this.rdbDividir = new System.Windows.Forms.RadioButton();
			this.btnLimpar = new System.Windows.Forms.Button();
			this.btnCalcular = new System.Windows.Forms.Button();
			this.lblX = new System.Windows.Forms.Label();
			this.lblY = new System.Windows.Forms.Label();
			this.lblTotal = new System.Windows.Forms.Label();
			this.txtX = new System.Windows.Forms.TextBox();
			this.txtY = new System.Windows.Forms.TextBox();
			this.txtTotal = new System.Windows.Forms.TextBox();
			this.btnFechar = new System.Windows.Forms.Button();
			this.grpAritmetica.SuspendLayout();
			this.SuspendLayout();
			// 
			// grpAritmetica
			// 
			this.grpAritmetica.BackColor = System.Drawing.Color.Transparent;
			this.grpAritmetica.Controls.Add(this.rdbDividir);
			this.grpAritmetica.Controls.Add(this.rdbMultiplicar);
			this.grpAritmetica.Controls.Add(this.rdbSubtrair);
			this.grpAritmetica.Controls.Add(this.rdbSomar);
			this.grpAritmetica.ForeColor = System.Drawing.Color.Red;
			this.grpAritmetica.Location = new System.Drawing.Point(218, 150);
			this.grpAritmetica.Name = "grpAritmetica";
			this.grpAritmetica.Size = new System.Drawing.Size(200, 108);
			this.grpAritmetica.TabIndex = 0;
			this.grpAritmetica.TabStop = false;
			this.grpAritmetica.Text = "Operações";
			this.grpAritmetica.Enter += new System.EventHandler(this.groupBox1_Enter);
			// 
			// rdbSomar
			// 
			this.rdbSomar.AutoSize = true;
			this.rdbSomar.BackColor = System.Drawing.Color.Transparent;
			this.rdbSomar.Location = new System.Drawing.Point(20, 20);
			this.rdbSomar.Name = "rdbSomar";
			this.rdbSomar.Size = new System.Drawing.Size(55, 17);
			this.rdbSomar.TabIndex = 0;
			this.rdbSomar.TabStop = true;
			this.rdbSomar.Text = "Somar";
			this.rdbSomar.UseVisualStyleBackColor = false;
			this.rdbSomar.CheckedChanged += new System.EventHandler(this.rdbSomar_CheckedChanged);
			// 
			// rdbSubtrair
			// 
			this.rdbSubtrair.AutoSize = true;
			this.rdbSubtrair.BackColor = System.Drawing.Color.Transparent;
			this.rdbSubtrair.Location = new System.Drawing.Point(115, 20);
			this.rdbSubtrair.Name = "rdbSubtrair";
			this.rdbSubtrair.Size = new System.Drawing.Size(61, 17);
			this.rdbSubtrair.TabIndex = 1;
			this.rdbSubtrair.TabStop = true;
			this.rdbSubtrair.Text = "Subtrair";
			this.rdbSubtrair.UseVisualStyleBackColor = false;
			// 
			// rdbMultiplicar
			// 
			this.rdbMultiplicar.AutoSize = true;
			this.rdbMultiplicar.BackColor = System.Drawing.Color.Transparent;
			this.rdbMultiplicar.Location = new System.Drawing.Point(20, 67);
			this.rdbMultiplicar.Name = "rdbMultiplicar";
			this.rdbMultiplicar.Size = new System.Drawing.Size(72, 17);
			this.rdbMultiplicar.TabIndex = 2;
			this.rdbMultiplicar.TabStop = true;
			this.rdbMultiplicar.Text = "Multiplicar";
			this.rdbMultiplicar.UseVisualStyleBackColor = false;
			// 
			// rdbDividir
			// 
			this.rdbDividir.AutoSize = true;
			this.rdbDividir.BackColor = System.Drawing.Color.Transparent;
			this.rdbDividir.Location = new System.Drawing.Point(115, 67);
			this.rdbDividir.Name = "rdbDividir";
			this.rdbDividir.Size = new System.Drawing.Size(54, 17);
			this.rdbDividir.TabIndex = 3;
			this.rdbDividir.TabStop = true;
			this.rdbDividir.Text = "Dividir";
			this.rdbDividir.UseVisualStyleBackColor = false;
			// 
			// btnLimpar
			// 
			this.btnLimpar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
			this.btnLimpar.Location = new System.Drawing.Point(218, 282);
			this.btnLimpar.Name = "btnLimpar";
			this.btnLimpar.Size = new System.Drawing.Size(75, 23);
			this.btnLimpar.TabIndex = 1;
			this.btnLimpar.Text = "Limpar";
			this.btnLimpar.UseVisualStyleBackColor = false;
			this.btnLimpar.Click += new System.EventHandler(this.btnLimpar_Click);
			// 
			// btnCalcular
			// 
			this.btnCalcular.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
			this.btnCalcular.Location = new System.Drawing.Point(343, 282);
			this.btnCalcular.Name = "btnCalcular";
			this.btnCalcular.Size = new System.Drawing.Size(75, 23);
			this.btnCalcular.TabIndex = 2;
			this.btnCalcular.Text = "Calcular";
			this.btnCalcular.UseVisualStyleBackColor = false;
			this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
			// 
			// lblX
			// 
			this.lblX.AutoSize = true;
			this.lblX.BackColor = System.Drawing.Color.IndianRed;
			this.lblX.Location = new System.Drawing.Point(215, 38);
			this.lblX.Name = "lblX";
			this.lblX.Size = new System.Drawing.Size(14, 13);
			this.lblX.TabIndex = 3;
			this.lblX.Text = "X";
			// 
			// lblY
			// 
			this.lblY.AutoSize = true;
			this.lblY.BackColor = System.Drawing.Color.IndianRed;
			this.lblY.Location = new System.Drawing.Point(215, 73);
			this.lblY.Name = "lblY";
			this.lblY.Size = new System.Drawing.Size(14, 13);
			this.lblY.TabIndex = 4;
			this.lblY.Text = "Y";
			this.lblY.Click += new System.EventHandler(this.label2_Click);
			// 
			// lblTotal
			// 
			this.lblTotal.AutoSize = true;
			this.lblTotal.BackColor = System.Drawing.Color.IndianRed;
			this.lblTotal.Location = new System.Drawing.Point(215, 109);
			this.lblTotal.Name = "lblTotal";
			this.lblTotal.Size = new System.Drawing.Size(31, 13);
			this.lblTotal.TabIndex = 5;
			this.lblTotal.Text = "Total";
			// 
			// txtX
			// 
			this.txtX.BackColor = System.Drawing.Color.Black;
			this.txtX.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.txtX.ForeColor = System.Drawing.Color.White;
			this.txtX.Location = new System.Drawing.Point(256, 38);
			this.txtX.Name = "txtX";
			this.txtX.Size = new System.Drawing.Size(100, 13);
			this.txtX.TabIndex = 6;
			// 
			// txtY
			// 
			this.txtY.BackColor = System.Drawing.Color.Black;
			this.txtY.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.txtY.ForeColor = System.Drawing.Color.White;
			this.txtY.Location = new System.Drawing.Point(257, 73);
			this.txtY.Name = "txtY";
			this.txtY.Size = new System.Drawing.Size(100, 13);
			this.txtY.TabIndex = 7;
			// 
			// txtTotal
			// 
			this.txtTotal.BackColor = System.Drawing.Color.Black;
			this.txtTotal.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.txtTotal.ForeColor = System.Drawing.Color.White;
			this.txtTotal.Location = new System.Drawing.Point(257, 109);
			this.txtTotal.Name = "txtTotal";
			this.txtTotal.ReadOnly = true;
			this.txtTotal.Size = new System.Drawing.Size(100, 13);
			this.txtTotal.TabIndex = 8;
			// 
			// btnFechar
			// 
			this.btnFechar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
			this.btnFechar.Location = new System.Drawing.Point(281, 311);
			this.btnFechar.Name = "btnFechar";
			this.btnFechar.Size = new System.Drawing.Size(75, 23);
			this.btnFechar.TabIndex = 9;
			this.btnFechar.Text = "Fechar";
			this.btnFechar.UseVisualStyleBackColor = false;
			this.btnFechar.Click += new System.EventHandler(this.btnFechar_Click);
			// 
			// Form1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.Black;
			this.ClientSize = new System.Drawing.Size(658, 450);
			this.Controls.Add(this.btnFechar);
			this.Controls.Add(this.txtTotal);
			this.Controls.Add(this.txtY);
			this.Controls.Add(this.txtX);
			this.Controls.Add(this.lblTotal);
			this.Controls.Add(this.lblY);
			this.Controls.Add(this.lblX);
			this.Controls.Add(this.btnCalcular);
			this.Controls.Add(this.btnLimpar);
			this.Controls.Add(this.grpAritmetica);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "Form1";
			this.Text = "Calculadora";
			this.Load += new System.EventHandler(this.Form1_Load);
			this.grpAritmetica.ResumeLayout(false);
			this.grpAritmetica.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpAritmetica;
        private System.Windows.Forms.RadioButton rdbDividir;
        private System.Windows.Forms.RadioButton rdbMultiplicar;
        private System.Windows.Forms.RadioButton rdbSubtrair;
        private System.Windows.Forms.RadioButton rdbSomar;
        private System.Windows.Forms.Button btnLimpar;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Label lblX;
        private System.Windows.Forms.Label lblY;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.TextBox txtX;
        private System.Windows.Forms.TextBox txtY;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.Button btnFechar;
    }
}

