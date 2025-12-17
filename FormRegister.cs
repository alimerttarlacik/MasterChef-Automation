using Masterchef.DataAccess;
using System;
using System.Windows.Forms;
using System.Data.SQLite; // Necessary for handling specific SQLite exceptions

namespace Masterchef
{
    /// <summary>
    /// This form handles the registration of a new user into the application.
    /// It captures the username and password and interacts with the database layer.
    /// </summary>
    public partial class FormRegister : Form
    {
        // Data Access Object (DAO) for user registration and database interaction
        private readonly InventoryRepository _inventoryRepository = new InventoryRepository();

        /// <summary>
        /// Constructor: Initializes the form components and sets up event handlers.
        /// </summary>
        public FormRegister()
        {
            InitializeComponent();

            // --- Event Wiring ---
            // Connect the Register and Back buttons to their respective handler methods
            btnRegister.Click += BtnRegister_Click;
            btnBackToLogin.Click += BtnBackToLogin_Click;

            this.Text = "New User Registration"; // Set a clear title for the window
        }

        /// <summary>
        /// Handles the main registration attempt when the 'Register' button is clicked.
        /// Performs client-side validation before attempting database insertion.
        /// </summary>
        private void BtnRegister_Click(object sender, EventArgs e)
        {
            // Retrieve and sanitize inputs
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // --- 1. Basic Input Validation (Non-empty check) ---
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Username and password must be entered.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // NOTE ON SECURITY: In a production environment, the password MUST be hashed 
            // (e.g., using BCrypt or similar secure algorithms) before saving it to the database.
            try
            {
                // 2. Attempt to register the user in the database
                // The password currently goes into the DB as plain text for functional simplicity.
                _inventoryRepository.RegisterUser(username, password, "User");

                // 3. Success Notification
                MessageBox.Show($"Registration successful for user: {username}! You can now login.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Close the registration form to return control to the Login screen
                this.Close();
            }
            // 4. Specific Error Handling: Catching duplicate username attempts
            catch (SQLiteException ex) when (ex.Message.Contains("UNIQUE constraint failed: Users.Username"))
            {
                // This exception occurs if the username is already present in the Users table (due to a unique constraint)
                MessageBox.Show("This username is already taken. Please choose another one.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            // 5. Generic Error Handling
            catch (Exception ex)
            {
                // Catch any other unexpected database or system errors
                MessageBox.Show("An unexpected error occurred during registration: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Closes the registration form, typically returning the user to the Login screen.
        /// </summary>
        private void BtnBackToLogin_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // --- Event Handlers (Kept for Designer Compatibility) ---

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            // Intentionally left empty. Focus input validation on button click for better control.
        }

        private void lblUsername_Click(object sender, EventArgs e)
        {
            // Intentionally left empty. Placeholder for label interaction.
        }
    }
}