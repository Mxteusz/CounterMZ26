using CounterMZ26.Models;

namespace CounterMZ26
{
    public partial class MainPage : ContentPage
    {
        private List<CounterModel> _counters = new();

        public MainPage()
        {
            InitializeComponent();
            LoadCounters();
        }

        private void LoadCounters()
        {
            if (_counters.Count == 0)
            {
                _counters.Add(new CounterModel
                {
                    Name = "Licznik 1",
                    Value = 0
                });
            }

            RefreshUI();
        }

        private void RefreshUI()
        {
            CountersStack.Children.Clear();

            foreach (var counter in _counters)
            {
                var view = new CounterView(counter);
                CountersStack.Children.Add(view);
            }
        }

        private async void OnAddCounterClicked(object sender, EventArgs e)
        {
            string name = await DisplayPromptAsync("Nowy licznik", "Podaj nazwę licznika:");
            if (string.IsNullOrWhiteSpace(name)) return;

            var newCounter = new CounterModel
            {
                Name = name,
                Value = 0 
            };

            _counters.Add(newCounter);
            RefreshUI();
        }
    }
}
