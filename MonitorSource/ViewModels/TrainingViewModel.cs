using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Windows.Input;
using System.Net.Http;
using Microsoft.Maui.Storage;
using System.IO;
using CommunityToolkit.Maui.Core.Primitives;
using CommunityToolkit.Maui.Storage;
using DroneMonitor.Models;
using Syncfusion.Maui.Inputs;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;


namespace DroneMonitor.ViewModels
{
    public class TrainingViewModel : INotifyPropertyChanged
    {
        private readonly TrainingModel _model = new();
        public ObservableCollection<string> ModelTypes { get; } =
            new() { "YOLOV5", "YOLOV8", "ResNet" };

        public ObservableCollection<WarningItem> WarningItems { get; set; }
        private string _selectedTrainFolder = "未选择文件夹";
        public string SelectedTrainFolder
        {
            get => _selectedTrainFolder;
            set { _selectedTrainFolder = value; OnPropertyChanged(); }
        }

        private string _selectedValFolder = "未选择文件夹";
        public string SelectedValFolder
        {
            get => _selectedValFolder;
            set { _selectedValFolder = value; OnPropertyChanged(); }
        }
        private string _selectedModelType;
        public string SelectedModelType
        {
            get => _selectedModelType;
            set { _selectedModelType = value; OnPropertyChanged(); }
        }
        private bool _canTrain;
        public bool CanTrain
        {
            get => _canTrain;
            set { _canTrain = value; OnPropertyChanged(); }
        }

        private double _trainingProgress;
        public double TrainingProgress
        {
            get => _trainingProgress;
            set { _trainingProgress = value; OnPropertyChanged(); }
        }
        // ----------------- 视频识别 -----------------
        private string selectedVideoFolder = "未选择文件夹";
        public string SelectedVideoFolder
        {
            get => selectedVideoFolder;
            set { selectedVideoFolder = value; OnPropertyChanged(); }
        }

        private int _modelCount = 0;
        public int ModelCount
        {
            get => _modelCount;
            set { _modelCount = value; OnPropertyChanged(); }
        }

        private string _finalMetrics;
        public string FinalMetrics
        {
            get => _finalMetrics;
            set { _finalMetrics = value; OnPropertyChanged(); }
        }

        // ========== 基础参数 ==========
        private int _epochs = 50;   // 默认 50
        public int Epochs
        {
            get => _epochs;
            set { _epochs = value; OnPropertyChanged(); }
        }

        private int _batchSize = 2; // 默认 2
        public int BatchSize
        {
            get => _batchSize;
            set { _batchSize = value; OnPropertyChanged(); }
        }

        private int _imageSize = 640; // 默认 640
        public int ImageSize
        {
            get => _imageSize;
            set { _imageSize = value; OnPropertyChanged(); }
        }

        private string _device = "0"; // 默认 GPU 0
        public string Device
        {
            get => _device;
            set { _device = value; OnPropertyChanged(); }
        }

        // ========== 文件选择 ==========
        private string _selectedTrainFile = @"E:\myRsearch\excavatorKeypoints\data.yaml";
        public string SelectedTrainFile
        {
            get => _selectedTrainFile;
            set { _selectedTrainFile = value; OnPropertyChanged(); }
        }

        private string _selectedModelFile = @"E:\myRsearch\ultralytics\ultralytics\cfg\models\11\yolo11-pose.yaml";
        public string SelectedModelFile
        {
            get => _selectedModelFile;
            set { _selectedModelFile = value; OnPropertyChanged(); }
        }

        // ========== 状态与日志 ==========
        private bool _isTraining;
        public bool IsTraining
        {
            get => _isTraining;
            set { _isTraining = value; OnPropertyChanged(); }
        }

        private string _trainingStatus;
        public string TrainingStatus
        {
            get => _trainingStatus;
            set { _trainingStatus = value; OnPropertyChanged(); }
        }

