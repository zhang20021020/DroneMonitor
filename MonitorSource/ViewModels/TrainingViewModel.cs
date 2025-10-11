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
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Maui.Dispatching; // For MainThread
using Microsoft.Maui; // for MainThread.BeginInvokeOnMainThread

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

        // ===== ADDED: Cancellation token for long-poll log loop =====
        private CancellationTokenSource _logPollingCts;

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

        // ===== MODIFIED: TrainAsync 改为 使用 后端 /logs/next 的长轮询（按 epoch 增量） =====
        private async Task TrainAsync()
        {
            IsTraining = true;
            TrainingStatus = "训练开始...";
            TrainingLog = string.Empty;

            // 取消旧的轮询（如果有）
            _logPollingCts?.Cancel();
            _logPollingCts = new CancellationTokenSource();
            var ctoken = _logPollingCts.Token;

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

                // 尝试解析返回的 log_path（后端会返回 log_path 字段）
                string logPath = null;
                try
                {
                    var startText = await startResp.Content.ReadAsStringAsync();
                    var startDoc = JsonDocument.Parse(startText);
                    if (startDoc.RootElement.TryGetProperty("log_path", out var lp))
                    {
                        logPath = lp.GetString();
                    }
                }
                catch
                {
                    // ignore parse error
                }

                // 2) 启动状态检测循环（后台）
                _ = CheckStatusLoop();

                // 3) 启动长轮询日志后台任务（按 epoch 增量）
                _ = Task.Run(() => LogLongPollLoop(logPath, ctoken), ctoken);

                // UI 提示
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    TrainingStatus = "训练已启动 ⏳";
                });
            }
            catch (Exception ex)
            {
                TrainingStatus = "训练失败 ❌";
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    AppendLogSafe($"错误: {ex.Message}\n");
                });
                IsTraining = false;
            }
        }

        // ===== ADDED: 长轮询实现（/api/train/logs/next），每次在 epoch 完成时服务器返回增量日志 lines =====
        private async Task LogLongPollLoop(string logPathFromStartResp, CancellationToken token)
        {
            using var client = new HttpClient();
            // long poll timeout 秒（与后端一致）
            int longPollTimeout = 30;

            try
            {
                while (!token.IsCancellationRequested && IsTraining)
                {
                    try
                    {
                        var url = $"http://127.0.0.1:5000/api/train/logs/next?timeout={longPollTimeout}";
                        // 如果后端支持 log_path 参数 并希望指定日志文件，可在这里附加
                        // if (!string.IsNullOrEmpty(logPathFromStartResp))
                        //     url += $"&log_path={Uri.EscapeDataString(logPathFromStartResp)}";

                        var resp = await client.GetAsync(url, token);
                        if (!resp.IsSuccessStatusCode)
                        {
                            var err = await resp.Content.ReadAsStringAsync();
                            MainThread.BeginInvokeOnMainThread(() =>
                            {
                                AppendLogSafe($"[log longpoll error] status={resp.StatusCode} body={err}\n");
                            });
                            await Task.Delay(1000, token);
                            continue;
                        }

                        var txt = await resp.Content.ReadAsStringAsync(token);
                        try
                        {
                            var doc = JsonDocument.Parse(txt);
                            var evt = doc.RootElement.GetProperty("event").GetString();
                            if (evt == "epoch" || evt == "finish")
                            {
                                if (doc.RootElement.TryGetProperty("lines", out var arr) && arr.ValueKind == JsonValueKind.Array)
                                {
                                    var sb = new StringBuilder();
                                    foreach (var ln in arr.EnumerateArray())
                                    {
                                        try { sb.AppendLine(ln.GetString()); } catch { }
                                    }
                                    MainThread.BeginInvokeOnMainThread(() =>
                                    {
                                        // 追加增量日志到 TrainingLog，保留历史
                                        AppendLogSafe(sb.ToString());
                                    });
                                }

                                if (evt == "finish")
                                {
                                    MainThread.BeginInvokeOnMainThread(() =>
                                    {
                                        TrainingStatus = "训练完成 ✅";
                                        IsTraining = false;
                                    });
                                    break;
                                }
                            }
                            else if (evt == "timeout")
                            {
                                // 后端超时返回，继续循环（不视为错误）
                            }
                            else
                            {
                                // 其它 event：尝试读取 lines 并追加
                                if (doc.RootElement.TryGetProperty("lines", out var arr2) && arr2.ValueKind == JsonValueKind.Array)
                                {
                                    var sb = new StringBuilder();
                                    foreach (var ln in arr2.EnumerateArray())
                                    {
                                        try { sb.AppendLine(ln.GetString()); } catch { }
                                    }
                                    MainThread.BeginInvokeOnMainThread(() =>
                                    {
                                        AppendLogSafe(sb.ToString());
                                    });
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MainThread.BeginInvokeOnMainThread(() =>
                            {
                                AppendLogSafe($"[log parse error] {ex.Message}\n");
                            });
                        }
                    }
                    catch (TaskCanceledException)
                    {
                        break;
                    }
                    catch (Exception ex)
                    {
                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            AppendLogSafe($"[log longpoll exception] {ex.Message}\n");
                        });
                        // 等待一段时间再重试，避免 tight loop
                        try { await Task.Delay(1000, token); } catch { break; }
                    }
                }
            }
            finally
            {
                // 最后一次拉取（确保拿到尾部）
                try
                {
                    var finalResp = await client.GetAsync($"http://127.0.0.1:5000/api/train/logs/next?timeout=2");
                    if (finalResp.IsSuccessStatusCode)
                    {
                        var txt = await finalResp.Content.ReadAsStringAsync();
                        var doc = JsonDocument.Parse(txt);
                        if (doc.RootElement.TryGetProperty("lines", out var arr))
                        {
                            var sb = new StringBuilder();
                            foreach (var ln in arr.EnumerateArray())
                                sb.AppendLine(ln.GetString());
                            MainThread.BeginInvokeOnMainThread(() =>
                            {
                                AppendLogSafe(sb.ToString());
                                TrainingStatus = "训练完成 ✅";
                                IsTraining = false;
                            });
                        }
                    }
                }
                catch { /* 忽略 */ }
            }
        }

        // ✅【保持你原来的 AppendLogSafe，不变】安全地向 TrainingLog 追加，并限制最大长度，避免 UI 卡顿。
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

            // 停止日志轮询（若还在运行）
            try
            {
                _logPollingCts?.Cancel();
            }
            catch { }
        }

        // ===== ADDED: 停止训练（取消轮询并请求后端停止） =====
        public async Task StopTrainingAsync()
        {
            try
            {
                _logPollingCts?.Cancel();
            }
            catch { }

            try
            {
                using var client = new HttpClient();
                await client.PostAsync("http://127.0.0.1:5000/api/train/stop", null);
            }
            catch { }

            IsTraining = false;
            TrainingStatus = "已停止";
        }

        // 通知绑定
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
