using System.Windows;

namespace CMCSPrototype
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OpenLecturer(object sender, RoutedEventArgs e)
        {
            LecturerDashboard lecturerWin = new LecturerDashboard();
            lecturerWin.Show();
        }

        private void OpenCoordinator(object sender, RoutedEventArgs e)
        {
            CoordinatorDashboard coordWin = new CoordinatorDashboard();
            coordWin.Show();
        }

        private void OpenTracking(object sender, RoutedEventArgs e)
        {
            ClaimTracking trackWin = new ClaimTracking();
            trackWin.Show();
        }
    }
}