using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace FlowCheck.Views
{
    public partial class Navbar
    {
        private void SetActive(Button active)
        {
            foreach (var button in NavPanel.Children.OfType<Button>())
                button.Style = (Style)FindResource("NavButton");  
            active.Style = (Style)FindResource("NavButtonActive");  
        }

        public Navbar()
        {
            InitializeComponent();
            HomeButton.Click += (s, e) => SetActive(HomeButton);
            RoomsButton.Click += (s, e) => SetActive(RoomsButton);
            FlowersButton.Click += (s, e) => SetActive(FlowersButton);
            SchedulesButton.Click += (s, e) => SetActive(SchedulesButton);
            SetActive(HomeButton);
        }
    }
}
