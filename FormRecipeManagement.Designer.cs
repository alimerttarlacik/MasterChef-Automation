namespace Masterchef
{
    partial class FormRecipeManagement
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRecipeManagement));
            this.lblRecipeName = new System.Windows.Forms.Label();
            this.txtRecipeName = new System.Windows.Forms.TextBox();
            this.lblTime = new System.Windows.Forms.Label();
            this.lblInstructions = new System.Windows.Forms.Label();
            this.txtPrepTime = new System.Windows.Forms.TextBox();
            this.txtInstructions = new System.Windows.Forms.TextBox();
            this.dgvRecipeIngredients = new System.Windows.Forms.DataGridView();
            this.btnAddRecipe = new System.Windows.Forms.Button();
            this.cmbIngredientSelect = new System.Windows.Forms.ComboBox();
            this.txtRequiredQuantity = new System.Windows.Forms.TextBox();
            this.rqrQuantity = new System.Windows.Forms.Label();
            this.ingSelect = new System.Windows.Forms.Label();
            this.btnAddIngredientToGrid = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecipeIngredients)).BeginInit();
            this.SuspendLayout();
            // 
            // lblRecipeName
            // 
            this.lblRecipeName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblRecipeName.AutoSize = true;
            this.lblRecipeName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(1)))), ((int)(((byte)(12)))));
            this.lblRecipeName.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Italic);
            this.lblRecipeName.Location = new System.Drawing.Point(58, 40);
            this.lblRecipeName.Name = "lblRecipeName";
            this.lblRecipeName.Size = new System.Drawing.Size(123, 24);
            this.lblRecipeName.TabIndex = 0;
            this.lblRecipeName.Text = "Recipe Name: ";
            this.lblRecipeName.Click += new System.EventHandler(this.lblRecipeName_Click);
            // 
            // txtRecipeName
            // 
            this.txtRecipeName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtRecipeName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(5)))), ((int)(((byte)(31)))));
            this.txtRecipeName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRecipeName.Location = new System.Drawing.Point(214, 43);
            this.txtRecipeName.Name = "txtRecipeName";
            this.txtRecipeName.Size = new System.Drawing.Size(100, 22);
            this.txtRecipeName.TabIndex = 1;
            // 
            // lblTime
            // 
            this.lblTime.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblTime.AutoSize = true;
            this.lblTime.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(1)))), ((int)(((byte)(12)))));
            this.lblTime.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Italic);
            this.lblTime.Location = new System.Drawing.Point(58, 109);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(87, 24);
            this.lblTime.TabIndex = 2;
            this.lblTime.Text = "Prep Time";
            this.lblTime.Click += new System.EventHandler(this.lblTime_Click);
            // 
            // lblInstructions
            // 
            this.lblInstructions.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblInstructions.AutoSize = true;
            this.lblInstructions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(1)))), ((int)(((byte)(12)))));
            this.lblInstructions.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Italic);
            this.lblInstructions.Location = new System.Drawing.Point(58, 167);
            this.lblInstructions.Name = "lblInstructions";
            this.lblInstructions.Size = new System.Drawing.Size(103, 24);
            this.lblInstructions.TabIndex = 3;
            this.lblInstructions.Text = "Instructions";
            this.lblInstructions.Click += new System.EventHandler(this.lblInstructions_Click);
            // 
            // txtPrepTime
            // 
            this.txtPrepTime.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtPrepTime.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(5)))), ((int)(((byte)(31)))));
            this.txtPrepTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPrepTime.Location = new System.Drawing.Point(214, 112);
            this.txtPrepTime.Name = "txtPrepTime";
            this.txtPrepTime.Size = new System.Drawing.Size(100, 22);
            this.txtPrepTime.TabIndex = 4;
            // 
            // txtInstructions
            // 
            this.txtInstructions.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtInstructions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(5)))), ((int)(((byte)(31)))));
            this.txtInstructions.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtInstructions.Location = new System.Drawing.Point(214, 167);
            this.txtInstructions.Multiline = true;
            this.txtInstructions.Name = "txtInstructions";
            this.txtInstructions.Size = new System.Drawing.Size(532, 101);
            this.txtInstructions.TabIndex = 5;
            // 
            // dgvRecipeIngredients
            // 
            this.dgvRecipeIngredients.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvRecipeIngredients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecipeIngredients.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvRecipeIngredients.Location = new System.Drawing.Point(0, 287);
            this.dgvRecipeIngredients.MinimumSize = new System.Drawing.Size(1159, 203);
            this.dgvRecipeIngredients.Name = "dgvRecipeIngredients";
            this.dgvRecipeIngredients.RowHeadersWidth = 51;
            this.dgvRecipeIngredients.RowTemplate.Height = 24;
            this.dgvRecipeIngredients.Size = new System.Drawing.Size(1159, 203);
            this.dgvRecipeIngredients.TabIndex = 6;
            this.dgvRecipeIngredients.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRecipeIngredients_CellContentClick);
            // 
            // btnAddRecipe
            // 
            this.btnAddRecipe.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnAddRecipe.BackColor = System.Drawing.Color.Maroon;
            this.btnAddRecipe.BackgroundImage = global::Masterchef.Properties.Resources.abscolorful_vector_fluid_design_background_8;
            this.btnAddRecipe.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Italic);
            this.btnAddRecipe.Location = new System.Drawing.Point(788, 225);
            this.btnAddRecipe.Name = "btnAddRecipe";
            this.btnAddRecipe.Size = new System.Drawing.Size(238, 43);
            this.btnAddRecipe.TabIndex = 7;
            this.btnAddRecipe.Text = "Add recipe";
            this.btnAddRecipe.UseVisualStyleBackColor = false;
            // 
            // cmbIngredientSelect
            // 
            this.cmbIngredientSelect.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cmbIngredientSelect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(5)))), ((int)(((byte)(31)))));
            this.cmbIngredientSelect.FormattingEnabled = true;
            this.cmbIngredientSelect.Location = new System.Drawing.Point(646, 40);
            this.cmbIngredientSelect.Name = "cmbIngredientSelect";
            this.cmbIngredientSelect.Size = new System.Drawing.Size(100, 24);
            this.cmbIngredientSelect.TabIndex = 8;
            // 
            // txtRequiredQuantity
            // 
            this.txtRequiredQuantity.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtRequiredQuantity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(5)))), ((int)(((byte)(31)))));
            this.txtRequiredQuantity.Location = new System.Drawing.Point(646, 111);
            this.txtRequiredQuantity.Name = "txtRequiredQuantity";
            this.txtRequiredQuantity.Size = new System.Drawing.Size(100, 22);
            this.txtRequiredQuantity.TabIndex = 9;
            // 
            // rqrQuantity
            // 
            this.rqrQuantity.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.rqrQuantity.AutoSize = true;
            this.rqrQuantity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(1)))), ((int)(((byte)(12)))));
            this.rqrQuantity.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Italic);
            this.rqrQuantity.Location = new System.Drawing.Point(413, 109);
            this.rqrQuantity.Name = "rqrQuantity";
            this.rqrQuantity.Size = new System.Drawing.Size(154, 24);
            this.rqrQuantity.TabIndex = 11;
            this.rqrQuantity.Text = "Required Quantity";
            this.rqrQuantity.Click += new System.EventHandler(this.rqrQuantity_Click);
            // 
            // ingSelect
            // 
            this.ingSelect.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.ingSelect.AutoSize = true;
            this.ingSelect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(1)))), ((int)(((byte)(12)))));
            this.ingSelect.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Italic);
            this.ingSelect.Location = new System.Drawing.Point(413, 40);
            this.ingSelect.Name = "ingSelect";
            this.ingSelect.Size = new System.Drawing.Size(143, 24);
            this.ingSelect.TabIndex = 12;
            this.ingSelect.Text = "Select Ingredient";
            this.ingSelect.Click += new System.EventHandler(this.ingSelect_Click);
            // 
            // btnAddIngredientToGrid
            // 
            this.btnAddIngredientToGrid.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnAddIngredientToGrid.BackColor = System.Drawing.Color.Maroon;
            this.btnAddIngredientToGrid.BackgroundImage = global::Masterchef.Properties.Resources.abscolorful_vector_fluid_design_background_8;
            this.btnAddIngredientToGrid.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Italic);
            this.btnAddIngredientToGrid.Location = new System.Drawing.Point(788, 40);
            this.btnAddIngredientToGrid.Name = "btnAddIngredientToGrid";
            this.btnAddIngredientToGrid.Size = new System.Drawing.Size(136, 94);
            this.btnAddIngredientToGrid.TabIndex = 10;
            this.btnAddIngredientToGrid.Text = "Add  To  List";
            this.btnAddIngredientToGrid.UseVisualStyleBackColor = false;
            this.btnAddIngredientToGrid.Click += new System.EventHandler(this.btnAddIngredientToGrid_Click_1);
            // 
            // FormRecipeManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(69)))), ((int)(((byte)(1)))), ((int)(((byte)(12)))));
            this.BackgroundImage = global::Masterchef.Properties.Resources.abscolorful_vector_fluid_design_background_8;
            this.ClientSize = new System.Drawing.Size(1159, 490);
            this.Controls.Add(this.ingSelect);
            this.Controls.Add(this.rqrQuantity);
            this.Controls.Add(this.btnAddIngredientToGrid);
            this.Controls.Add(this.txtRequiredQuantity);
            this.Controls.Add(this.cmbIngredientSelect);
            this.Controls.Add(this.btnAddRecipe);
            this.Controls.Add(this.dgvRecipeIngredients);
            this.Controls.Add(this.txtInstructions);
            this.Controls.Add(this.txtPrepTime);
            this.Controls.Add(this.lblInstructions);
            this.Controls.Add(this.lblTime);
            this.Controls.Add(this.txtRecipeName);
            this.Controls.Add(this.lblRecipeName);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormRecipeManagement";
            this.Text = "FormRecipeManagement";
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecipeIngredients)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRecipeName;
        private System.Windows.Forms.TextBox txtRecipeName;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Label lblInstructions;
        private System.Windows.Forms.TextBox txtPrepTime;
        private System.Windows.Forms.TextBox txtInstructions;
        private System.Windows.Forms.DataGridView dgvRecipeIngredients;
        private System.Windows.Forms.Button btnAddRecipe;
        private System.Windows.Forms.ComboBox cmbIngredientSelect;
        private System.Windows.Forms.TextBox txtRequiredQuantity;
        private System.Windows.Forms.Button btnAddIngredientToGrid;
        private System.Windows.Forms.Label rqrQuantity;
        private System.Windows.Forms.Label ingSelect;
    }
}