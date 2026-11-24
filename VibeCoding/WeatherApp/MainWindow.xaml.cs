using System.Windows;
using WeatherApp.Services;

namespace WeatherApp
{
    public partial class MainWindow : Window
    {
        private readonly WeatherService _weatherService = new();

        public MainWindow()
        {
            InitializeComponent();

            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                var weather = await _weatherService.GetCurrentWeatherAsync();

                WeatherTextBlock.Text =
     $"天気 : {weather.WeatherDescription}";

                TemperatureTextBlock.Text =
                    $"気温 : {weather.Temperature:F1} ℃";

                HumidityTextBlock.Text =
                    $"湿度 : {weather.Humidity:F0} %";

                WindSpeedTextBlock.Text =
                    $"風速 : {weather.WindSpeed:F1} m/s";

                ForecastListView.ItemsSource =
                weather.DailyForecasts;
            }
            catch (Exception ex)
            {
                TemperatureTextBlock.Text =
                    "取得失敗";

                MessageBox.Show(
                    ex.Message,
                    "エラー",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}