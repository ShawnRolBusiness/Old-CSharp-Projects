
namespace FindTheNumber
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
            this.txtbox_GuessNumber = new System.Windows.Forms.TextBox();
            this.btn_Reset = new System.Windows.Forms.Button();
            this.btn_Guess = new System.Windows.Forms.Button();
            this.lbl_HigherOrLower = new System.Windows.Forms.Label();
            this.lbl_Tries = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtbox_min = new System.Windows.Forms.TextBox();
            this.txtbox_max = new System.Windows.Forms.TextBox();
            this.btn_Enter = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtbox_GuessNumber
            // 
            this.txtbox_GuessNumber.Location = new System.Drawing.Point(12, 45);
            this.txtbox_GuessNumber.Name = "txtbox_GuessNumber";
            this.txtbox_GuessNumber.Size = new System.Drawing.Size(100, 23);
            this.txtbox_GuessNumber.TabIndex = 0;
            // 
            // btn_Reset
            // 
            this.btn_Reset.Location = new System.Drawing.Point(12, 12);
            this.btn_Reset.Name = "btn_Reset";
            this.btn_Reset.Size = new System.Drawing.Size(75, 23);
            this.btn_Reset.TabIndex = 1;
            this.btn_Reset.Text = "Reset";
            this.btn_Reset.UseVisualStyleBackColor = true;
            this.btn_Reset.Click += new System.EventHandler(this.btn_Reset_Click);
            // 
            // btn_Guess
            // 
            this.btn_Guess.Location = new System.Drawing.Point(93, 12);
            this.btn_Guess.Name = "btn_Guess";
            this.btn_Guess.Size = new System.Drawing.Size(75, 23);
            this.btn_Guess.TabIndex = 2;
            this.btn_Guess.Text = "Guess";
            this.btn_Guess.UseVisualStyleBackColor = true;
            this.btn_Guess.Click += new System.EventHandler(this.btn_Guess_Click);
            // 
            // lbl_HigherOrLower
            // 
            this.lbl_HigherOrLower.AutoSize = true;
            this.lbl_HigherOrLower.Location = new System.Drawing.Point(132, 48);
            this.lbl_HigherOrLower.Name = "lbl_HigherOrLower";
            this.lbl_HigherOrLower.Size = new System.Drawing.Size(0, 15);
            this.lbl_HigherOrLower.TabIndex = 3;
            // 
            // lbl_Tries
            // 
            this.lbl_Tries.AutoSize = true;
            this.lbl_Tries.Location = new System.Drawing.Point(222, 16);
            this.lbl_Tries.Name = "lbl_Tries";
            this.lbl_Tries.Size = new System.Drawing.Size(42, 15);
            this.lbl_Tries.TabIndex = 4;
            this.lbl_Tries.Text = "Tries: 0";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(345, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 15);
            this.label1.TabIndex = 5;
            this.label1.Text = "Minimum:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(345, 48);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 15);
            this.label2.TabIndex = 6;
            this.label2.Text = "Maximum: ";
            // 
            // txtbox_min
            // 
            this.txtbox_min.Location = new System.Drawing.Point(414, 13);
            this.txtbox_min.Name = "txtbox_min";
            this.txtbox_min.Size = new System.Drawing.Size(100, 23);
            this.txtbox_min.TabIndex = 7;
            this.txtbox_min.Text = "0";
            // 
            // txtbox_max
            // 
            this.txtbox_max.Location = new System.Drawing.Point(414, 45);
            this.txtbox_max.Name = "txtbox_max";
            this.txtbox_max.Size = new System.Drawing.Size(100, 23);
            this.txtbox_max.TabIndex = 8;
            this.txtbox_max.Text = "100";
            // 
            // btn_Enter
            // 
            this.btn_Enter.Location = new System.Drawing.Point(520, 29);
            this.btn_Enter.Name = "btn_Enter";
            this.btn_Enter.Size = new System.Drawing.Size(75, 23);
            this.btn_Enter.TabIndex = 9;
            this.btn_Enter.Text = "Enter";
            this.btn_Enter.UseVisualStyleBackColor = true;
            this.btn_Enter.Click += new System.EventHandler(this.btn_Enter_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(606, 76);
            this.Controls.Add(this.btn_Enter);
            this.Controls.Add(this.txtbox_max);
            this.Controls.Add(this.txtbox_min);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbl_Tries);
            this.Controls.Add(this.lbl_HigherOrLower);
            this.Controls.Add(this.btn_Guess);
            this.Controls.Add(this.btn_Reset);
            this.Controls.Add(this.txtbox_GuessNumber);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_Reset;
        private System.Windows.Forms.Button btn_Guess;
        private System.Windows.Forms.TextBox txtbox_GuessNumber;
        private System.Windows.Forms.Label lbl_HigherOrLower;
        private System.Windows.Forms.Label lbl_Tries;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtbox_min;
        private System.Windows.Forms.TextBox txtbox_max;
        private System.Windows.Forms.Button btn_Enter;
    }
}

