using System;
using System.Data;
using System.Windows.Forms;
using Masterchef.DataAccess;

namespace Masterchef
{
    /// <summary>
    /// This form is dedicated to displaying various statistical reports generated from the recipe data.
    /// The initial report shows the most frequently used ingredients across all saved recipes.
    /// </summary>
    public partial class FormReports : Form
    {
        // Data Access Object (DAO) for retrieving recipe-related reports.
        private readonly RecipeRepository _recipeRepository = new RecipeRepository();

        /// <summary>
        /// Constructor: Initializes the form components and sets up event handlers.
        /// </summary>
        public FormReports()
        {
            InitializeComponent();

            // Wire up the Load event handler
            this.Load += FormReports_Load;

            this.Text = "Chef Reports"; // Set the window title
        }

        /// <summary>
        /// Event handler triggered when the form first loads. Calls the method to load the main report.
        /// </summary>
        private void FormReports_Load(object sender, EventArgs e)
        {
            LoadMostUsedIngredientsReport();
        }

        /// <summary>
        /// Retrieves and displays the report detailing which ingredients are used in the most recipes.
        /// </summary>
        private void LoadMostUsedIngredientsReport()
        {
            try
            {
                // Call the repository method to fetch the ranked list of ingredients
                DataTable reportTable = _recipeRepository.GetMostUsedIngredients();

                // Bind the data to the DataGridView control
                dgvReports.DataSource = reportTable;

                // --- Configure DataGrid Headers for clarity and professional presentation (UX) ---

                if (dgvReports.Columns.Contains("IngredientName"))
                    dgvReports.Columns["IngredientName"].HeaderText = "Ingredient Name";

                if (dgvReports.Columns.Contains("RecipeCount"))
                    // This column shows how many recipes require this specific ingredient
                    dgvReports.Columns["RecipeCount"].HeaderText = "Recipes Used";

                if (dgvReports.Columns.Contains("TotalQuantityUsed"))
                    // This column shows the sum of required quantity across all recipes
                    dgvReports.Columns["TotalQuantityUsed"].HeaderText = "Total Quantity Used";

                // Ensure columns fit the DataGrid width
                dgvReports.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // The form title is already set in the constructor but is reaffirmed here
                this.Text = "Chef Reports";
            }
            catch (Exception ex)
            {
                // Display error if the report data retrieval fails
                MessageBox.Show("An error occurred while loading the report: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Placeholder for the CellContentClick event. Typically unused for read-only reports.
        /// </summary>
        private void dgvReports_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Intentionally left empty
        }
    }
}