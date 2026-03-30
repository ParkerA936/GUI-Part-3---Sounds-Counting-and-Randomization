namespace GUI_Part_3___Sounds__Counting_and_Randomization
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
            this.lblText = new System.Windows.Forms.Label();
            this.btnPlay = new System.Windows.Forms.Button();
            this.imgCat = new System.Windows.Forms.PictureBox();
            this.imgDog = new System.Windows.Forms.PictureBox();
            this.imgPig = new System.Windows.Forms.PictureBox();
            this.lblScore = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.imgCat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgDog)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgPig)).BeginInit();
            this.SuspendLayout();
            // 
            // lblText
            // 
            this.lblText.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblText.Location = new System.Drawing.Point(50, 28);
            this.lblText.Name = "lblText";
            this.lblText.Size = new System.Drawing.Size(601, 54);
            this.lblText.TabIndex = 0;
            this.lblText.Text = "Play the sound, guess the correct animal";
            // 
            // btnPlay
            // 
            this.btnPlay.Font = new System.Drawing.Font("Monotype Corsiva", 27.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPlay.ForeColor = System.Drawing.Color.Red;
            this.btnPlay.Location = new System.Drawing.Point(239, 72);
            this.btnPlay.Name = "btnPlay";
            this.btnPlay.Size = new System.Drawing.Size(225, 49);
            this.btnPlay.TabIndex = 1;
            this.btnPlay.Text = "Play Sound";
            this.btnPlay.UseVisualStyleBackColor = true;
            this.btnPlay.Click += new System.EventHandler(this.btnPlay_Click);
            // 
            // imgCat
            // 
            this.imgCat.Image = global::GUI_Part_3___Sounds__Counting_and_Randomization.Properties.Resources.cat;
            this.imgCat.Location = new System.Drawing.Point(12, 164);
            this.imgCat.Name = "imgCat";
            this.imgCat.Size = new System.Drawing.Size(200, 184);
            this.imgCat.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgCat.TabIndex = 2;
            this.imgCat.TabStop = false;
            this.imgCat.Click += new System.EventHandler(this.imgCat_Click);
            // 
            // imgDog
            // 
            this.imgDog.Image = global::GUI_Part_3___Sounds__Counting_and_Randomization.Properties.Resources.dog;
            this.imgDog.Location = new System.Drawing.Point(255, 164);
            this.imgDog.Name = "imgDog";
            this.imgDog.Size = new System.Drawing.Size(200, 184);
            this.imgDog.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgDog.TabIndex = 3;
            this.imgDog.TabStop = false;
            this.imgDog.Click += new System.EventHandler(this.imgDog_Click);
            // 
            // imgPig
            // 
            this.imgPig.Image = global::GUI_Part_3___Sounds__Counting_and_Randomization.Properties.Resources.pig;
            this.imgPig.Location = new System.Drawing.Point(501, 164);
            this.imgPig.Name = "imgPig";
            this.imgPig.Size = new System.Drawing.Size(200, 184);
            this.imgPig.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgPig.TabIndex = 4;
            this.imgPig.TabStop = false;
            this.imgPig.Click += new System.EventHandler(this.imgPig_Click);
            // 
            // lblScore
            // 
            this.lblScore.AutoSize = true;
            this.lblScore.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScore.Location = new System.Drawing.Point(44, 375);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(80, 25);
            this.lblScore.TabIndex = 5;
            this.lblScore.Text = "Score: ";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(713, 434);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.imgPig);
            this.Controls.Add(this.imgDog);
            this.Controls.Add(this.imgCat);
            this.Controls.Add(this.btnPlay);
            this.Controls.Add(this.lblText);
            this.Name = "Form1";
            this.Text = "GUI Part 3 - Sounds, Counting and Randomization";
            ((System.ComponentModel.ISupportInitialize)(this.imgCat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgDog)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgPig)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblText;
        private System.Windows.Forms.Button btnPlay;
        private System.Windows.Forms.PictureBox imgCat;
        private System.Windows.Forms.PictureBox imgDog;
        private System.Windows.Forms.PictureBox imgPig;
        private System.Windows.Forms.Label lblScore;
    }
}

