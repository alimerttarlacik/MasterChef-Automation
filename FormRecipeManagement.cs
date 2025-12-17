using System;
using System.Data;
using System.Windows.Forms;
using Masterchef.DataAccess;
using System.Linq; // Required for LINQ extensions (e.g., FirstOrDefault, AsEnumerable)
using System.Drawing; // Required to use the Color class

namespace Masterchef
{
    /// <summary>
    /// This form is dedicated to adding new recipes to the application database.
    /// It allows users to define the recipe's metadata (name, time, instructions) 
    /// and dynamically build the required ingredient list.
    /// </summary>
    public partial class FormRecipeManagement : Form
    {
        // Data Access Repositories
        private readonly InventoryRepository _inventoryRepository = new InventoryRepository();
        private readonly RecipeRepository _recipeRepository = new RecipeRepository();

        // This temporary DataTable holds the list of ingredients being added to the new recipe.
        // It serves as the data source for the dgvRecipeIngredients DataGrid.
        private DataTable _tempRecipeIngredientsTable;

        /// <summary>
        /// Constructor: Initializes the form, sets up transparency, and connects event handlers.
        /// </summary>
        public FormRecipeManagement()
        {
            InitializeComponent();

            // --- UX Improvement: Setting Controls to be Transparent ---

            // Setting background to Transparent is necessary if the form has a custom background image.

            // 1. Making buttons transparent
            btnAddIngredientToGrid.BackColor = Color.Transparent;
            btnAddRecipe.BackColor = Color.Transparent;

            // 2. Making labels transparent (Using assumed control names)
            lblRecipeName.BackColor = Color.Transparent;
            lblTime.BackColor = Color.Transparent;
            lblInstructions.BackColor = Color.Transparent;
            ingSelect.BackColor = Color.Transparent;
            rqrQuantity.BackColor = Color.Transparent;

            // --- Event Wiring (Connecting Button Clicks to Methods) ---

            // Ensure the main buttons are wired up to the correct handler methods
            btnAddIngredientToGrid.Click += btnAddIngredientToGrid_Click;
            btnAddRecipe.Click += btnAddRecipe_Click;

            // --- Initial Data Setup ---
            LoadIngredientSelectionBox();
            SetupRecipeIngredientsGrid();

            this.Text = "Recipe Management"; // Set the window title
        }

        #region Data Loading and Grid Setup

        /// <summary>
        /// Populates the ingredient selection ComboBox by fetching all available raw ingredients from the DB.
        /// </summary>
        private void LoadIngredientSelectionBox()
        {
            try
            {
                // Reusing the method from the Inventory repository to get the list of ingredients
                DataTable ingredients = _inventoryRepository.GetAllIngredientsForSelection();

                cmbIngredientSelect.DataSource = ingredients;
                cmbIngredientSelect.DisplayMember = "Name";       // What the user sees
                cmbIngredientSelect.ValueMember = "IngredientID"; // The underlying data value

                if (cmbIngredientSelect.Items.Count > 0)
                    cmbIngredientSelect.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading ingredient list: " + ex.Message, "Error");
            }
        }

        /// <summary>
        /// Sets up the structure of the temporary DataTable that holds the ingredients 
        /// for the new recipe, and binds it to the DataGridView.
        /// </summary>
        private void SetupRecipeIngredientsGrid()
        {
            _tempRecipeIngredientsTable = new DataTable();

            // Columns needed for saving to the database (kept hidden from the user)
            _tempRecipeIngredientsTable.Columns.Add("IngredientID", typeof(int));
            _tempRecipeIngredientsTable.Columns.Add("RequiredQuantity", typeof(double));

            // Columns displayed to the user
            _tempRecipeIngredientsTable.Columns.Add("Malzeme Adı", typeof(string));
            _tempRecipeIngredientsTable.Columns.Add("Miktar", typeof(double));

            dgvRecipeIngredients.DataSource = _tempRecipeIngredientsTable;

            // Hide the internal IDs and quantities used for DB saving
            dgvRecipeIngredients.Columns["IngredientID"].Visible = false;
            dgvRecipeIngredients.Columns["RequiredQuantity"].Visible = false;

            // Set user-friendly English headers for the displayed columns
            dgvRecipeIngredients.Columns["Malzeme Adı"].HeaderText = "Ingredient Name";
            dgvRecipeIngredients.Columns["Miktar"].HeaderText = "Required Quantity";

            // Adjust DataGrid appearance
            dgvRecipeIngredients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecipeIngredients.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        }

        #endregion

        #region Adding Recipe Ingredients (To Temporary Grid)

