namespace JaanKennPann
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
            this.labelCPUchoice = new System.Windows.Forms.Label();
            this.PLAYERscore = new System.Windows.Forms.Label();
            this.CPUscore = new System.Windows.Forms.Label();
            this.labelPLAYERchoice = new System.Windows.Forms.Label();
            this.rockBtn = new System.Windows.Forms.Button();
            this.paperBtn = new System.Windows.Forms.Button();
            this.scissorsBtn = new System.Windows.Forms.Button();
            this.CPU_PIC = new System.Windows.Forms.PictureBox();
            this.PLAYER_PIC = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.CPU_PIC)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PLAYER_PIC)).BeginInit();
            this.SuspendLayout();
            // 
            // labelCPUchoice
            // 
            this.labelCPUchoice.AutoSize = true;
            this.labelCPUchoice.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCPUchoice.Location = new System.Drawing.Point(421, 42);
            this.labelCPUchoice.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelCPUchoice.Name = "labelCPUchoice";
            this.labelCPUchoice.Size = new System.Drawing.Size(102, 13);
            this.labelCPUchoice.TabIndex = 0;
            this.labelCPUchoice.Text = "Computer chose:";
            // 
            // PLAYERscore
            // 
            this.PLAYERscore.AutoSize = true;
            this.PLAYERscore.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PLAYERscore.Location = new System.Drawing.Point(108, 178);
            this.PLAYERscore.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.PLAYERscore.Name = "PLAYERscore";
            this.PLAYERscore.Size = new System.Drawing.Size(92, 13);
            this.PLAYERscore.TabIndex = 1;
            this.PLAYERscore.Text = "Player 1 score:";
            // 
            // CPUscore
            // 
            this.CPUscore.AutoSize = true;
            this.CPUscore.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CPUscore.Location = new System.Drawing.Point(728, 178);
            this.CPUscore.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.CPUscore.Name = "CPUscore";
            this.CPUscore.Size = new System.Drawing.Size(99, 13);
            this.CPUscore.TabIndex = 2;
            this.CPUscore.Text = "Computer score:";
            // 
            // labelPLAYERchoice
            // 
            this.labelPLAYERchoice.AutoSize = true;
            this.labelPLAYERchoice.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPLAYERchoice.Location = new System.Drawing.Point(421, 352);
            this.labelPLAYERchoice.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelPLAYERchoice.Name = "labelPLAYERchoice";
            this.labelPLAYERchoice.Size = new System.Drawing.Size(84, 13);
            this.labelPLAYERchoice.TabIndex = 3;
            this.labelPLAYERchoice.Text = "Player chose:";
            // 
            // rockBtn
            // 
            this.rockBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rockBtn.Location = new System.Drawing.Point(112, 396);
            this.rockBtn.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.rockBtn.Name = "rockBtn";
            this.rockBtn.Size = new System.Drawing.Size(88, 23);
            this.rockBtn.TabIndex = 4;
            this.rockBtn.Tag = "R";
            this.rockBtn.Text = "Rock";
            this.rockBtn.UseVisualStyleBackColor = true;
            this.rockBtn.Click += new System.EventHandler(this.makeChoiceEvent);
            // 
            // paperBtn
            // 
            this.paperBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.paperBtn.Location = new System.Drawing.Point(425, 396);
            this.paperBtn.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.paperBtn.Name = "paperBtn";
            this.paperBtn.Size = new System.Drawing.Size(88, 23);
            this.paperBtn.TabIndex = 5;
            this.paperBtn.Tag = "P";
            this.paperBtn.Text = "Paper";
            this.paperBtn.UseVisualStyleBackColor = true;
            this.paperBtn.Click += new System.EventHandler(this.makeChoiceEvent);
            // 
            // scissorsBtn
            // 
            this.scissorsBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.scissorsBtn.Location = new System.Drawing.Point(732, 396);
            this.scissorsBtn.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.scissorsBtn.Name = "scissorsBtn";
            this.scissorsBtn.Size = new System.Drawing.Size(88, 23);
            this.scissorsBtn.TabIndex = 6;
            this.scissorsBtn.Tag = "S";
            this.scissorsBtn.Text = "Scissors";
            this.scissorsBtn.UseVisualStyleBackColor = true;
            this.scissorsBtn.Click += new System.EventHandler(this.makeChoiceEvent);
            // 
            // CPU_PIC
            // 
            this.CPU_PIC.Location = new System.Drawing.Point(418, 88);
            this.CPU_PIC.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.CPU_PIC.Name = "CPU_PIC";
            this.CPU_PIC.Size = new System.Drawing.Size(105, 90);
            this.CPU_PIC.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.CPU_PIC.TabIndex = 7;
            this.CPU_PIC.TabStop = false;
            // 
            // PLAYER_PIC
            // 
            this.PLAYER_PIC.Location = new System.Drawing.Point(418, 228);
            this.PLAYER_PIC.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.PLAYER_PIC.Name = "PLAYER_PIC";
            this.PLAYER_PIC.Size = new System.Drawing.Size(105, 90);
            this.PLAYER_PIC.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PLAYER_PIC.TabIndex = 8;
            this.PLAYER_PIC.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.ClientSize = new System.Drawing.Size(933, 450);
            this.Controls.Add(this.PLAYER_PIC);
            this.Controls.Add(this.CPU_PIC);
            this.Controls.Add(this.scissorsBtn);
            this.Controls.Add(this.paperBtn);
            this.Controls.Add(this.rockBtn);
            this.Controls.Add(this.labelPLAYERchoice);
            this.Controls.Add(this.CPUscore);
            this.Controls.Add(this.PLAYERscore);
            this.Controls.Add(this.labelCPUchoice);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.CPU_PIC)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PLAYER_PIC)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelCPUchoice;
        private System.Windows.Forms.Label PLAYERscore;
        private System.Windows.Forms.Label CPUscore;
        private System.Windows.Forms.Label labelPLAYERchoice;
        private System.Windows.Forms.Button rockBtn;
        private System.Windows.Forms.Button paperBtn;
        private System.Windows.Forms.Button scissorsBtn;
        private System.Windows.Forms.PictureBox CPU_PIC;
        private System.Windows.Forms.PictureBox PLAYER_PIC;
    }
}

