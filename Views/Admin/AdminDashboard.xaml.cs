using System.Windows.Controls;

namespace OtfhaLoanSystem.Views.Admin
{
    public partial class AdminDashboard : UserControl
    {
        public AdminDashboard()
        {
            InitializeComponent();

            // Connect Sidebar to the main Frame
            SidebarControl.MainFrame = MainFrame;

            // Load Dashboard home page on startup
            MainFrame.Navigate(new DashboardHome());
        }
    }
}
