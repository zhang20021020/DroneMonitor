using DroneMonitor.ViewModels;
using Microsoft.Maui.Graphics;

namespace DroneMonitor.Pages;

public partial class LabelerPage : ContentPage
{
	public LabelerPage()
	{
		InitializeComponent();
		BindingContext = new ViewModels.LabelerViewModel(media, overlay);
	}

	private void OnMediaOpened(object sender, EventArgs e)
	{
		// 视频加载完成后的操作
		var viewModel = BindingContext as LabelerViewModel;
		viewModel?.OnMediaOpened();
	}

	private void OnOverlayTapped(object sender, TappedEventArgs e)
	{
		var position = e.GetPosition(overlay);
		if (position.HasValue)
		{
			var viewModel = BindingContext as LabelerViewModel;
			//viewModel?.AddPolygonPoint(position.Value);
			var point = new PointF((float)position.Value.X,
							   (float)position.Value.Y);
			viewModel?.OnOverlayTapped(point);
		}
	}

	private void OnPanUpdated(object sender, PanUpdatedEventArgs e)
	{
		// 处理拖动手势
		var viewModel = BindingContext as LabelerViewModel;
		viewModel?.HandlePanGesture(e);
	}
}