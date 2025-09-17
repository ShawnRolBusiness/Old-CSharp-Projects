
namespace HigherOrLowerUsingForms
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
            this.btn_Higher = new System.Windows.Forms.Button();
            this.btn_Lower = new System.Windows.Forms.Button();
            this.Points_text = new System.Windows.Forms.Label();
            this.lbl_Points = new System.Windows.Forms.Label();
            this.CurrentNumber_text = new System.Windows.Forms.Label();
            this.btn_Retry = new System.Windows.Forms.Button();
            this.lbl_Number = new System.Windows.Forms.Label();
            this.lbl_Text = new System.Windows.Forms.Label();
            this.Highscore_text = new System.Windows.Forms.Label();
            this.lbl_Highscore = new System.Windows.Forms.Label();
            this.lbl_Retry = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btn_Higher
            // 
            this.btn_Higher.Location = new System.Drawing.Point(12, 40);
            this.btn_Higher.Name = "btn_Higher";
            this.btn_Higher.Size = new System.Drawing.Size(75, 23);
            this.btn_Higher.TabIndex = 0;
            this.btn_Higher.Text = "Higher";
            this.btn_Higher.UseVisualStyleBackColor = true;
            this.btn_Higher.Click += new System.EventHandler(this.btn_Higher_Click);
            // 
            // btn_Lower
            // 
            this.btn_Lower.Location = new System.Drawing.Point(93, 40);
            this.btn_Lower.Name = "btn_Lower";
            this.btn_Lower.Size = new System.Drawing.Size(75, 23);
            this.btn_Lower.TabIndex = 1;
            this.btn_Lower.Text = "Lower";
            this.btn_Lower.UseVisualStyleBackColor = true;
            this.btn_Lower.Click += new System.EventHandler(this.btn_Lower_Click);
            // 
            // Points_text
            // 
            this.Points_text.AutoSize = true;
            this.Points_text.Location = new System.Drawing.Point(12, 9);
            this.Points_text.Name = "Points_text";
            this.Points_text.Size = new System.Drawing.Size(43, 15);
            this.Points_text.TabIndex = 3;
            this.Points_text.Text = "Points:";
            // 
            // lbl_Points
            // 
            this.lbl_Points.AutoSize = true;
            this.lbl_Points.Location = new System.Drawing.Point(61, 9);
            this.lbl_Points.Name = "lbl_Points";
            this.lbl_Points.Size = new System.Drawing.Size(13, 15);
            this.lbl_Points.TabIndex = 4;
            this.lbl_Points.Text = "0";
            // 
            // CurrentNumber_text
            // 
            this.CurrentNumber_text.AutoSize = true;
            this.CurrentNumber_text.Location = new System.Drawing.Point(80, 9);
            this.CurrentNumber_text.Name = "CurrentNumber_text";
            this.CurrentNumber_text.Size = new System.Drawing.Size(97, 15);
            this.CurrentNumber_text.TabIndex = 5;
            this.CurrentNumber_text.Text = "Current Number:";
            // 
            // btn_Retry
            // 
            this.btn_Retry.Location = new System.Drawing.Point(174, 40);
            this.btn_Retry.Name = "btn_Retry";
            this.btn_Retry.Size = new System.Drawing.Size(75, 23);
            this.btn_Retry.TabIndex = 6;
            this.btn_Retry.Text = "Retry";
            this.btn_Retry.UseVisualStyleBackColor = true;
            this.btn_Retry.Click += new System.EventHandler(this.btn_Retry_Click);
            // 
            // lbl_Number
            // 
            this.lbl_Number.AutoSize = true;
            this.lbl_Number.Location = new System.Drawing.Point(183, 9);
            this.lbl_Number.Name = "lbl_Number";
            this.lbl_Number.Size = new System.Drawing.Size(13, 15);
            this.lbl_Number.TabIndex = 7;
            this.lbl_Number.Text = "0";
            // 
            // lbl_Text
            // 
            this.lbl_Text.AutoSize = true;
            this.lbl_Text.Location = new System.Drawing.Point(272, 40);
            this.lbl_Text.Name = "lbl_Text";
            this.lbl_Text.Size = new System.Drawing.Size(10, 15);
            this.lbl_Text.TabIndex = 8;
            this.lbl_Text.Text = " ";
            // 
            // Highscore_text
            // 
            this.Highscore_text.AutoSize = true;
            this.Highscore_text.Location = new System.Drawing.Point(202, 9);
            this.Highscore_text.Name = "Highscore_text";
            this.Highscore_text.Size = new System.Drawing.Size(64, 15);
            this.Highscore_text.TabIndex = 9;
            this.Highscore_text.Text = "Highscore:";
            // 
            // lbl_Highscore
            // 
            this.lbl_Highscore.AutoSize = true;
            this.lbl_Highscore.Location = new System.Drawing.Point(272, 9);
            this.lbl_Highscore.Name = "lbl_Highscore";
            this.lbl_Highscore.Size = new System.Drawing.Size(13, 15);
            this.lbl_Highscore.TabIndex = 10;
            this.lbl_Highscore.Text = "0";
            // 
            // lbl_Retry
            // 
            this.lbl_Retry.AutoSize = true;
            this.lbl_Retry.Location = new System.Drawing.Point(272, 65);
            this.lbl_Retry.Name = "lbl_Retry";
            this.lbl_Retry.Size = new System.Drawing.Size(0, 15);
            this.lbl_Retry.TabIndex = 11;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(710, 83);
            this.Controls.Add(this.lbl_Retry);
            this.Controls.Add(this.lbl_Highscore);
            this.Controls.Add(this.Highscore_text);
            this.Controls.Add(this.lbl_Text);
            this.Controls.Add(this.lbl_Number);
            this.Controls.Add(this.btn_Retry);
            this.Controls.Add(this.CurrentNumber_text);
            this.Controls.Add(this.lbl_Points);
            this.Controls.Add(this.Points_text);
            this.Controls.Add(this.btn_Lower);
            this.Controls.Add(this.btn_Higher);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_Higher;
        private System.Windows.Forms.Button btn_Lower;
        private System.Windows.Forms.Label Points_text;
        private System.Windows.Forms.Label lbl_Points;
        private System.Windows.Forms.Label CurrentNumber_text;
        private System.Windows.Forms.Button btn_Retry;
        private System.Windows.Forms.Label lbl_Number;
        private System.Windows.Forms.Label lbl_Text;
        private System.Windows.Forms.Label Highscore_text;
        private System.Windows.Forms.Label Points;
        private System.Windows.Forms.Label lbl_Highscore;
        private System.Windows.Forms.Label lbl_Retry;
    }
}

