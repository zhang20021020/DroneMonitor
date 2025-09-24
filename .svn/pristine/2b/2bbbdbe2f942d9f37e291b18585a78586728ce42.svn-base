using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Storage;
using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Helper;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using static Microsoft.Maui.ApplicationModel.Permissions;


#if WINDOWS
using DroneMonitor.WinUI;
#endif

namespace DroneMonitor.ViewModels;

public partial class LabelerViewModel : ObservableObject
{
	private readonly MediaElement _media;
	private readonly GraphicsView _overlay;
	private readonly FfmpegService _ffmpeg;

	private double _videoWidth;
	private double _videoHeight;
	private double _displayX;
	private double _displayY;
	private double _displayWidth;
	private double _displayHeight;
	private double _scaleFactor;

	private bool _isOverlayVisible; //仅仅用于状态显示，目前不再和控件绑定了
		
	private bool _isRectangleMode; //绘制矩形
	private PointF? _rectStartPoint; // 记录矩形起始点

	private bool _isPolygonMode; //绘制多边形，即自由绘制

	[ObservableProperty]
	private bool isDrawingSessionActive;

	[ObservableProperty]
	private bool isDrawingButtonActive;


	[ObservableProperty]
	private string drawingSessionButtonText = "打标绘图";  // 默认文字

