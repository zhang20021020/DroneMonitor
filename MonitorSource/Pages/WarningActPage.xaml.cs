using CommunityToolkit.Maui.Extensions;
using DroneMonitor.Models;
using DroneMonitor.Services;
using Microsoft.Maui.Controls;
using System.IO;
using System.Reflection;

namespace DroneMonitor.Pages;

public partial class WarningActPage : ContentPage
{
	private readonly WarningActViewModel _viewModel;

	public WarningActPage()
	{
		InitializeComponent();

		// 初始化 DatabaseService，注意传入正确路径
		//应用程序当前目录
		var databaseService = App.ServiceProvider.GetService<DatabaseService>();		

		_viewModel = new WarningActViewModel(databaseService);

		BindingContext = _viewModel;
	}

	private async void OnEditButtonClicked(object sender, EventArgs e)
	{
		if (sender is ImageButton btn && btn.CommandParameter is WarningAct act)
		{
			// 可以跳转到编辑页面，或者弹出编辑弹窗
			// 这里示例跳转到 EditWarningActPage 并传递 Id
			//await Shell.Current.GoToAsync($"//editWarningActPage?itemId={act.Id}");
			var popup = new EditWarningActPopup(act);
			var result = await this.ShowPopupAsync(popup);

			//if (result is WarningAct updatedAct) //这个不起作用
			if(popup.IsSaved())
			{
				// 刷新当前页 CollectionView
				var vm = this.BindingContext as WarningActViewModel;
				if (vm != null)
					await vm.RefreshCurrentPageAsync();
			}
		}
	}


	// 删除按钮点击事件
	private async void OnDeleteClicked(object sender, EventArgs e)
	{
		if (sender is ImageButton btn && btn.CommandParameter is WarningAct act)
		{
			bool confirm = await DisplayAlert("确认删除", $"是否删除 {act.Type} ?", "确定", "取消");
			if (confirm)
			{
				await _viewModel.DeleteWarningActAsync(act);
			}
		}
	}

	// 跳转按钮点击事件
	private async void OnNavigateButtonClicked(object sender, EventArgs e)
	{
		if (sender is ImageButton btn && btn.CommandParameter is WarningAct act)
		{
			// 这里使用 Shell 导航到 MapPage，并传入参数
			await Shell.Current.GoToAsync("//mapPage?itemId=" + act.Id); // 双斜杠表示绝对路径到 Map FlyoutItem
		}
	}

	private async void OnDescriptionTapped(object sender, EventArgs e)
	{
		if (sender is Label lbl && lbl.BindingContext is WarningAct act)
		{
			if (!string.IsNullOrEmpty(act.Description))
				await DisplayAlert("详细描述", act.Description, "关闭");
		}
	}

	private async void OnVideoAddressTapped(object sender, TappedEventArgs e)
	{
		if (sender is Label lbl && lbl.BindingContext is WarningAct act)
		{
			if(!string.IsNullOrEmpty(act.VideoAddress))
				await DisplayAlert("详细地址", act.VideoAddress, "关闭");
		}
	}
}

