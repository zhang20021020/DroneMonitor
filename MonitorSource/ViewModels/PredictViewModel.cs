using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using DroneMonitor.Models;

namespace DroneMonitor.ViewModels
{
	public class PredictViewModel : INotifyPropertyChanged
	{
		public ObservableCollection<string> AvailableModels { get; set; }
		public ObservableCollection<string> SelectedModels { get; set; }

		private string _selectedAvailableModel;
		public string SelectedAvailableModel
		{
			get => _selectedAvailableModel;
			set { _selectedAvailableModel = value; OnPropertyChanged(nameof(SelectedAvailableModel)); }
		}

		private string _selectedChosenModel;
		public string SelectedChosenModel
		{
			get => _selectedChosenModel;
			set { _selectedChosenModel = value; OnPropertyChanged(nameof(SelectedChosenModel)); }
		}

		public ICommand AddModelCommand { get; }
		public ICommand RemoveModelCommand { get; }

		
		

		private readonly TrainingModel _model = new();

		public ObservableCollection<string> ModelTypes { get; } =
			new() { "YOLO", "ResNet", "LSTM" };

		public ObservableCollection<WarningItem> WarningItems { get; set; }

		private string _selectedFolder = "未选择文件夹";
		public string SelectedFolder
		{
			get => _selectedFolder;
			set { _selectedFolder = value; OnPropertyChanged(); }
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

		private int _currentWarningCount = 0;
		public int CurrentWarningCount
		{
			get => _currentWarningCount;
			set { _currentWarningCount = value; OnPropertyChanged(); }
		}
		

		public ICommand SelectFolderCommand { get; }
		public ICommand SelectVideoFolderCommand { get; set; }
		public ICommand TrainCommand { get; }
		public ICommand StartRecognitionCommand { get; set; }
		public ICommand ViewTableCommand { get; set; }
		public ICommand ViewMapCommand { get; set; }


		public PredictViewModel()
		{
			// 初始化告警表格数据
			var types = new string[] { "桔杆燃烧", "废弃物倾倒", "开挖施工", "游泳", "钓鱼", "其他" };
			WarningItems = new ObservableCollection<WarningItem>();
			for (int i = 0; i < types.Length; i++)
			{
				WarningItems.Add(new WarningItem
				{
					Id = i + 1,
					Type = types[i],
					Count = 0,
					RowIndex = i
				});
			}

			SelectFolderCommand = new Command(async () => await SelectFolderAsync());
			SelectVideoFolderCommand = new Command(async () => await SelectFolderAsync());
			TrainCommand = new Command(() => TrainingLog += "训练开始...\n");
			StartRecognitionCommand = new Command(() => CurrentWarningCount = 2);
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


			AvailableModels = new ObservableCollection<string>
			{
				"燃烧Yolo", "倾倒01", "挖掘机模型", "游泳模型", "钓鱼123"
			};
			SelectedModels = new ObservableCollection<string>();

			AddModelCommand = new Command(() =>
			{
				if (SelectedAvailableModel != null && !SelectedModels.Contains(SelectedAvailableModel))
					SelectedModels.Add(SelectedAvailableModel);
			});

			RemoveModelCommand = new Command(() =>
			{
				if (SelectedChosenModel != null)
					SelectedModels.Remove(SelectedChosenModel);
			});
		}

		private async Task SelectFolderAsync()
		{
#if WINDOWS
            var folderPicker = new Windows.Storage.Pickers.FolderPicker();
            folderPicker.FileTypeFilter.Add("*");
            var hwnd = ((MauiWinUIWindow)App.Current.Windows[0].Handler.PlatformView).WindowHandle;
            WinRT.Interop.InitializeWithWindow.Initialize(folderPicker, hwnd);

            var folder = await folderPicker.PickSingleFolderAsync();
            if (folder != null)
            {
                SelectedFolder = folder.Path;
                CanTrain = true;
                (TrainCommand as Command)?.ChangeCanExecute();
            }
#else
			await App.Current!.MainPage!.DisplayAlert("提示", "仅在 Windows 下支持文件夹选择", "确定");
#endif
		}

		private async Task TrainAsync()
		{
			IsTraining = true;
			TrainingProgress = 0;
			TrainingLog = "";
			TrainingStatus = "训练开始...";

			// 模拟训练过程
			for (int i = 1; i <= Epochs; i++)
			{
				await Task.Delay(500); // 模拟耗时
				TrainingProgress = (double)i / Epochs;
				TrainingStatus = $"正在训练第 {i}/{Epochs} 轮";
				TrainingLog += $"Epoch {i}/{Epochs}: Loss=..., Accuracy=...\n";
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
