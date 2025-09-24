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

		private int _epochs = 10;
		public int Epochs
		{
			get => _epochs;
			set { _epochs = value; OnPropertyChanged(); }
		}

		private int _batchSize = 32;
		public int BatchSize
		{
			get => _batchSize;
			set { _batchSize = value; OnPropertyChanged(); }
		}

		private double _learningRate = 0.001;
		public double LearningRate
		{
			get => _learningRate;
			set { _learningRate = value; OnPropertyChanged(); }
		}

		private bool _canTrain;
		public bool CanTrain
		{
			get => _canTrain;
			set { _canTrain = value; OnPropertyChanged(); }
		}

		private bool _isTraining;
		public bool IsTraining
		{
			get => _isTraining;
			set { _isTraining = value; OnPropertyChanged(); }
		}

		private double _trainingProgress;
		public double TrainingProgress
		{
			get => _trainingProgress;
			set { _trainingProgress = value; OnPropertyChanged(); }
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


		public ICommand SelectTrainFolderCommand { get; }
		public ICommand SelectValFolderCommand { get; set; }
		public ICommand TrainCommand { get; }
		public ICommand StartRecognitionCommand { get; set; }
		public ICommand ViewTableCommand { get; set; }
		public ICommand ViewMapCommand { get; set; }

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
			TrainCommand = new Command(async () => await TrainAsync());
			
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
				Shell.Current.GoToAsync("//mapPage?itemId=" +"");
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

		private async Task TrainAsync()
		{
			IsTraining = true;
			TrainingProgress = 0;
			TrainingLog = "";
			TrainingStatus = "训练开始...";

			var rand = new Random();

			// 模拟训练过程
			for (int i = 1; i <= Epochs; i++)
			{
				await Task.Delay(500); // 模拟耗时
				TrainingProgress = (double)i / Epochs;
				TrainingStatus = $"正在训练第 {i}/{Epochs} 轮";

				// 模拟损失值 (递减趋势)
				double boxLoss = Math.Round(0.05 + rand.NextDouble() * 0.05, 4);
				double clsLoss = Math.Round(0.02 + rand.NextDouble() * 0.03, 4);
				double objLoss = Math.Round(0.01 + rand.NextDouble() * 0.02, 4);

				// 模拟验证指标 (递增趋势)
				double precision = Math.Round(0.7 + rand.NextDouble() * 0.3, 4);
				double recall = Math.Round(0.65 + rand.NextDouble() * 0.3, 4);
				double map50 = Math.Round(0.7 + rand.NextDouble() * 0.25, 4);
				double map5095 = Math.Round(0.5 + rand.NextDouble() * 0.35, 4);

				TrainingLog += $"Epoch {i}/{Epochs}:\n" +
							   $"  train/box_loss: {boxLoss}\n" +
							   $"  train/cls_loss: {clsLoss}\n" +
							   $"  train/obj_loss: {objLoss}\n" +
							   $"  metrics/precision: {precision}\n" +
							   $"  metrics/recall: {recall}\n" +
							   $"  metrics/mAP_0.5: {map50}\n" +
							   $"  metrics/mAP_0.5:0.95: {map5095}\n\n";

				if(Epochs == i)
				{
					// 最后一轮的结果单独保存到 FinalMetrics
					FinalMetrics = $"metrics/precision: {precision}\n" +
								   $"metrics/recall: {recall}\n" +
								   $"metrics/mAP_0.5: {map50}\n" +
								   $"metrics/mAP_0.5:0.95: {map5095}\n";
				}
				
			}

			IsTraining = false;
			TrainingStatus = "训练完成 ✅";
			TrainingLog += "训练完成。\n";
		}


		public event PropertyChangedEventHandler PropertyChanged;
		private void OnPropertyChanged([CallerMemberName] string name = null) =>
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}
}