        private string _trainingLog;
        public string TrainingLog
        {
            get => _trainingLog;
            set { _trainingLog = value; OnPropertyChanged(); }
        }

        // ========== 命令 ==========
        public ICommand SelectTrainFolderCommand { get; }
        public ICommand SelectValFolderCommand { get; set; }
        public ICommand StartRecognitionCommand { get; set; }
        public ICommand ViewTableCommand { get; set; }
        public ICommand ViewMapCommand { get; set; }
        //
        public ICommand SelectTrainFileCommand { get; }
        public ICommand SelectModelFileCommand { get; }
        public ICommand TrainCommand { get; }

        public TrainingViewModel()
        {
            // 初始化告警表格数据
            var types = new string[] { "桔杆燃烧", "废弃物倾倒", "开挖施工", "游泳", "钓鱼", "其他" };
            var names = new string[] { "燃烧Yolo", "倾倒01", "挖掘机模型", "游泳模型", "钓鱼123", "Other" };
            var dates = new DateTime[] {
                DateTime.Parse("2025-09-10 12:30:13"),
                DateTime.Parse("2025-09-13 17:30:52"),
                DateTime.Parse("2025-09-08 16:35:32"),
                DateTime.Parse("2025-09-17 13:34:52"),
                DateTime.Parse("2025-09-15 19:20:12"),
                DateTime.Parse("2025-09-11 11:35:15")
            };
            var results = new string[] {
                "precision: 0.7089 recall: 0.7129\r\n mAP_0.5: 0.7074 mAP_0.5:0.95: 0.5449",
                "precision: 0.7089 recall: 0.7129\r\n mAP_0.5: 0.7074 mAP_0.5:0.93: 0.5349",
                "precision: 0.7089 recall: 0.7129\r\n mAP_0.5: 0.7074 mAP_0.5:0.92: 0.5649",
                "precision: 0.7089 recall: 0.7129\r\n mAP_0.5: 0.7074 mAP_0.5:0.95: 0.5679",
                "precision: 0.7089 recall: 0.7129\r\n mAP_0.5: 0.7074 mAP_0.5:0.97: 0.5849",
                "precision: 0.7089 recall: 0.7129\r\n mAP_0.5: 0.7074 mAP_0.5:0.99: 0.5599"
            };
            var paths = new string[] {
                "C:\\models\\burn",
                "C:\\models\\倾倒模型",
                "C:\\models\\dig",
                "C:\\models\\游泳模型",
                "C:\\models\\fishing\\fish1",
                "C:\\models\\other\\types"
            };
            WarningItems = new ObservableCollection<WarningItem>();
            for (int i = 0; i < types.Length; i++)
            {
                WarningItems.Add(new WarningItem
                {
                    Id = i + 1,
                    Type = types[i],
                    Name = names[i],
                    TrainDate = dates[i],
                    Path = paths[i],
                    Result = results[i],
                    Count = 0,
                    RowIndex = i
                });
            }

            ModelCount = types.Length;

            SelectTrainFolderCommand = new Command(async () => await SelectTrainFolderAsync());
            SelectValFolderCommand = new Command(async () => await SelectValFolderAsync());
            //
            SelectTrainFileCommand = new Command(async () => await SelectTrainFileAsync());
            SelectModelFileCommand = new Command(async () => await SelectModelFileAsync());
            TrainCommand = new Command(async () => await TrainAsync());
            //

            ViewTableCommand = new Command(() => {
                /* 打开表格逻辑 */
                //先获取本次识别的结果，多个的话是数组，然后用参数传递到表格页面
                //只显示这些数据
                Shell.Current.GoToAsync("//warningActPage?itemId=" + "");
            });
            ViewMapCommand = new Command(() => {
                /* 打开地图逻辑 */
                //先获取本次识别的结果，多个的话是数组，然后用参数传递到地图页面，地图页面
                //高亮显示这些结果（只显示这些数据？）
                Shell.Current.GoToAsync("//mapPage?itemId=" + "");
            });
        }
        private async Task<string> SelectFolderAsync()
        {
            string foldStr = null;
#if WINDOWS
            var folderPicker = new Windows.Storage.Pickers.FolderPicker();
            folderPicker.FileTypeFilter.Add("*");
            var hwnd = ((MauiWinUIWindow)App.Current.Windows[0].Handler.PlatformView).WindowHandle;
            WinRT.Interop.InitializeWithWindow.Initialize(folderPicker, hwnd);
						
            var folder = await folderPicker.PickSingleFolderAsync();
            if (folder != null)
			{
				foldStr = folder.Path;
				CanTrain = true;
				(TrainCommand as Command)?.ChangeCanExecute();				
			}			
#else
            await App.Current!.MainPage!.DisplayAlert("提示", "仅在 Windows 下支持文件夹选择", "确定");
#endif
            return foldStr;
        }

