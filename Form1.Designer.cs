namespace NumberGeneratorApp
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnStart = new System.Windows.Forms.Button();
            this.btnRestart = new System.Windows.Forms.Button();
            this.btnPausePrimes = new System.Windows.Forms.Button();
            this.btnResumePrimes = new System.Windows.Forms.Button();
            this.btnStopPrimes = new System.Windows.Forms.Button();
            this.btnPauseFibonacci = new System.Windows.Forms.Button();
            this.btnResumeFibonacci = new System.Windows.Forms.Button();
            this.bubtnStopFibonacci = new System.Windows.Forms.Button();
            this.txtLower = new System.Windows.Forms.TextBox();
            this.txtUpper = new System.Windows.Forms.TextBox();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.listBox2 = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(312, 209);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(79, 74);
            this.btnStart.TabIndex = 0;
            this.btnStart.Text = "Старт";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnRestart
            // 
            this.btnRestart.Location = new System.Drawing.Point(103, 27);
            this.btnRestart.Name = "btnRestart";
            this.btnRestart.Size = new System.Drawing.Size(165, 33);
            this.btnRestart.TabIndex = 1;
            this.btnRestart.Text = "Рестарт";
            this.btnRestart.UseVisualStyleBackColor = true;
            this.btnRestart.Click += new System.EventHandler(this.btnRestart_Click);
            // 
            // btnPausePrimes
            // 
            this.btnPausePrimes.Location = new System.Drawing.Point(312, 27);
            this.btnPausePrimes.Name = "btnPausePrimes";
            this.btnPausePrimes.Size = new System.Drawing.Size(149, 38);
            this.btnPausePrimes.TabIndex = 2;
            this.btnPausePrimes.Text = "Пауза простых";
            this.btnPausePrimes.UseVisualStyleBackColor = true;
            this.btnPausePrimes.Click += new System.EventHandler(this.btnPausePrimes_Click);
            // 
            // btnResumePrimes
            // 
            this.btnResumePrimes.Location = new System.Drawing.Point(523, 27);
            this.btnResumePrimes.Name = "btnResumePrimes";
            this.btnResumePrimes.Size = new System.Drawing.Size(171, 38);
            this.btnResumePrimes.TabIndex = 3;
            this.btnResumePrimes.Text = "Проодолжить простых";
            this.btnResumePrimes.UseVisualStyleBackColor = true;
            this.btnResumePrimes.Click += new System.EventHandler(this.btnResumePrimes_Click);
            // 
            // btnStopPrimes
            // 
            this.btnStopPrimes.Location = new System.Drawing.Point(12, 85);
            this.btnStopPrimes.Name = "btnStopPrimes";
            this.btnStopPrimes.Size = new System.Drawing.Size(158, 37);
            this.btnStopPrimes.TabIndex = 4;
            this.btnStopPrimes.Text = "Стоп простых";
            this.btnStopPrimes.UseVisualStyleBackColor = true;
            this.btnStopPrimes.Click += new System.EventHandler(this.btnStopPrimes_Click);
            // 
            // btnPauseFibonacci
            // 
            this.btnPauseFibonacci.Location = new System.Drawing.Point(204, 85);
            this.btnPauseFibonacci.Name = "btnPauseFibonacci";
            this.btnPauseFibonacci.Size = new System.Drawing.Size(153, 37);
            this.btnPauseFibonacci.TabIndex = 5;
            this.btnPauseFibonacci.Text = "Пауза Фибоначчи";
            this.btnPauseFibonacci.UseVisualStyleBackColor = true;
            this.btnPauseFibonacci.Click += new System.EventHandler(this.btnPauseFibonacci_Click);
            // 
            // btnResumeFibonacci
            // 
            this.btnResumeFibonacci.Location = new System.Drawing.Point(379, 85);
            this.btnResumeFibonacci.Name = "btnResumeFibonacci";
            this.btnResumeFibonacci.Size = new System.Drawing.Size(173, 37);
            this.btnResumeFibonacci.TabIndex = 6;
            this.btnResumeFibonacci.Text = "Продолжить Фибоначчи";
            this.btnResumeFibonacci.UseVisualStyleBackColor = true;
            this.btnResumeFibonacci.Click += new System.EventHandler(this.btnResumeFibonacci_Click);
            // 
            // bubtnStopFibonacci
            // 
            this.bubtnStopFibonacci.Location = new System.Drawing.Point(573, 85);
            this.bubtnStopFibonacci.Name = "bubtnStopFibonacci";
            this.bubtnStopFibonacci.Size = new System.Drawing.Size(158, 37);
            this.bubtnStopFibonacci.TabIndex = 7;
            this.bubtnStopFibonacci.Text = "Стоп Фибоначчи";
            this.bubtnStopFibonacci.UseVisualStyleBackColor = true;
            this.bubtnStopFibonacci.Click += new System.EventHandler(this.bubtnStopFibonacci_Click);
            // 
            // txtLower
            // 
            this.txtLower.Location = new System.Drawing.Point(187, 179);
            this.txtLower.Name = "txtLower";
            this.txtLower.Size = new System.Drawing.Size(68, 20);
            this.txtLower.TabIndex = 8;
            this.txtLower.TextChanged += new System.EventHandler(this.txtLower_TextChanged);
            // 
            // txtUpper
            // 
            this.txtUpper.Location = new System.Drawing.Point(446, 176);
            this.txtUpper.Name = "txtUpper";
            this.txtUpper.Size = new System.Drawing.Size(69, 20);
            this.txtUpper.TabIndex = 9;
            this.txtUpper.TextChanged += new System.EventHandler(this.txtUpper_TextChanged);
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Location = new System.Drawing.Point(182, 317);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(98, 95);
            this.listBox1.TabIndex = 10;
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // listBox2
            // 
            this.listBox2.FormattingEnabled = true;
            this.listBox2.Location = new System.Drawing.Point(428, 317);
            this.listBox2.Name = "listBox2";
            this.listBox2.Size = new System.Drawing.Size(99, 95);
            this.listBox2.TabIndex = 11;
            this.listBox2.SelectedIndexChanged += new System.EventHandler(this.listBox2_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(184, 301);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 13);
            this.label1.TabIndex = 12;
            this.label1.Text = "Простые числа";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(425, 301);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 13);
            this.label2.TabIndex = 13;
            this.label2.Text = "Числа Фибоначчи";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(179, 163);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 13);
            this.label3.TabIndex = 14;
            this.label3.Text = "нижняя граница";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(432, 160);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(92, 13);
            this.label4.TabIndex = 15;
            this.label4.Text = "верхняя граница";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.listBox2);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.txtUpper);
            this.Controls.Add(this.txtLower);
            this.Controls.Add(this.bubtnStopFibonacci);
            this.Controls.Add(this.btnResumeFibonacci);
            this.Controls.Add(this.btnPauseFibonacci);
            this.Controls.Add(this.btnStopPrimes);
            this.Controls.Add(this.btnResumePrimes);
            this.Controls.Add(this.btnPausePrimes);
            this.Controls.Add(this.btnRestart);
            this.Controls.Add(this.btnStart);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnRestart;
        private System.Windows.Forms.Button btnPausePrimes;
        private System.Windows.Forms.Button btnResumePrimes;
        private System.Windows.Forms.Button btnStopPrimes;
        private System.Windows.Forms.Button btnPauseFibonacci;
        private System.Windows.Forms.Button btnResumeFibonacci;
        private System.Windows.Forms.Button bubtnStopFibonacci;
        private System.Windows.Forms.TextBox txtLower;
        private System.Windows.Forms.TextBox txtUpper;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.ListBox listBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}

