namespace WinFormsApp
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
            label2 = new Label();
            label3 = new Label();
            textBoxN = new TextBox();
            textBoxSeed = new TextBox();
            textBoxCapacity = new TextBox();
            buttonRun = new Button();
            textBoxInstance = new TextBox();
            textBoxResult = new TextBox();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 18);
            label1.Name = "label1";
            label1.Size = new Size(95, 15);
            label1.TabIndex = 0;
            label1.Text = "number of items";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 71);
            label2.Name = "label2";
            label2.Size = new Size(31, 15);
            label2.TabIndex = 1;
            label2.Text = "seed";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 121);
            label3.Name = "label3";
            label3.Size = new Size(51, 15);
            label3.TabIndex = 2;
            label3.Text = "capacity";
            // 
            // textBoxN
            // 
            textBoxN.Location = new Point(12, 36);
            textBoxN.Name = "textBoxN";
            textBoxN.Size = new Size(100, 23);
            textBoxN.TabIndex = 3;
            // 
            // textBoxSeed
            // 
            textBoxSeed.Location = new Point(12, 89);
            textBoxSeed.Name = "textBoxSeed";
            textBoxSeed.Size = new Size(100, 23);
            textBoxSeed.TabIndex = 4;
            // 
            // textBoxCapacity
            // 
            textBoxCapacity.Location = new Point(12, 139);
            textBoxCapacity.Name = "textBoxCapacity";
            textBoxCapacity.Size = new Size(100, 23);
            textBoxCapacity.TabIndex = 5;
            // 
            // buttonRun
            // 
            buttonRun.Location = new Point(12, 178);
            buttonRun.Name = "buttonRun";
            buttonRun.Size = new Size(100, 26);
            buttonRun.TabIndex = 6;
            buttonRun.Text = "run";
            buttonRun.UseVisualStyleBackColor = true;
            buttonRun.Click += buttonRun_Click;
            // 
            // textBoxInstance
            // 
            textBoxInstance.Location = new Point(381, 36);
            textBoxInstance.Multiline = true;
            textBoxInstance.Name = "textBoxInstance";
            textBoxInstance.ReadOnly = true;
            textBoxInstance.ScrollBars = ScrollBars.Vertical;
            textBoxInstance.Size = new Size(381, 402);
            textBoxInstance.TabIndex = 7;
            // 
            // textBoxResult
            // 
            textBoxResult.Location = new Point(12, 222);
            textBoxResult.Multiline = true;
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.ScrollBars = ScrollBars.Vertical;
            textBoxResult.Size = new Size(314, 216);
            textBoxResult.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(285, 204);
            label4.Name = "label4";
            label4.Size = new Size(41, 15);
            label4.TabIndex = 9;
            label4.Text = "results";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(706, 18);
            label5.Name = "label5";
            label5.Size = new Size(51, 15);
            label5.TabIndex = 10;
            label5.Text = "instance";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(textBoxResult);
            Controls.Add(textBoxInstance);
            Controls.Add(buttonRun);
            Controls.Add(textBoxCapacity);
            Controls.Add(textBoxSeed);
            Controls.Add(textBoxN);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox textBoxN;
        private TextBox textBoxSeed;
        private TextBox textBoxCapacity;
        private Button buttonRun;
        private TextBox textBoxInstance;
        private TextBox textBoxResult;
        private Label label4;
        private Label label5;
    }
}
