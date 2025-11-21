namespace CapaPresentacion
{
    partial class FrmAutores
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAutores));
            this.lblAutores = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblAutores
            // 
            this.lblAutores.AutoSize = true;
            this.lblAutores.BackColor = System.Drawing.Color.Transparent;
            this.lblAutores.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAutores.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAutores.ForeColor = System.Drawing.Color.Black;
            this.lblAutores.Location = new System.Drawing.Point(0, 0);
            this.lblAutores.Name = "lblAutores";
            this.lblAutores.Padding = new System.Windows.Forms.Padding(10);
            this.lblAutores.Size = new System.Drawing.Size(559, 380);
            this.lblAutores.TabIndex = 0;
            this.lblAutores.Text = resources.GetString("lblAutores.Text");
            this.lblAutores.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FrmAutores
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(584, 381);
            this.Controls.Add(this.lblAutores);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FrmAutores";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Autores";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblAutores;
    }
}