using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Masterchef.DataAccess;
using Masterchef.DataAccess.Models; // Access to data models (e.g., Ingredient)

namespace Masterchef
{
    /// <summary>
    /// The main application screen allowing the user to manage their inventory and navigate to other modules.
    /// </summary>
    public partial class FormMainMenu : Form
    {
        // Class-level variables and data access objects (DAOs)
        private readonly int _currentUserID;
        private readonly InventoryRepository _inventoryRepository = new InventoryRepository();

        /// <summary>
        /// Constructor: Initializes the main form and sets up user context.
        /// </summary>
        /// <param name="userID">The ID of the user currently logged in.</param>
        public FormMainMenu(int userID)
        {
            // Maximizes the form window for a better user experience
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();

            _currentUserID = userID;
            this.Text = $"Masterchef Main Menu (User ID: {_currentUserID})"; // Display current user ID in the title

            // --- Event Wiring (Connecting Button Clicks to Methods) ---

            // Core Inventory CRUD buttons
            this.FormClosed += FormMainMenu_FormClosed;
            btnAddOrUpdate.Click += btnAddOrUpdate_Click;
            btnDeleteSelected.Click += btnDeleteSelected_Click;

            // Note: Menu navigation buttons (SuggestRecipe, Management, Reports) 
            // are assumed to be connected via their _1 suffixed methods 
            // (e.g., btnSuggestRecipe_Click_1) either here or in the Designer.cs file.

            // 🛑 CRITICAL FIX WIRING: Attaching the TextChanged event handler. 
            // This is done explicitly here to ensure we can detach/reattach it later 
            // to prevent the 'Quantity should be positive' error after a successful update.
            this.txtQuantity.TextChanged += new System.EventHandler(this.txtQuantity_TextChanged);

            // --- Initial Data Loading ---
            LoadIngredientSelectionBox(); // Populates the dropdown list for adding items
            LoadUserInventory();          // Displays the user's current inventory
        }

        #region Data Loading Methods (READ)

