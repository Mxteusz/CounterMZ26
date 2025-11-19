using CounterMZ26.Models;

namespace CounterMZ26
{
    public partial class CounterView : ContentView
    {
        private CounterModel _model;

        public CounterView(CounterModel model)
        {
            InitializeComponent();
            _model = model;

            CounterName.Text = _model.Name;
            CounterValue.Text = _model.Value.ToString();
        }

        private void OnPlusClicked(object sender, EventArgs e)
        {
            _model.Value++;
            CounterValue.Text = _model.Value.ToString();
        }

        private void OnMinusClicked(object sender, EventArgs e)
        {
            _model.Value--;
            CounterValue.Text = _model.Value.ToString();
        }
    }
}