	public bool IsOverlayVisible
	{
		get => _isOverlayVisible;
		set
		{
			if (_isOverlayVisible != value)
			{
				_isOverlayVisible = value;
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;
	protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
		=> PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

	public LabelerViewModel(MediaElement media, GraphicsView overlay)
	{
		_media = media;
		_overlay = overlay;
		_isOverlayVisible = false;
		_ffmpeg = new FfmpegService();

		// 初始：overlay 可见但不接收输入，保持布局稳定
		Device.BeginInvokeOnMainThread(() =>
		{
			_overlay.IsVisible = true;
			_overlay.InputTransparent = true;
			_overlay.ZIndex = 1; // 确保 overlay 在上层（若平台支持）
		});

		PolygonPoints = new ObservableCollection<PointF>();
		PolygonDrawable = new PolygonDrawable(PolygonPoints);

		SelectVideoCommand = new AsyncRelayCommand(SelectVideoAsync);
		StartPolygonCommand = new RelayCommand(StartPolygonMode);
		BrowseSamplesCommand = new AsyncRelayCommand(BrowseSamplesAsync);
		StartRectangleCommand = new RelayCommand(StartRectangleMode);
		ToggleDrawingSessionCommand = new RelayCommand(ToggleDrawingSession);


		ClearDrawingCommand = new RelayCommand(ClearDrawing);
		SelectOutputFolderCommand = new AsyncRelayCommand(SelectOutputFolderAsync);
		ExtractFramesCommand = new AsyncRelayCommand(ExtractFramesAsync);

		SetStartFrameCommand = new AsyncRelayCommand(SetStartFrameAsync);
		SetEndFrameCommand = new AsyncRelayCommand(SetEndFrameAsync);

		FrameInterval = 10;
	}

	[ObservableProperty] private string videoFilePath;
	[ObservableProperty] private string videoFileName;
	[ObservableProperty] private double startSeconds;
	[ObservableProperty] private double endSeconds;
	[ObservableProperty] private int frameInterval;
	[ObservableProperty] private string outputFolder;

	// 5 个事件标签的绑定属性
	[ObservableProperty] private bool isSwimming;
	[ObservableProperty] private bool isFishing;
	[ObservableProperty] private bool isExcavating;
	[ObservableProperty] private bool isBurning;
	[ObservableProperty] private bool isDumping;

	public ObservableCollection<PointF> PolygonPoints { get; }
	public PolygonDrawable PolygonDrawable { get; }

	public bool CanExtract => !string.IsNullOrEmpty(VideoFilePath) && !string.IsNullOrEmpty(OutputFolder);

	public IAsyncRelayCommand SelectVideoCommand { get; }
	
	public IAsyncRelayCommand BrowseSamplesCommand { get; }
	public IRelayCommand ClearDrawingCommand { get; }
	public IAsyncRelayCommand SelectOutputFolderCommand { get; }
	public IAsyncRelayCommand SetStartFrameCommand { get; }
	public IAsyncRelayCommand SetEndFrameCommand { get; }
	public IAsyncRelayCommand ExtractFramesCommand { get; }
	public IRelayCommand StartPolygonCommand { get; }
	public IRelayCommand StartRectangleCommand { get; }
	public IRelayCommand ToggleDrawingSessionCommand { get; }


	public void OnMediaOpened()
	{
		_videoWidth = _media.MediaWidth;
		_videoHeight = _media.MediaHeight;
		CalculateDisplayArea();		
	}

	private void CalculateDisplayArea()
	{
		if (_videoWidth <= 0 || _videoHeight <= 0 || _overlay.Width <= 0 || _overlay.Height <= 0)
			return;

		var containerRatio = _overlay.Width / _overlay.Height;
		var videoRatio = _videoWidth / _videoHeight;

		if (videoRatio > containerRatio)
		{
			// 视频以宽度为基准
			_displayWidth = _overlay.Width;
			_displayHeight = _overlay.Width / videoRatio;
			_displayX = 0;
			_displayY = (_overlay.Height - _displayHeight) / 2;
		}
		else
		{
			// 视频以高度为基准
			_displayHeight = _overlay.Height;
			_displayWidth = _overlay.Height * videoRatio;
			_displayX = (_overlay.Width - _displayWidth) / 2;
			_displayY = 0;
		}

		_scaleFactor = _videoWidth / _displayWidth;
	}		

	private async Task BrowseSamplesAsync()
	{
		//await Application.Current.MainPage.DisplayAlert("提示", "标注已保存", "确定");
	}

	private void StartPolygonMode()
	{
		_isRectangleMode = false;
		_isPolygonMode = true;
	}

	private async Task SelectVideoAsync()
	{		
		var result = await FilePicker.Default.PickAsync(new PickOptions
		{
			PickerTitle = "选择 MP4 视频",
			FileTypes = FilePickerFileType.Videos
		});
		if (result != null)
		{
			VideoFilePath = result.FullPath;
			VideoFileName = Path.GetFileName(result.FullPath);
			_media.Source = VideoFilePath;

			IsDrawingButtonActive = true;

			// 清除之前的绘图
			ClearDrawing();
		}
	}

	public void AddPolygonPoint(PointF overlayPoint)
	{
		// 直接存“显示坐标”，让绘制能看到
		PolygonPoints.Add(overlayPoint);

		// 👉 如果你想存视频坐标，可以在这里调用 ConvertPointToVideoCoordinates
		// var videoPoint = ConvertPointToVideoCoordinates(overlayPoint);
		// PolygonPoints.Add(videoPoint);

		_overlay.Invalidate(); // 重绘
	}

	public void OnOverlayTapped(PointF tappedPoint)
    {
        if (_isRectangleMode)
        {
            if (_rectStartPoint == null)
            {
                // 第一次点击：记录起点
                _rectStartPoint = tappedPoint;

				// 清空旧点并显示起点
				PolygonPoints.Clear();
				PolygonPoints.Add(tappedPoint);
				_overlay.Invalidate();
			}
            else
            {
                // 第二次点击：绘制矩形
                var p1 = _rectStartPoint.Value;
                var p2 = tappedPoint;

                PolygonPoints.Clear();

                // 四个角点
                PolygonPoints.Add(new PointF(p1.X, p1.Y));
                PolygonPoints.Add(new PointF(p2.X, p1.Y));
                PolygonPoints.Add(new PointF(p2.X, p2.Y));
                PolygonPoints.Add(new PointF(p1.X, p2.Y));

                _overlay.Invalidate();                
			}
        }
        else if (_isPolygonMode)
        {
            // 原来的点绘制逻辑
            AddPolygonPoint(tappedPoint);
        }
    }

	private void ToggleDrawingSession()
	{
		//先判断一下是否在播放，播放的时候不允许绘图
		if (_media.CurrentState == MediaElementState.Playing)
		{
			Application.Current.MainPage.DisplayAlert(
				"提示",
				"正在播放视频，请先暂停视频！",
				"确定"
			);
			return; 
		}
			
		IsDrawingSessionActive = !IsDrawingSessionActive;

		if (IsDrawingSessionActive)
		{
			DrawingSessionButtonText = "结束绘图";

			Device.BeginInvokeOnMainThread(() =>
			{
				_media.ShouldShowPlaybackControls = false;
				_overlay.IsVisible = true;
				_overlay.InputTransparent = false;
				_overlay.Focus();
				_overlay.Invalidate();
			});
		}
		else
		{
			// 退出绘图模式			
			// 恢复播放模式：overlay 不再拦截触摸，显示播放控件
			Device.BeginInvokeOnMainThread(() =>
			{
				try
				{
					DrawingSessionButtonText = "开始绘图";
					_media.ShouldShowPlaybackControls = true;
				}
				catch { /* 某些平台属性可能需要在 UI 线程 */ }
				_overlay.InputTransparent = true;    // 让触摸穿透到 MediaElement
				IsOverlayVisible = false;
				_overlay.Invalidate();
			});
		}
	}


	public void HandlePanGesture(PanUpdatedEventArgs e)
	{
		switch (e.StatusType)
		{
			case GestureStatus.Running:
				if (e is PanUpdatedEventArgs panArgs && _overlay != null)
				{
					// 获取当前手势点在 overlay 内的绝对坐标
					var absPoint = new PointF(
						(float)(panArgs.TotalX + _overlay.Width / 2),
						(float)(panArgs.TotalY + _overlay.Height / 2)
					);

					var videoPoint = ConvertPointToVideoCoordinates(absPoint);
					if (videoPoint.X >= 0 && videoPoint.Y >= 0)
					{
						PolygonPoints.Add(videoPoint);
						_overlay.Invalidate();
					}
				}
				break;

			case GestureStatus.Completed:
				
				break;
		}
	}

	public PointF ConvertPointToDisplayCoordinates(PointF videoPoint)
	{
		var displayX = (videoPoint.X / _scaleFactor) + _displayX;
		var displayY = (videoPoint.Y / _scaleFactor) + _displayY;
		return new PointF((float)displayX, (float)displayY);
	}


	private PointF ConvertPointToVideoCoordinates(PointF point)
	{
		if (point.X < _displayX || point.X > _displayX + _displayWidth ||
			point.Y < _displayY || point.Y > _displayY + _displayHeight)
		{
			return new PointF(-1, -1); // 点不在视频区域内
		}

		var videoX = (point.X - _displayX) * _scaleFactor;
		var videoY = (point.Y - _displayY) * _scaleFactor;

		return new PointF((float)videoX, (float)videoY);
	}


	private void ClearDrawing()
	{
		_rectStartPoint = null;
		PolygonPoints.Clear();
		_overlay.Invalidate();
		Device.BeginInvokeOnMainThread(() => _overlay.Invalidate());
	}

	private async Task SelectOutputFolderAsync()
	{
		// 在实际应用中，这里应该使用文件夹选择器
		// 由于MAUI的文件夹选择器限制，我们暂时使用缓存目录
		OutputFolder = FileSystem.Current.CacheDirectory;
#if WINDOWS
		DroneMonitor.WinUI.IFolderPicker folderPicker = new DroneMonitor.WinUI.FolderPickerImplementation();
        var folder = await folderPicker.PickFolderAsync();
        if (!string.IsNullOrEmpty(folder))
        {
            OutputFolder = folder;
            await Application.Current.MainPage.DisplayAlert("提示", $"选择目录: {folder}", "确定");
        }
#else
		await Application.Current.MainPage.DisplayAlert("提示", $"输出目录: {OutputFolder}", "确定");
#endif
		if (StartSeconds >= 0 && EndSeconds >= StartSeconds && !string.IsNullOrEmpty(OutputFolder) && !string.IsNullOrEmpty(videoFileName))
			OnPropertyChanged(nameof(CanExtract));
	}

	private async Task SetStartFrameAsync()
	{
		StartSeconds = _media.Position.Seconds;
		if(StartSeconds >= 0 && EndSeconds >= StartSeconds && !string.IsNullOrEmpty(OutputFolder) && !string.IsNullOrEmpty(videoFileName))
			OnPropertyChanged(nameof(CanExtract));
	}

	private async Task SetEndFrameAsync()
	{
		EndSeconds = _media.Position.Seconds;
		if (StartSeconds >= 0 && EndSeconds >= StartSeconds && !string.IsNullOrEmpty(OutputFolder) && !string.IsNullOrEmpty(videoFileName))
			OnPropertyChanged(nameof(CanExtract));
	}

	private void StartRectangleMode()
	{
		_isRectangleMode = true;
		_isPolygonMode = false;
		_rectStartPoint = null;
	}

	private async Task ExtractFramesAsync()
	{
		if (!CanExtract) return;
		var start = TimeSpan.FromSeconds(StartSeconds);
		var end = TimeSpan.FromSeconds(EndSeconds);

		var success = await _ffmpeg.ExtractFramesAsync(VideoFilePath, start, end, FrameInterval, OutputFolder);
		await Application.Current.MainPage.DisplayAlert(success ? "完成" : "失败",
			success ? $"图片已保存到 {OutputFolder}" : "提取失败", "确定");
	}
}
public class PolygonDrawable : IDrawable
{
	private readonly ObservableCollection<PointF> _points;

	public PolygonDrawable(ObservableCollection<PointF> points)
	{
		_points = points;
	}

	public void Draw(ICanvas canvas, RectF dirtyRect)
	{
		if (_points == null || _points.Count == 0) return;

		canvas.StrokeColor = Colors.Red;
		canvas.StrokeSize = 3;

		var path = new PathF();
		path.MoveTo(_points[0]);

		for (int i = 1; i < _points.Count; i++)
		{
			path.LineTo(_points[i]);
		}

		if (_points.Count > 2)
		{
			path.LineTo(_points[0]); // 闭合
		}

		canvas.DrawPath(path);

		// 画点
		foreach (var p in _points)
		{
			canvas.FillColor = Colors.Blue;
			canvas.FillCircle(p, 5);
		}
	}
}