        private async Task SelectTrainFolderAsync()
        {
            var folder = await SelectFolderAsync();
            if (!string.IsNullOrEmpty(folder))
            {
                SelectedTrainFolder = folder;
            }
        }

        private async Task SelectValFolderAsync()
        {
            var folder = await SelectFolderAsync();
            if (!string.IsNullOrEmpty(folder))
            {
                SelectedValFolder = folder;
            }
        }
        // 选择数据集文件
        private async Task SelectTrainFileAsync()
        {
            try
            {
                var customFileType = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    { DevicePlatform.WinUI, new[] { ".yaml" } }
                });

                var result = await FilePicker.Default.PickAsync(new PickOptions
                {
                    PickerTitle = "选择数据集配置文件",
                    FileTypes = customFileType
                });

                if (result != null)
                {
                    SelectedTrainFile = result.FullPath;
                }
            }
            catch (Exception ex)
            {
                await App.Current!.MainPage!.DisplayAlert("错误", $"选择文件失败: {ex.Message}", "确定");
            }
        }

        // 选择模型文件
        private async Task SelectModelFileAsync()
        {
            try
            {
                var customFileType = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    { DevicePlatform.WinUI, new[] { ".yaml", ".pt" } }
                });

                var result = await FilePicker.Default.PickAsync(new PickOptions
                {
                    PickerTitle = "选择模型文件",
                    FileTypes = customFileType
                });

                if (result != null)
                {
                    SelectedModelFile = result.FullPath;
                }
            }
            catch (Exception ex)
            {
                await App.Current!.MainPage!.DisplayAlert("错误", $"选择文件失败: {ex.Message}", "确定");
            }
        }

        // 调用后端训练 (支持实时日志)
        private async Task TrainAsync()
        {
            IsTraining = true;
            TrainingStatus = "训练开始...";
            TrainingLog = "";

            try
            {
                var payload = new
                {
                    model = SelectedModelFile,
                    data = SelectedTrainFile,
                    epochs = Epochs,
                    batch = BatchSize,
                    imgsz = ImageSize,
                    workers = 0,
                    device = Device
                };

                using var client = new HttpClient();
                var json = JsonSerializer.Serialize(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var request = new HttpRequestMessage(HttpMethod.Post, "http://127.0.0.1:5000/api/train/")
                {
                    Content = content
                };

                // 使用流式读取响应
                var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);

                using var stream = await response.Content.ReadAsStreamAsync();
                using var reader = new StreamReader(stream);

                while (!reader.EndOfStream)
                {
                    var line = await reader.ReadLineAsync();
                    if (!string.IsNullOrEmpty(line) && line.StartsWith("data:"))
                    {
                        var msg = line.Substring(5).Trim();
                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            TrainingLog += msg + "\n";
                        });
                    }
                }

                TrainingStatus = "训练完成 ✅";
            }
            catch (Exception ex)
            {
                TrainingStatus = "训练失败 ❌";
                TrainingLog += $"错误: {ex.Message}\n";
            }

            IsTraining = false;
        }

        // 通知绑定
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
