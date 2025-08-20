namespace Example
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object sender, EventArgs e)
        {
            count++;

            if (count == 1)
                CounterBtn.Text = $"Clicked {count} time";
            else
                CounterBtn.Text = $"Clicked {count} times";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }

        private void OnCounterClicked1(object sender, EventArgs e)
        {
            count++;

            if (count == 1)
                Rotulo1.Text = $"Oi Diogo,seja bem-vindo. Voce clicou {count} vez"; 
            else
                Rotulo1.Text = $"Oi Diogo,seja bem-vindo. Voce clicou {count} vezes";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }


       }
    }

