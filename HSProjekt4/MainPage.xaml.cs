namespace HSProjekt4
{
    public partial class MainPage : ContentPage
    {
        private int counter = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnPlusClicked(object sender, EventArgs e)
        {
            counter++;
            CounterLabel.Text = counter.ToString();
        }

        private void OnMinusClicked(object sender, EventArgs e)
        {
            counter--;
            CounterLabel.Text = counter.ToString();
        }
    }
}
