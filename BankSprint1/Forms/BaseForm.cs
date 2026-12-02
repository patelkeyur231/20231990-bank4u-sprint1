using System.Drawing;
using System.Windows.Forms;

namespace BankSprint1.Forms
{
    /// <summary>
    /// Sprint 3, Task 4: shared base class for every Form in the application.
    /// Before this class existed, CustomerForm and ManageCustomersForm each had
    /// their own copy of the exact same navy header panel and title label code -
    /// any branding change (a new colour, a new font) would have meant editing
    /// every single Form by hand. Now that logic lives in one place, and every
    /// Form in BankSprint1 inherits from BaseForm instead of directly from
    /// System.Windows.Forms.Form, which is what Visual Inheritance means in
    /// practice: a change made here is picked up by every Form automatically.
    /// </summary>
    public class BaseForm : Form
    {
        /// <summary>The navy bar docked across the top of simple dialog Forms.</summary>
        protected Panel panelHeader;

        /// <summary>The bold, gold title label shown inside panelHeader.</summary>
        protected Label lblFormTitle;

        /// <summary>
        /// Used by the simple dialog Forms (CustomerForm, ManageCustomersForm,
        /// TransferForm, AddAccountForm) that only need a plain title bar.
        /// Builds the shared navy header here, before the derived Form's own
        /// InitializeComponent() runs, so none of those Forms needs to build
        /// this panel itself any more.
        /// </summary>
        /// <param name="headerTitle">The title text shown in the header bar, e.g. "Add Customer".</param>
        protected BaseForm(string headerTitle)
        {
            BuildHeader(headerTitle);
            BackColor = Color.WhiteSmoke;
        }

        /// <summary>
        /// Used only by MainForm, which builds its own richer header (including
        /// the company logo image) instead of the plain title-only header every
        /// other Form uses. Every Form still shares the same WhiteSmoke page
        /// background from here either way.
        /// </summary>
        protected BaseForm()
        {
            BackColor = Color.WhiteSmoke;
        }

        private void BuildHeader(string headerTitle)
        {
            panelHeader = new Panel();
            lblFormTitle = new Label();

            panelHeader.SuspendLayout();

            panelHeader.BackColor = Color.Navy;
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Height = 60;
            panelHeader.Name = "panelHeader";
            panelHeader.Controls.Add(lblFormTitle);

            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFormTitle.ForeColor = Color.Goldenrod;
            lblFormTitle.Location = new Point(20, 14);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Text = headerTitle;

            Controls.Add(panelHeader);

            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
        }
    }
}
