namespace Masterchef
{
    partial class FormMainMenu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMainMenu));
            this.dgvInventory = new System.Windows.Forms.DataGridView();
            this.btnDeleteSelected = new System.Windows.Forms.Button();
            this.grpInventoryControl = new System.Windows.Forms.GroupBox();
            this.btnAddOrUpdate = new System.Windows.Forms.Button();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.cmbIngredientSelect = new System.Windows.Forms.ComboBox();
            this.lblSelectIngredient = new System.Windows.Forms.Label();
            this.btnSuggestRecipe = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnRecipeManagement = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventory)).BeginInit();
            this.grpInventoryControl.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvInventory
            // 
            this.dgvInventory.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvInventory.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(172)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.dgvInventory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInventory.GridColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dgvInventory.Location = new System.Drawing.Point(64, 167);
            this.dgvInventory.Name = "dgvInventory";
            this.dgvInventory.RowHeadersWidth = 51;
            this.dgvInventory.RowTemplate.Height = 24;
            this.dgvInventory.Size = new System.Drawing.Size(922, 548);
            this.dgvInventory.TabIndex = 0;
            this.dgvInventory.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvInventory_CellContentClick);
            // 
            // btnDeleteSelected
            // 
            this.btnDeleteSelected.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnDeleteSelected.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnDeleteSelected.Image = global::Masterchef.Properties.Resources.b793add1_6e68_4f7e_975b_d8b790ecf01c;
            this.btnDeleteSelected.Location = new System.Drawing.Point(64, 731);
            this.btnDeleteSelected.Name = "btnDeleteSelected";
            this.btnDeleteSelected.Size = new System.Drawing.Size(922, 87);
            this.btnDeleteSelected.TabIndex = 1;
            this.btnDeleteSelected.Text = "Delete Selected Ingredient";
            this.btnDeleteSelected.UseVisualStyleBackColor = true;
            // 
            // grpInventoryControl
            // 
            this.grpInventoryControl.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.grpInventoryControl.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("grpInventoryControl.BackgroundImage")));
            this.grpInventoryControl.Controls.Add(this.btnAddOrUpdate);
            this.grpInventoryControl.Controls.Add(this.txtQuantity);
            this.grpInventoryControl.Controls.Add(this.lblQuantity);
            this.grpInventoryControl.Controls.Add(this.cmbIngredientSelect);
            this.grpInventoryControl.Controls.Add(this.lblSelectIngredient);
            this.grpInventoryControl.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Italic);
            this.grpInventoryControl.Location = new System.Drawing.Point(992, 167);
            this.grpInventoryControl.Name = "grpInventoryControl";
            this.grpInventoryControl.Size = new System.Drawing.Size(843, 548);
            this.grpInventoryControl.TabIndex = 2;
            this.grpInventoryControl.TabStop = false;
            this.grpInventoryControl.Text = "Control Inverntory";
            this.grpInventoryControl.Enter += new System.EventHandler(this.grpInventoryControl_Enter);
            // 
            // btnAddOrUpdate
            // 
            this.btnAddOrUpdate.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Italic);
            this.btnAddOrUpdate.Image = global::Masterchef.Properties.Resources.b793add1_6e68_4f7e_975b_d8b790ecf01c;
            this.btnAddOrUpdate.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnAddOrUpdate.Location = new System.Drawing.Point(118, 273);
            this.btnAddOrUpdate.Name = "btnAddOrUpdate";
            this.btnAddOrUpdate.Size = new System.Drawing.Size(383, 40);
            this.btnAddOrUpdate.TabIndex = 4;
            this.btnAddOrUpdate.Text = "Add / Update";
            this.btnAddOrUpdate.UseVisualStyleBackColor = true;
            this.btnAddOrUpdate.Click += new System.EventHandler(this.btnAddOrUpdate_Click);
            // 
            // txtQuantity
            // 
            this.txtQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtQuantity.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Italic);
            this.txtQuantity.Location = new System.Drawing.Point(360, 169);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(141, 32);
            this.txtQuantity.TabIndex = 3;
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Italic);
            this.lblQuantity.Image = global::Masterchef.Properties.Resources.b793add1_6e68_4f7e_975b_d8b790ecf01c;
            this.lblQuantity.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lblQuantity.Location = new System.Drawing.Point(115, 169);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(90, 24);
            this.lblQuantity.TabIndex = 2;
            this.lblQuantity.Text = "Quantity :";
            // 
            // cmbIngredientSelect
            // 
            this.cmbIngredientSelect.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Italic);
            this.cmbIngredientSelect.FormattingEnabled = true;
            this.cmbIngredientSelect.Location = new System.Drawing.Point(360, 68);
            this.cmbIngredientSelect.Name = "cmbIngredientSelect";
            this.cmbIngredientSelect.Size = new System.Drawing.Size(141, 32);
            this.cmbIngredientSelect.TabIndex = 1;
            this.cmbIngredientSelect.SelectedIndexChanged += new System.EventHandler(this.cmbIngredientSelect_SelectedIndexChanged);
            // 
            // lblSelectIngredient
            // 
            this.lblSelectIngredient.AutoSize = true;
            this.lblSelectIngredient.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Italic);
            this.lblSelectIngredient.Image = global::Masterchef.Properties.Resources.b793add1_6e68_4f7e_975b_d8b790ecf01c;
            this.lblSelectIngredient.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lblSelectIngredient.Location = new System.Drawing.Point(115, 76);
            this.lblSelectIngredient.Name = "lblSelectIngredient";
            this.lblSelectIngredient.Size = new System.Drawing.Size(161, 24);
            this.lblSelectIngredient.TabIndex = 0;
            this.lblSelectIngredient.Text = "Choose Ingredient :";
            // 
            // btnSuggestRecipe
            // 
            this.btnSuggestRecipe.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSuggestRecipe.BackgroundImage = global::Masterchef.Properties.Resources.b793add1_6e68_4f7e_975b_d8b790ecf01c;
            this.btnSuggestRecipe.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Italic);
            this.btnSuggestRecipe.Image = global::Masterchef.Properties.Resources.b793add1_6e68_4f7e_975b_d8b790ecf01c;
            this.btnSuggestRecipe.Location = new System.Drawing.Point(992, 731);
            this.btnSuggestRecipe.Name = "btnSuggestRecipe";
            this.btnSuggestRecipe.Size = new System.Drawing.Size(276, 87);
            this.btnSuggestRecipe.TabIndex = 3;
            this.btnSuggestRecipe.Text = "Suggest Recipe";
            this.btnSuggestRecipe.UseVisualStyleBackColor = true;
            this.btnSuggestRecipe.Click += new System.EventHandler(this.btnSuggestRecipe_Click_1);
            // 
            // btnReports
            // 
            this.btnReports.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnReports.BackgroundImage = global::Masterchef.Properties.Resources.b793add1_6e68_4f7e_975b_d8b790ecf01c;
            this.btnReports.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Italic);
            this.btnReports.Image = global::Masterchef.Properties.Resources.b793add1_6e68_4f7e_975b_d8b790ecf01c;
            this.btnReports.ImageAlign = System.Drawing.ContentAlignment.TopRight;
            this.btnReports.Location = new System.Drawing.Point(1618, 731);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(217, 87);
            this.btnReports.TabIndex = 4;
            this.btnReports.Text = "Reports";
            this.btnReports.UseVisualStyleBackColor = true;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click_1);
            // 
            // btnRecipeManagement
            // 
            this.btnRecipeManagement.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnRecipeManagement.BackgroundImage = global::Masterchef.Properties.Resources.b793add1_6e68_4f7e_975b_d8b790ecf01c;
            this.btnRecipeManagement.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Italic);
            this.btnRecipeManagement.Image = global::Masterchef.Properties.Resources.b793add1_6e68_4f7e_975b_d8b790ecf01c;
            this.btnRecipeManagement.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnRecipeManagement.Location = new System.Drawing.Point(1274, 731);
            this.btnRecipeManagement.Name = "btnRecipeManagement";
            this.btnRecipeManagement.Size = new System.Drawing.Size(338, 87);
            this.btnRecipeManagement.TabIndex = 5;
            this.btnRecipeManagement.Text = "Recipe Management";
            this.btnRecipeManagement.UseVisualStyleBackColor = true;
            this.btnRecipeManagement.Click += new System.EventHandler(this.btnRecipeManagement_Click_1);
            // 
            // FormMainMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Masterchef.Properties.Resources.b793add1_6e68_4f7e_975b_d8b790ecf01c;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1869, 884);
            this.Controls.Add(this.btnRecipeManagement);
            this.Controls.Add(this.btnReports);
            this.Controls.Add(this.btnSuggestRecipe);
            this.Controls.Add(this.grpInventoryControl);
            this.Controls.Add(this.btnDeleteSelected);
            this.Controls.Add(this.dgvInventory);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(1887, 931);
            this.Name = "FormMainMenu";
            this.Text = "MasterChef Main Menu";
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventory)).EndInit();
            this.grpInventoryControl.ResumeLayout(false);
            this.grpInventoryControl.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnAddOrUpdate;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.ComboBox cmbIngredientSelect;
        private System.Windows.Forms.Label lblSelectIngredient;
        private System.Windows.Forms.DataGridView dgvInventory;
        private System.Windows.Forms.Button btnDeleteSelected;
        private System.Windows.Forms.GroupBox grpInventoryControl;
        private System.Windows.Forms.Button btnSuggestRecipe;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnRecipeManagement;
    }
}