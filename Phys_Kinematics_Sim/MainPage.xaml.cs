using Phys_Kinematics_Sim.BusinessLogic;

namespace Phys_Kinematics_Sim;

public partial class MainPage : ContentPage
{
    Ball _ball;
    Image _coiled;
    Image _launched;
    System.Timers.Timer _timer;

    public MainPage()
    {
        InitializeComponent();

        _ball = new Ball(_imgBall, _imgBackground);
        _coiled = _imgSpringCoiled;
        _launched = _imgSpringLaunched;
        _timer = new System.Timers.Timer();
    }

    private async void OnChangeMass(object sender, EventArgs e)
    {
        if (double.TryParse(_txtMass.Text, out double newMass))
        {
            _ball.Mass = newMass;
        } else
        {
            await DisplayAlertAsync("Invalid input", "Please enter a numerical mass", "Confirm");
            _txtMass.Text = _ball.Mass.ToString();
        }
    }

    private async void OnChangeForce(object sender, EventArgs e)
    {
        if (double.TryParse(_txtForce.Text, out double newForce))
        {
            _ball.Force = newForce;
        }
        else
        {
            await DisplayAlertAsync("Invalid input", "Please enter a numerical force", "Confirm");
            _txtForce.Text = _ball.Force.ToString();
        }
    }
}
