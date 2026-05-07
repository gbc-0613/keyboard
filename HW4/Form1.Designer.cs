namespace HW4
{
    partial class Form1
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.btnDo = new System.Windows.Forms.Button();
            this.btnRe = new System.Windows.Forms.Button();
            this.btnMi = new System.Windows.Forms.Button();
            this.btnFa = new System.Windows.Forms.Button();
            this.btnSol = new System.Windows.Forms.Button();
            this.btnLa = new System.Windows.Forms.Button();
            this.btnSi = new System.Windows.Forms.Button();
            this.btnHighDo = new System.Windows.Forms.Button();
            this.btnSharpToggle = new System.Windows.Forms.Button();
            this.lblMode = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnDo
            // 
            this.btnDo.Location = new System.Drawing.Point(20, 90);
            this.btnDo.Name = "btnDo";
            this.btnDo.Size = new System.Drawing.Size(90, 140);
            this.btnDo.TabIndex = 0;
            this.btnDo.TabStop = false;
            this.btnDo.Text = "Do (A)";
            this.btnDo.UseVisualStyleBackColor = true;
            this.btnDo.Click += new System.EventHandler(this.btnDo_Click);
            // 
            // btnRe
            // 
            this.btnRe.Location = new System.Drawing.Point(120, 90);
            this.btnRe.Name = "btnRe";
            this.btnRe.Size = new System.Drawing.Size(90, 140);
            this.btnRe.TabIndex = 1;
            this.btnRe.TabStop = false;
            this.btnRe.Text = "Re (S)";
            this.btnRe.UseVisualStyleBackColor = true;
            this.btnRe.Click += new System.EventHandler(this.btnRe_Click);
            // 
            // btnMi
            // 
            this.btnMi.Location = new System.Drawing.Point(220, 90);
            this.btnMi.Name = "btnMi";
            this.btnMi.Size = new System.Drawing.Size(90, 140);
            this.btnMi.TabIndex = 2;
            this.btnMi.TabStop = false;
            this.btnMi.Text = "Mi (D)";
            this.btnMi.UseVisualStyleBackColor = true;
            this.btnMi.Click += new System.EventHandler(this.btnMi_Click);
            // 
            // btnFa
            // 
            this.btnFa.Location = new System.Drawing.Point(320, 90);
            this.btnFa.Name = "btnFa";
            this.btnFa.Size = new System.Drawing.Size(90, 140);
            this.btnFa.TabIndex = 3;
            this.btnFa.TabStop = false;
            this.btnFa.Text = "Fa (F)";
            this.btnFa.UseVisualStyleBackColor = true;
            this.btnFa.Click += new System.EventHandler(this.btnFa_Click);
            // 
            // btnSol
            // 
            this.btnSol.Location = new System.Drawing.Point(420, 90);
            this.btnSol.Name = "btnSol";
            this.btnSol.Size = new System.Drawing.Size(90, 140);
            this.btnSol.TabIndex = 4;
            this.btnSol.TabStop = false;
            this.btnSol.Text = "Sol (G)";
            this.btnSol.UseVisualStyleBackColor = true;
            this.btnSol.Click += new System.EventHandler(this.btnSol_Click);
            // 
            // btnLa
            // 
            this.btnLa.Location = new System.Drawing.Point(520, 90);
            this.btnLa.Name = "btnLa";
            this.btnLa.Size = new System.Drawing.Size(90, 140);
            this.btnLa.TabIndex = 5;
            this.btnLa.TabStop = false;
            this.btnLa.Text = "La (H)";
            this.btnLa.UseVisualStyleBackColor = true;
            this.btnLa.Click += new System.EventHandler(this.btnLa_Click);
            // 
            // btnSi
            // 
            this.btnSi.Location = new System.Drawing.Point(620, 90);
            this.btnSi.Name = "btnSi";
            this.btnSi.Size = new System.Drawing.Size(90, 140);
            this.btnSi.TabIndex = 6;
            this.btnSi.TabStop = false;
            this.btnSi.Text = "Si (J)";
            this.btnSi.UseVisualStyleBackColor = true;
            this.btnSi.Click += new System.EventHandler(this.btnSi_Click);
            // 
            // btnHighDo
            // 
            this.btnHighDo.Location = new System.Drawing.Point(720, 90);
            this.btnHighDo.Name = "btnHighDo";
            this.btnHighDo.Size = new System.Drawing.Size(90, 140);
            this.btnHighDo.TabIndex = 9;
            this.btnHighDo.TabStop = false;
            this.btnHighDo.Text = "高音Do (K)";
            this.btnHighDo.UseVisualStyleBackColor = true;
            this.btnHighDo.Click += new System.EventHandler(this.btnHighDo_Click);
            // 
            // btnSharpToggle
            // 
            this.btnSharpToggle.Location = new System.Drawing.Point(20, 20);
            this.btnSharpToggle.Name = "btnSharpToggle";
            this.btnSharpToggle.Size = new System.Drawing.Size(160, 40);
            this.btnSharpToggle.TabIndex = 7;
            this.btnSharpToggle.Text = "切換 # 音模式";
            this.btnSharpToggle.UseVisualStyleBackColor = true;
            this.btnSharpToggle.Click += new System.EventHandler(this.btnSharpToggle_Click);
            // 
            // lblMode
            // 
            this.lblMode.AutoSize = true;
            this.lblMode.Location = new System.Drawing.Point(200, 32);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(125, 15);
            this.lblMode.TabIndex = 8;
            this.lblMode.Text = "目前: 自然音模式";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(840, 250);
            this.Controls.Add(this.lblMode);
            this.Controls.Add(this.btnSharpToggle);
            this.Controls.Add(this.btnHighDo);
            this.Controls.Add(this.btnSi);
            this.Controls.Add(this.btnLa);
            this.Controls.Add(this.btnSol);
            this.Controls.Add(this.btnFa);
            this.Controls.Add(this.btnMi);
            this.Controls.Add(this.btnRe);
            this.Controls.Add(this.btnDo);
            this.KeyPreview = true;
            this.Name = "Form1";
            this.Text = "簡易電子琴";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnDo;
        private System.Windows.Forms.Button btnRe;
        private System.Windows.Forms.Button btnMi;
        private System.Windows.Forms.Button btnFa;
        private System.Windows.Forms.Button btnSol;
        private System.Windows.Forms.Button btnLa;
        private System.Windows.Forms.Button btnSi;
        private System.Windows.Forms.Button btnHighDo;
        private System.Windows.Forms.Button btnSharpToggle;
        private System.Windows.Forms.Label lblMode;
    }
}
