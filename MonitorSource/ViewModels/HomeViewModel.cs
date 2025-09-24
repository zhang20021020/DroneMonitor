using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;

namespace DroneMonitor.ViewModels
{
    public interface HomeINotifyPropertyChanged : INotifyPropertyChanged { }

    public class PieData { public string Label { get; set; } public double Value { get; set; } }
    public class BarData { public string Category { get; set; } public double Value { get; set; } }
    public class ArcData { public string Label { get; set; } public double Value { get; set; } }

    // 映射后端 JSON 的模型
    public class WarningResponse
    {
        public int totalWarnings { get; set; }
        public int realWarnings { get; set; }
        public int falseWarnings { get; set; }
        public int videoSegments { get; set; }
        public int warningVideoSegments { get; set; }
        public List<ArcData> arcChartData { get; set; }
        public List<PieData> warningTypeData { get; set; }
        public List<BarData> monthData { get; set; }
        public List<BarData> yearData { get; set; }
    }

    public class HomeViewModel : HomeINotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        private readonly HttpClient _httpClient = new HttpClient();

        // 属性
        private int totalWarnings;
        public int TotalWarnings { get => totalWarnings; set { if (totalWarnings != value) { totalWarnings = value; OnPropertyChanged(nameof(TotalWarnings)); } } }

        private int realWarnings;
        public int RealWarnings { get => realWarnings; set { if (realWarnings != value) { realWarnings = value; OnPropertyChanged(nameof(RealWarnings)); } } }

        private int falseWarnings;
        public int FalseWarnings { get => falseWarnings; set { if (falseWarnings != value) { falseWarnings = value; OnPropertyChanged(nameof(FalseWarnings)); } } }

        private int videoSegments;
        public int VideoSegments { get => videoSegments; set { if (videoSegments != value) { videoSegments = value; OnPropertyChanged(nameof(VideoSegments)); } } }

        private int warningVideoSegments;
        public int WarningVideoSegments { get => warningVideoSegments; set { if (warningVideoSegments != value) { warningVideoSegments = value; OnPropertyChanged(nameof(WarningVideoSegments)); } } }

        private int recognitionWarningCount;
        public int RecognitionWarningCount { get => recognitionWarningCount; set { if (recognitionWarningCount != value) { recognitionWarningCount = value; OnPropertyChanged(nameof(RecognitionWarningCount)); } } }

        private string selectedFolder;
        public string SelectedFolder { get => selectedFolder; set { if (selectedFolder != value) { selectedFolder = value; OnPropertyChanged(nameof(SelectedFolder)); } } }

        // 数据集合
        public ObservableCollection<PieData> WarningTypeData { get; set; } = new();
        public ObservableCollection<BarData> MonthData { get; set; } = new();
        public ObservableCollection<BarData> YearData { get; set; } = new();
        public ObservableCollection<ArcData> ArcChartData { get; set; } = new();

        public HomeViewModel()
        {
            SelectedFolder = "未选择";
            Task.Run(async () => await LoadDataFromApi());
        }

        public async Task LoadDataFromApi()
        {
            try
            {
                // ⚠ 注意：Android 模拟器用 http://10.0.2.2:5000
                // 如果是 Windows 桌面端，直接用 http://127.0.0.1:5000
                var data = await _httpClient.GetFromJsonAsync<WarningResponse>("http://127.0.0.1:5000/api/warnings/");

                if (data != null)
                {
                    TotalWarnings = data.totalWarnings;
                    RealWarnings = data.realWarnings;
                    FalseWarnings = data.falseWarnings;
                    VideoSegments = data.videoSegments;
                    WarningVideoSegments = data.warningVideoSegments;

                    WarningTypeData = new ObservableCollection<PieData>(data.warningTypeData);
                    MonthData = new ObservableCollection<BarData>(data.monthData);
                    YearData = new ObservableCollection<BarData>(data.yearData);
                    ArcChartData = new ObservableCollection<ArcData>(data.arcChartData);

                    OnPropertyChanged(nameof(WarningTypeData));
                    OnPropertyChanged(nameof(MonthData));
                    OnPropertyChanged(nameof(YearData));
                    OnPropertyChanged(nameof(ArcChartData));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"API 请求失败: {ex.Message}");
            }
        }

        #region Commands
        public IAsyncRelayCommand SelectVideoFolderCommand => new AsyncRelayCommand(SelectVideoFolder);
        public IAsyncRelayCommand StartRecognitionCommand => new AsyncRelayCommand(StartRecognition);

        private async Task SelectVideoFolder()
        {
            SelectedFolder = "C:\\Videos"; // TODO: 文件夹选择逻辑
        }

        private async Task StartRecognition()
        {
            RecognitionWarningCount = new Random().Next(1, 50); // TODO: 识别算法调用

            if (ArcChartData.Count > 1)
            {
                ArcChartData[1].Value = RecognitionWarningCount; // 假设更新“真实告警”
                OnPropertyChanged(nameof(ArcChartData));
            }
        }
        #endregion
    }
}
