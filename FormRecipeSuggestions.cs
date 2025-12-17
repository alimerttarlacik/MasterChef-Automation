using Masterchef.DataAccess;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Text; // Required for StringBuilder, used to format missing ingredients list
using System.Linq; // LINQ is included in the original code, though not strictly used in this method

namespace Masterchef
{
    /// <summary>
    /// This form displays suggested recipes based on the current user's inventory.
    /// It highlights recipes that can be made immediately and allows users to view 
    /// instructions or missing ingredient details by clicking on columns.
    /// </summary>
    public partial class FormRecipeSuggestions : Form
    {
        private readonly int _currentUserID;
        private readonly RecipeRepository _recipeRepository = new RecipeRepository();

        /// <summary>
        /// Constructor: Initializes the form and sets the context for the current user.
        /// </summary>
        /// <param name="userID">The ID of the user whose inventory is used for suggestions.</param>
        public FormRecipeSuggestions(int userID)
        {
            InitializeComponent();
            _currentUserID = userID;

            // Wire up event handlers
            this.Load += FormRecipeSuggestions_Load;
            dgvSuggestions.CellClick += dgvSuggestions_CellClick;

            this.Text = $"Recipe Suggestions for User (ID: {_currentUserID})";
        }

        private void FormRecipeSuggestions_Load(object sender, EventArgs e)
        {
            LoadSuggestedRecipes();
        }

        /// <summary>
        /// Fetches the list of suggested recipes, binds them to the DataGrid, 
        /// and applies visual formatting (green rows for completely fulfillable recipes).
        /// </summary>
        private void LoadSuggestedRecipes()
        {
            try
            {
                DataTable suggestionsTable = _recipeRepository.GetSuggestedRecipes(_currentUserID);

                dgvSuggestions.DataSource = suggestionsTable;

                // --- DataGridView Visual Adjustments ---

                // 1. Ensure columns spread to fill the DataGridView width
                dgvSuggestions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // 2. Adjust row height automatically to fit content, especially for Instructions
                dgvSuggestions.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                // 3. Ensure column header height adjusts automatically
                dgvSuggestions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

                // --- Configure Headers (User Interface Text) ---
                if (dgvSuggestions.Columns.Contains("RecipeName")) dgvSuggestions.Columns["RecipeName"].HeaderText = "Recipe Name";
                if (dgvSuggestions.Columns.Contains("PreparationTime")) dgvSuggestions.Columns["PreparationTime"].HeaderText = "Time (min)";
                // Inform the user that this column is clickable
                if (dgvSuggestions.Columns.Contains("MissingIngredientCount")) dgvSuggestions.Columns["MissingIngredientCount"].HeaderText = "Missing Ingredients (Click)";
                if (dgvSuggestions.Columns.Contains("Instructions")) dgvSuggestions.Columns["Instructions"].HeaderText = "Instructions (Click)";


                // --- Conditional Row Coloring (Green for ready-to-make recipes) ---
                foreach (DataGridViewRow row in dgvSuggestions.Rows)
                {
                    object missingCountValue = row.Cells["MissingIngredientCount"].Value;

                    // Safely check and parse the missing count value
                    if (missingCountValue != null && missingCountValue != DBNull.Value && int.TryParse(missingCountValue.ToString(), out int missingCount))
                    {
                        if (missingCount == 0)
                        {
                            row.DefaultCellStyle.BackColor = Color.LightGreen; // Highlight recipes with 0 missing items
                            row.DefaultCellStyle.SelectionBackColor = Color.SeaGreen; // Maintain high contrast when selected
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading recipe suggestions: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Handles clicks on the DataGridView cells. Triggers two main actions:
        /// 1. Displaying cooking instructions.
        /// 2. Displaying a detailed list of missing ingredients.
        /// </summary>
        private void dgvSuggestions_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignore clicks on header rows
            if (e.RowIndex < 0) return;

            DataGridViewRow selectedRow = dgvSuggestions.Rows[e.RowIndex];
            string columnName = dgvSuggestions.Columns[e.ColumnIndex].Name;

            // Ensure RecipeID is available from the underlying DataTable for database queries
            int recipeID = Convert.ToInt32(selectedRow.Cells["RecipeID"].Value);
            string recipeName = selectedRow.Cells["RecipeName"].Value.ToString();


            if (columnName == "Instructions")
            {
                // --- 1. Instructions Column Logic ---
                object instructionsValue = selectedRow.Cells["Instructions"].Value;

                if (instructionsValue != null && instructionsValue != DBNull.Value)
                {
                    string instructions = instructionsValue.ToString();
                    MessageBox.Show(instructions, $"{recipeName} - Cooking Instructions", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No instructions found for this recipe.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else if (columnName == "MissingIngredientCount")
            {
                // --- 2. Missing Ingredient Count Column Logic ---

                // Retrieve the numerical count of missing ingredients
                int missingCount = Convert.ToInt32(selectedRow.Cells["MissingIngredientCount"].Value);

                if (missingCount == 0)
                {
                    // Recipe is ready to be made
                    MessageBox.Show($"Great! You have all the ingredients required for '{recipeName}'.", "Recipe is Ready!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    try
                    {
                        // Fetch the detailed list of missing items from the repository
                        DataTable missingTable = _recipeRepository.GetMissingIngredientsForRecipe(_currentUserID, recipeID);

                        // Build a formatted string for display in the MessageBox
                        StringBuilder sb = new StringBuilder();
                        sb.AppendLine($"Missing ingredients for '{recipeName}' ({missingCount} total missing):");
                        sb.AppendLine("------------------------------------------------------------------");
                        sb.AppendLine(string.Format("{0,-25} {1,-10} {2,-10} {3,-10}", "Ingredient", "Required", "Current", "Unit"));
                        sb.AppendLine("------------------------------------------------------------------");

                        foreach (DataRow row in missingTable.Rows)
                        {
                            string name = row["MissingIngredientName"].ToString();
                            double required = Convert.ToDouble(row["RequiredQuantity"]);
                            double current = Convert.ToDouble(row["CurrentQuantity"]);
                            string unit = row["Unit"].ToString();

                            // Format quantities to two decimal places (0.##) for clean display
                            sb.AppendLine(string.Format("{0,-25} {1,-10:0.##} {2,-10:0.##} {3,-10}", name, required, current, unit));
                        }

                        // Display the detailed list of missing ingredients
                        MessageBox.Show(sb.ToString(), $"Missing Ingredients for {recipeName}", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error loading missing ingredient details: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // --- Event Handler (Kept for Designer Compatibility) ---

        /// <summary>
        /// Placeholder for the CellContentClick event, which is usually not preferred over CellClick.
        /// </summary>
        private void dgvSuggestions_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Intentionally left empty
        }
    }
}