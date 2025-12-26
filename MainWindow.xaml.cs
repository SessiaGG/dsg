using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace ExamSulemanov
{
    public partial class MainWindow : Window
    {
        private DateTime simulatedTime;
        private DateTime startTime;
        private int totalMinutesAdded = 0;
        private DispatcherTimer timer;
        private int timeSpeedMultiplier = 10;
        public MainWindow()
        {
            InitializeComponent();

            startTime = DateTime.Now;
            simulatedTime = DateTime.Now;
            timer = new DispatcherTimer();
            timer.Tick += DispatcherTimer_Tick;
            timer.Interval = TimeSpan.FromSeconds(0.1);
            timer.Start();
            UpdateUI();
        }
        private void DispatcherTimer_Tick(object sender, EventArgs e)
        {
            TimeSpan elapsedRealTime = DateTime.Now - startTime;
            int targetMinutes = (int)(elapsedRealTime.TotalSeconds / (60.0 / timeSpeedMultiplier));

            int minutesToAdd = targetMinutes - totalMinutesAdded;
            if (minutesToAdd > 0)
            {
                for (int i = 0; i < minutesToAdd; i++)
                {
                    DateTime previousTime = simulatedTime;
                    simulatedTime = simulatedTime.AddMinutes(1);
                    Controller.Update(previousTime);
                }
                totalMinutesAdded = targetMinutes;
                UpdateUI();
            }
        }
        private void UpdateUI()
        {
            TimeHHMM.Text = simulatedTime.ToString("HH:mm");
            DateText.Text = simulatedTime.ToString("dd.MM.yyyy (ddd)");
            SoilHumidity.Content = $"Влажность почвы: {Math.Round(Model.SoilHumidity, 2)}%";
            WaterUsed.Content = $"Расход воды: {Math.Round(Model.Rash_vody, 2)} л";
            FertilizerUsed.Content = $"Удобрений: {Math.Round(Model.FertilizerUsed, 2)} мл";
            string pumpState = Model.IsPumpOn ? "ВКЛ" : "ВЫКЛ";
            string valveState = Model.IsValveOpen ? "ОТКР" : "ЗАКР";
            string fertilState = Model.Dozator_ud_2 ? "ВКЛ" : "ВЫКЛ";
            PumpStatus.Content = $"Насос: {pumpState}";
            ValveStatus.Content = $"Клапан: {valveState}";
            FertilizerStatus.Content = $"Дозатор: {fertilState}";
            NextWatering.Content = $"След. полив: {Controller.GetNextWateringInfo(simulatedTime)}";
            CurrentAction.Content = Model.CurrentAction;
            LastRecord.Content = $"Последняя запись в ОРС: {Model.LastDatabaseRecord}";
        }
        private void SpeedButton_Click1(object sender, RoutedEventArgs e)
        {
            timeSpeedMultiplier = 1;
        }
        private void SpeedButton_Click2(object sender, RoutedEventArgs e)
        {
            timeSpeedMultiplier = 10;
        }
        private void SpeedButton_Click3(object sender, RoutedEventArgs e)
        {
            timeSpeedMultiplier = 60;
        }
        private void SpeedButton_Click4(object sender, RoutedEventArgs e)
        {
            timeSpeedMultiplier = 600;
        }
    }
}