        /// <summary>
        /// Retrieves the user's current inventory from the database and binds it to the DataGridView.
        /// Also handles DataGridView column formatting (visibility and display names).
        /// </summary>
        private void LoadUserInventory()
        {
            try
            {
                DataTable inventoryTable = _inventoryRepository.GetInventoryByUserID(_currentUserID);
                dgvInventory.DataSource = inventoryTable;

                // Set user-friendly English headers for the DataGridView columns
                if (dgvInventory.Columns.Contains("InventoryID"))
                    dgvInventory.Columns["InventoryID"].HeaderText = "Inventory ID";
                if (dgvInventory.Columns.Contains("ItemName"))
                    dgvInventory.Columns["ItemName"].HeaderText = "Ingredient Name";
                if (dgvInventory.Columns.Contains("Quantity"))
                    dgvInventory.Columns["Quantity"].HeaderText = "Quantity";
                if (dgvInventory.Columns.Contains("Unit"))
                    dgvInventory.Columns["Unit"].HeaderText = "Unit";

                // Hide technical columns
                if (dgvInventory.Columns.Contains("UserID"))
                    dgvInventory.Columns["UserID"].Visible = false;
                if (dgvInventory.Columns.Contains("IngredientID"))
                    dgvInventory.Columns["IngredientID"].Visible = false;

                // Adjust DataGridView appearance for better readability
                dgvInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvInventory.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                dgvInventory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

                this.Text = $"Masterchef Main Menu (Total {inventoryTable.Rows.Count} Inventory Items)";
            }
            catch (Exception ex)
            {
                // Display error if data retrieval fails
                MessageBox.Show("An error occurred while loading inventory: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Fetches all available ingredients and populates the ComboBox for ingredient selection.
        /// </summary>
        private void LoadIngredientSelectionBox()
        {
            try
            {
                DataTable ingredients = _inventoryRepository.GetAllIngredientsForSelection();

                cmbIngredientSelect.DataSource = ingredients;

                // Define which column provides the display text and which provides the actual value (ID)
                cmbIngredientSelect.DisplayMember = "Name";
                cmbIngredientSelect.ValueMember = "IngredientID";

                // Select the first item by default
                if (cmbIngredientSelect.Items.Count > 0)
                    cmbIngredientSelect.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading ingredient selection: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Inventory CRUD Operations (CREATE/UPDATE/DELETE)

        private void btnAddOrUpdate_Click(object sender, EventArgs e)
        {
            HandleInventoryAddOrUpdate();
        }

        /// <summary>
        /// Handles adding a new ingredient or updating the quantity of an existing one.
        /// Contains input validation checks.
        /// </summary>
        private void HandleInventoryAddOrUpdate()
        {
            // --- 1. Validation Checks ---

            if (cmbIngredientSelect.SelectedValue == null)
            {
                MessageBox.Show("Please choose an ingredient.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Safely convert the selected IngredientID
            if (!int.TryParse(cmbIngredientSelect.SelectedValue.ToString(), out int ingredientID))
            {
                MessageBox.Show("Couldn't access ingredient ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate that quantity is a positive number
            string quantityText = txtQuantity.Text.Trim();
            if (!double.TryParse(quantityText, out double quantity) || quantity <= 0)
            {
                // This is the error message the user was facing repeatedly.
                MessageBox.Show("Quantity should be a positive value.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // --- 2. Database Operation ---
                _inventoryRepository.SaveUserInventory(_currentUserID, ingredientID, quantity);

                string itemName = cmbIngredientSelect.Text;
                MessageBox.Show($"Quantity for {itemName} has been updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh the list to show the updated inventory
                LoadUserInventory();

                // 🛑 CRITICAL FIX START: Temporarily disable TextChanged to prevent error on Clear()

                // 1. Detach the TextChanged handler to stop immediate validation on text change
                this.txtQuantity.TextChanged -= new System.EventHandler(this.txtQuantity_TextChanged);

                // 2. Clear the input box (safe now)
                txtQuantity.Clear();

                // 3. Re-attach the TextChanged handler
                this.txtQuantity.TextChanged += new System.EventHandler(this.txtQuantity_TextChanged);

                // 4. Shift focus away from the empty text box
                cmbIngredientSelect.Focus();

                // 🛑 CRITICAL FIX END

            }
            catch (Exception ex)
            {
                // Generic error handling for database failures
                MessageBox.Show("An error occurred while updating inventory: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteSelected_Click(object sender, EventArgs e)
        {
            DeleteSelectedInventoryItem();
        }

        /// <summary>
        /// Deletes the currently selected ingredient item from the user's inventory.
        /// Includes confirmation and necessary checks.
        /// </summary>
        private void DeleteSelectedInventoryItem()
        {
            // Check if any row is selected
            if (dgvInventory.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please choose an inventory item to remove.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow selectedRow = dgvInventory.SelectedRows[0];

            // Safety check for critical column existence
            if (!dgvInventory.Columns.Contains("IngredientID"))
            {
                MessageBox.Show("Error: 'IngredientID' column not found.", "Critical Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Safely retrieve the IDs and names from the selected row
            if (selectedRow.Cells["IngredientID"].Value == DBNull.Value || selectedRow.Cells["IngredientID"].Value == null)
            {
                MessageBox.Show("Couldn't find ID on selected row.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int ingredientID = Convert.ToInt32(selectedRow.Cells["IngredientID"].Value);
            string itemName = selectedRow.Cells["ItemName"].Value.ToString();

            // Confirmation message before deletion
            DialogResult result = MessageBox.Show($"Are you sure you want to delete '{itemName}', chef? ",
                                                 "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    _inventoryRepository.DeleteUserInventoryItem(_currentUserID, ingredientID);
                    MessageBox.Show("Ingredient removed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUserInventory(); // Refresh the display list
                }
                catch (Exception ex)
                {
                    // Exception handling for deletion failure
                    MessageBox.Show("An error occurred while deleting: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion

        #region Module Navigation (Menu Buttons)

        // These methods were created initially but are now handled by their suffixed counterparts (_1) 
        // to prevent duplicate message boxes. Their content remains empty as per requirement.

        private void btnSuggestRecipe_Click(object sender, EventArgs e)
        {
        }

        private void btnRecipeManagement_Click(object sender, EventArgs e)
        {
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
        }

        #endregion

        // --- Application Control ---

        /// <summary>
        /// Ensures the application fully exits when the main form is closed.
        /// </summary>
        private void FormMainMenu_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        // --- Actual Navigation Methods (Connected to Buttons) ---

        private void btnSuggestRecipe_Click_1(object sender, EventArgs e)
        {
            // Opens the recipe suggestion form modally (user must close it to return)
            FormRecipeSuggestions suggestionForm = new FormRecipeSuggestions(_currentUserID);
            suggestionForm.ShowDialog();
        }

        private void btnReports_Click_1(object sender, EventArgs e)
        {
            // Opens the reports form modally
            FormReports reportsForm = new FormReports();
            reportsForm.ShowDialog();
        }

        private void btnRecipeManagement_Click_1(object sender, EventArgs e)
        {
            // Opens the recipe management form modally
            FormRecipeManagement recipeForm = new FormRecipeManagement();
            recipeForm.ShowDialog();
        }

        // --- Event Handler Methods (Kept for Designer Compatibility) ---

        private void grpInventoryControl_Enter(object sender, EventArgs e) { }
        private void dgvInventory_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void cmbIngredientSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Intentionally left empty. Can be used for dynamic quantity adjustments if needed.
        }

        /// <summary>
        /// Event handler for the Quantity text box (TextChanged).
        /// This is the method that caused the repetitive validation error. 
        /// It is left empty, but its presence is mandatory for the fix (detaching/reattaching).
        /// </summary>
        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            // Intentionally left empty. Validation is handled explicitly in btnAddOrUpdate_Click.
        }
    }
}