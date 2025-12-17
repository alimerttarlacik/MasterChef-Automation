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

namespace Masterchef
{
    /// <summary>
    /// Form1 serves as the main Login screen for user authentication.
    /// It handles user login validation and navigation to the main application menu.
    /// </summary>
    public partial class Form1 : Form
    {
        // Data Access Object (DAO) for interacting with user and inventory data in the database.
        private readonly InventoryRepository _inventoryRepository = new InventoryRepository();

        /// <summary>
        /// Constructor: Initializes the Login form components and wires up event handlers.
        /// </summary>
        public Form1()
        {
            InitializeComponent();

            this.Text = "Masterchef Login"; // Sets the window title

            // Wire up event handlers for the primary buttons
            btnLogin.Click += btnLogin_Click;
            btnRegister.Click += btnRegister_Click;
        }

        /// <summary>
        /// Handles the click event for the Login button.
        /// Attempts to authenticate the user against the database.
        /// </summary>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Retrieve and sanitize user input
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // NOTE ON SECURITY: In a production environment, the password should be hashed 
            // before being checked against the database hash (e.g., using BCrypt).
            // Here, it is used as plain text for simplicity.

            // 1. Authenticate the user and retrieve their unique UserID
            int userID = _inventoryRepository.AuthenticateUser(username, password);

            if (userID > 0)
            {
                // --- Authentication Successful ---

                MessageBox.Show($"Welcome, {username}!", "Entrance Granted", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 2. Open the Main Menu Form
                FormMainMenu mainMenu = new FormMainMenu(userID);

                mainMenu.Show(); // Display the main application interface
                this.Hide();     // Hide the current login form (it remains running in the background)
            }
            else
            {
                // --- Authentication Failed ---

                MessageBox.Show("Incorrect username or password.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Clear the password field and set focus back for quick re-entry
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        /// <summary>
        /// Handles the click event for the Register button.
        /// Opens the user registration form.
        /// </summary>
        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Create a new instance of the registration form
            FormRegister registerForm = new FormRegister();

            // Display the registration form modally (blocking interaction with the Login form)
            registerForm.ShowDialog();

            // After the Register form is closed, set focus back to the username field on the Login form
            txtUsername.Focus();
        }

        // --- Event Handlers (Currently unused but kept for Designer compatibility) ---

        private void Form1_Load(object sender, EventArgs e)
        {
            // Intentionally left empty. Can be used for initial form setup if needed.
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            // Intentionally left empty. Input validation should be done on button click (btnLogin_Click).
        }
    }
}