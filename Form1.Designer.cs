namespace BMI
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
            groupBox1 = new GroupBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtResult = new TextBox();
            txtBMI = new TextBox();
            txtHeight = new TextBox();
            txtWeight = new TextBox();
            btnCalculate = new Button();
            label1 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtResult);
            groupBox1.Controls.Add(txtBMI);
            groupBox1.Controls.Add(txtHeight);
            groupBox1.Controls.Add(txtWeight);
            groupBox1.Controls.Add(btnCalculate);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(6, 5);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(782, 433);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "คำนวณ BMI";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(132, 231);
            label4.Name = "label4";
            label4.Size = new Size(74, 20);
            label4.TabIndex = 8;
            label4.Text = "ผลประเมิน :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(80, 173);
            label3.Name = "label3";
            label3.Size = new Size(124, 20);
            label3.TabIndex = 7;
            label3.Text = "ค่า BMI ของคุณคือ:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(123, 78);
            label2.Name = "label2";
            label2.Size = new Size(54, 20);
            label2.TabIndex = 6;
            label2.Text = "ส่วนสูง :";
            // 
            // txtResult
            // 
            txtResult.BackColor = SystemColors.Info;
            txtResult.Location = new Point(210, 224);
            txtResult.Multiline = true;
            txtResult.Name = "txtResult";
            txtResult.Size = new Size(261, 168);
            txtResult.TabIndex = 5;
            // 
            // txtBMI
            // 
            txtBMI.Location = new Point(210, 170);
            txtBMI.Name = "txtBMI";
            txtBMI.Size = new Size(125, 27);
            txtBMI.TabIndex = 4;
            // 
            // txtHeight
            // 
            txtHeight.Location = new Point(210, 78);
            txtHeight.Name = "txtHeight";
            txtHeight.Size = new Size(125, 27);
            txtHeight.TabIndex = 3;
            // 
            // txtWeight
            // 
            txtWeight.Location = new Point(210, 38);
            txtWeight.Name = "txtWeight";
            txtWeight.Size = new Size(125, 27);
            txtWeight.TabIndex = 2;
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = SystemColors.ActiveCaption;
            btnCalculate.Location = new Point(164, 124);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(217, 29);
            btnCalculate.TabIndex = 1;
            btnCalculate.Text = "Calculate BMI";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(123, 38);
            label1.Name = "label1";
            label1.Size = new Size(59, 20);
            label1.TabIndex = 0;
            label1.Text = "น้ำหนัก :";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox txtResult;
        private TextBox txtBMI;
        private TextBox txtHeight;
        private TextBox txtWeight;
        private Button btnCalculate;
        private Label label1;
    }
}