        /// <summary>
        /// Handles the button click to add a selected ingredient and quantity to the temporary grid.
        /// Includes validation for quantity and duplicate entries.
        /// </summary>
        private void btnAddIngredientToGrid_Click(object sender, EventArgs e)
        {
            if (cmbIngredientSelect.SelectedValue == null) return;

            // 1. Input Validation and Parsing
            if (!int.TryParse(cmbIngredientSelect.SelectedValue.ToString(), out int ingredientID)) return;

            // Check if quantity is a valid positive number
            if (!double.TryParse(txtRequiredQuantity.Text, out double quantity) || quantity <= 0)
            {
                MessageBox.Show("Please enter a valid quantity.", "Warning");
                return;
            }

            string ingredientName = cmbIngredientSelect.Text;

            // 2. Duplicate Entry Check (Prevent adding the same ingredient twice)
            // Uses LINQ to check the underlying DataTable
            var existingRow = _tempRecipeIngredientsTable.AsEnumerable()
                                     .FirstOrDefault(row => row.Field<int>("IngredientID") == ingredientID);

            if (existingRow != null)
            {
                MessageBox.Show($"{ingredientName} is already added to the recipe! Delete the previous entry and add again.", "Warning");
                return;
            }

            // 3. Add to Temporary Table
            // Note: Two quantity columns are added. One (RequiredQuantity) for DB saving, 
            // the other (Miktar) for user display.
            _tempRecipeIngredientsTable.Rows.Add(ingredientID, quantity, ingredientName, quantity);

            // Clear the quantity input for the next item
            txtRequiredQuantity.Clear();
        }

        #endregion

        #region Save Recipe to Database (CREATE)

        /// <summary>
        /// Handles the process of saving the entire new recipe (metadata + ingredient list) 
        /// to the database. This involves multiple repository calls (Recipe and RecipeIngredients).
        /// </summary>
        private void btnAddRecipe_Click(object sender, EventArgs e)
        {
            // 1. Recipe Metadata Validation
            string name = txtRecipeName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Please enter a recipe name.", "Warning");
                return;
            }

            // Validate preparation time (must be a positive integer)
            if (!int.TryParse(txtPrepTime.Text, out int prepTime) || prepTime <= 0)
            {
                MessageBox.Show("Please enter a valid preparation time.", "Warning");
                return;
            }
            string instructions = txtInstructions.Text.Trim(); // Instructions can potentially be empty

            // Check if there are any ingredients added to the temporary list
            if (_tempRecipeIngredientsTable.Rows.Count == 0)
            {
                MessageBox.Show("You should add at least 1 ingredient to your new recipe.", "Warning");
                return;
            }

            try
            {
                // 2. Save the main Recipe record and retrieve the newly generated RecipeID
                int recipeID = _recipeRepository.AddRecipe(name, prepTime, instructions);

                if (recipeID > 0)
                {
                    // 3. Save Recipe Ingredients (Junction Table: RecipeIngredients)
                    foreach (DataRow row in _tempRecipeIngredientsTable.Rows)
                    {
                        int ingredientID = row.Field<int>("IngredientID");
                        double requiredQuantity = row.Field<double>("RequiredQuantity");

                        // Link the ingredient to the new recipe
                        _recipeRepository.AddRecipeIngredient(recipeID, ingredientID, requiredQuantity);
                    }

                    MessageBox.Show($"Recipe '{name}' has saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 4. Clear the form fields after successful save
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                // Catch any database or unexpected errors during the save process
                MessageBox.Show("Error has occured while saving recipe: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Clears all input fields and the temporary ingredient grid after a successful save.
        /// </summary>
        private void ClearForm()
        {
            txtRecipeName.Clear();
            txtPrepTime.Clear();
            txtInstructions.Clear();
            _tempRecipeIngredientsTable.Clear(); // Clears all rows from the grid
        }

        #endregion

        #region Unused Event Handlers (Kept for Designer Compatibility)

        // These methods are placeholders generated by the Visual Studio Designer 
        // and should remain, even if empty, to prevent compilation errors related to Designer.cs.

        private void btnAddIngredientToGrid_Click_1(object sender, EventArgs e)
        {
            // The main logic uses the non-suffixed method (btnAddIngredientToGrid_Click)
        }

        private void dgvRecipeIngredients_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void lblRecipeName_Click(object sender, EventArgs e)
        {
        }

        private void lblTime_Click(object sender, EventArgs e)
        {
        }

        private void lblInstructions_Click(object sender, EventArgs e)
        {
        }

        private void ingSelect_Click(object sender, EventArgs e)
        {
        }

        private void rqrQuantity_Click(object sender, EventArgs e)
        {
        }

        #endregion
    }
}