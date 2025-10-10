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

        private int _batchSize = 8; // 默认 8
        public int BatchSize
        {
            get => _batchSize;
            set { _batchSize = value; OnPropertyChanged(); }
        }

        private int _imageSize = 320; // 默认 320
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
        // 调用后端训练 (支持实时日志)
        // ✅【修改点】重写 TrainAsync：使用 SSE 分帧解析（空行作为一帧结束），
        //    识别 [train-start]/[train-exit]，并做安全的日志追加（带截断）。
        private async Task TrainAsync()
        {
            IsTraining = true;
            TrainingStatus = "训练开始...";
            TrainingLog = string.Empty;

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

                // 1) 启动训练
                var startResp = await client.PostAsync("http://127.0.0.1:5000/api/train/", content);
                if (!startResp.IsSuccessStatusCode)
                {
                    TrainingStatus = "训练启动失败";
                    IsTraining = false;
                    return;
                }

                // 2) 启动状态检测循环（后台）
                _ = CheckStatusLoop();

                // 3) 订阅 SSE（按帧解析：空行结束一帧）
                //    注意：GetStreamAsync 虽可用，但用 GetAsync+ResponseHeadersRead 更稳
                using var resp = await client.GetAsync(
                    "http://127.0.0.1:5000/api/train/logs",
                    HttpCompletionOption.ResponseHeadersRead
                );
                resp.EnsureSuccessStatusCode();

                using var stream = await resp.Content.ReadAsStreamAsync();
                using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);

                var frameBuilder = new StringBuilder(); // 累积当前事件帧中的所有 data 行
                string? line;

                void FlushFrame()
                {
                    // 将当前帧（可能包含多行 data）拼成一个消息
                    var msg = frameBuilder.ToString();
                    frameBuilder.Clear();

                    if (string.IsNullOrWhiteSpace(msg)) return;

                    // 处理特殊控制消息
                    if (msg == "[train-start]")
                    {
                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            TrainingStatus = "训练已启动 ⏳";
                        });
                        return;
                    }
                    if (msg == "[train-exit]")
                    {
                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            TrainingStatus = "训练完成 ✅";
                            IsTraining = false; // 驱动停止状态轮询
                        });
                        return;
                    }

                    // 普通日志：追加显示并做长度裁剪（防止字符串过大导致卡顿）
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        AppendLogSafe(msg + "\n");
                    });
                }

                while ((line = await reader.ReadLineAsync()) != null)
                {
                    if (line.Length == 0)
                    {
                        // 空行 -> 一帧结束
                        FlushFrame();
                        continue;
                    }

                    // 只处理 data: 字段；其他字段可按需扩展（如 event: id: retry:）
                    if (line.StartsWith("data:"))
                    {
                        var data = line.Substring(5).TrimStart(); // 去掉 "data:" 与前空格
                                                                  // 多个 data: 行需要按顺序拼接成同一帧
                        if (frameBuilder.Length > 0)
                            frameBuilder.Append('\n');
                        frameBuilder.Append(data);
                    }
                    // 其他字段忽略即可（如需支持 event: 可在此扩展）
                }

                // 结束前 flush 一下未结束的帧
                FlushFrame();
            }
            catch (Exception ex)
            {
                TrainingStatus = "训练失败 ❌";
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    AppendLogSafe($"错误: {ex.Message}\n");
                });
            }
            finally
            {
                // 若 SSE 循环跳出但状态轮询还在跑，这里兜底置 false
                IsTraining = false;
            }
        }
        // ✅【新增方法】安全地向 TrainingLog 追加，并限制最大长度，避免 UI 卡顿。
        //    你可以根据需要调整 MAX_LEN（这里 200_000 字符 ~ 200KB 文本）
        private void AppendLogSafe(string text, int MAX_LEN = 200_000)
        {
            if (string.IsNullOrEmpty(text)) return;

            // 直接拼接（保持你的绑定逻辑不变）
            TrainingLog += text;

            // 过长时裁剪尾部为主（保留最新日志）
            if (TrainingLog.Length > MAX_LEN)
            {
                // 保留最后 80% 的新内容
                int keep = (int)(MAX_LEN * 0.8);
                TrainingLog = TrainingLog.Substring(TrainingLog.Length - keep);
            }
        }


        private async Task CheckStatusLoop()
        {
            using var client = new HttpClient();

            while (IsTraining)
            {
                try
                {
                    var resp = await client.GetStringAsync("http://127.0.0.1:5000/api/train/status");
                    if (resp.Contains("\"running\": false"))
                    {
                        TrainingStatus = "训练进程已结束 ✅";
                        IsTraining = false;
                        break;
                    }
                    else
                    {
                        TrainingStatus = "训练中... ⏳";
                    }
                }
                catch (Exception ex)
                {
                    AppendLogSafe($"状态检测失败: {ex.Message}\n");
                }

                await Task.Delay(5000);
            }
        }
        // 通知绑定
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
