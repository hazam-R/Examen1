namespace Examen1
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
            label1 = new Label();
            tbSueldo = new TextBox();
            btnCalculo = new Button();
            label2 = new Label();
            lblISR = new Label();
            label4 = new Label();
            lblSueldo = new Label();
            label3 = new Label();
            lblExcedente = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 28);
            label1.Name = "label1";
            label1.Size = new Size(55, 20);
            label1.TabIndex = 0;
            label1.Text = "Sueldo";
            // 
            // tbSueldo
            // 
            tbSueldo.Location = new Point(242, 28);
            tbSueldo.Name = "tbSueldo";
            tbSueldo.Size = new Size(191, 27);
            tbSueldo.TabIndex = 1;
            // 
            // btnCalculo
            // 
            btnCalculo.Location = new Point(492, 28);
            btnCalculo.Name = "btnCalculo";
            btnCalculo.Size = new Size(94, 29);
            btnCalculo.TabIndex = 2;
            btnCalculo.Text = "Calculo";
            btnCalculo.UseVisualStyleBackColor = true;
            btnCalculo.Click += btnCalculo_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 114);
            label2.Name = "label2";
            label2.Size = new Size(30, 20);
            label2.TabIndex = 3;
            label2.Text = "ISR";
            // 
            // lblISR
            // 
            lblISR.AutoSize = true;
            lblISR.Font = new Font("Showcard Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblISR.Location = new Point(242, 102);
            lblISR.Name = "lblISR";
            lblISR.Size = new Size(0, 21);
            lblISR.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(17, 166);
            label4.Name = "label4";
            label4.Size = new Size(92, 20);
            label4.TabIndex = 5;
            label4.Text = "Sueldo Neto";
            // 
            // lblSueldo
            // 
            lblSueldo.AutoSize = true;
            lblSueldo.Font = new Font("Showcard Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSueldo.Location = new Point(242, 166);
            lblSueldo.Name = "lblSueldo";
            lblSueldo.Size = new Size(0, 21);
            lblSueldo.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 220);
            label3.Name = "label3";
            label3.Size = new Size(77, 20);
            label3.TabIndex = 7;
            label3.Text = "Excedente";
            // 
            // lblExcedente
            // 
            lblExcedente.AutoSize = true;
            lblExcedente.Font = new Font("Showcard Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblExcedente.Location = new Point(242, 220);
            lblExcedente.Name = "lblExcedente";
            lblExcedente.Size = new Size(0, 21);
            lblExcedente.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(614, 294);
            Controls.Add(lblExcedente);
            Controls.Add(label3);
            Controls.Add(lblSueldo);
            Controls.Add(label4);
            Controls.Add(lblISR);
            Controls.Add(label2);
            Controls.Add(btnCalculo);
            Controls.Add(tbSueldo);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Calculadora de ISR";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox tbSueldo;
        private Button btnCalculo;
        private Label label2;
        private Label lblISR;
        private Label label3;
        private Label label4;
        private Label lblSueldo;
        private Label lblExcedente;
    }
}
