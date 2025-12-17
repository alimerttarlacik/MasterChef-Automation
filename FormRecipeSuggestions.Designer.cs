namespace Masterchef
{
    partial class FormRecipeSuggestions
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRecipeSuggestions));
            this.dgvSuggestions = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuggestions)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvSuggestions
            // 
            this.dgvSuggestions.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(172)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.dgvSuggestions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSuggestions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSuggestions.Location = new System.Drawing.Point(0, 0);
            this.dgvSuggestions.Name = "dgvSuggestions";
            this.dgvSuggestions.RowHeadersWidth = 51;
            this.dgvSuggestions.RowTemplate.Height = 24;
            this.dgvSuggestions.Size = new System.Drawing.Size(800, 453);
            this.dgvSuggestions.TabIndex = 0;
            this.dgvSuggestions.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSuggestions_CellContentClick);
            // 
            // FormRecipeSuggestions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Masterchef.Properties.Resources.b793add1_6e68_4f7e_975b_d8b790ecf01c;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ClientSize = new System.Drawing.Size(800, 453);
            this.Controls.Add(this.dgvSuggestions);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(800, 500);
            this.Name = "FormRecipeSuggestions";
            this.Text = "FormRecipeSuggestions";
            this.Load += new System.EventHandler(this.FormRecipeSuggestions_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuggestions)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvSuggestions;
    }
}