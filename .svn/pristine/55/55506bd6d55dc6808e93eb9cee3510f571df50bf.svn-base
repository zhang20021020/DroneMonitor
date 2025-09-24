using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Views;
using DroneMonitor;
using DroneMonitor.Models;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using System;
using System.Collections.Generic;

public class EditWarningActPopup : Popup
{
	// 用于表示是点击保存关闭还是退出关闭
	bool isSaveClosed = false;

	public EditWarningActPopup(WarningAct act)
	{
		var frame = new Frame
		{
			BackgroundColor = Colors.White,
			CornerRadius = 12,
			HasShadow = true,
			Padding = 12,
			MinimumWidthRequest = 300,
			MaximumWidthRequest = 400
		};

		// 弹窗顶部：标题 + 右上角关闭按钮
		var titleLabel = new Label
		{
			Text = "编辑告警活动",
			FontAttributes = FontAttributes.Bold,
			FontSize = 16,
			VerticalOptions = LayoutOptions.Center
		};

		var closeBtnTop = new Button
		{
			Text = "✖",
			BackgroundColor = Colors.Transparent,
			TextColor = Colors.Gray,
			FontSize = 14,
			Padding = new Thickness(0),
			WidthRequest = 28,
			HeightRequest = 28,
			HorizontalOptions = LayoutOptions.End
		};
		closeBtnTop.Clicked += async (s, e) => await this.CloseAsync();

		var titleLayout = new Grid
		{
			ColumnDefinitions =
			{
				new ColumnDefinition { Width = GridLength.Star },
				new ColumnDefinition { Width = new GridLength(30) }
			}
		};
		titleLayout.Add(titleLabel);
		titleLayout.Add(closeBtnTop);
		Grid.SetColumn(titleLabel, 0);
		Grid.SetColumn(closeBtnTop, 1);

		// 动态生成属性行
		var grid = new Grid
		{
			ColumnDefinitions =
			{
				new ColumnDefinition { Width = new GridLength(100) },
				new ColumnDefinition { Width = GridLength.Star }
			},
			RowSpacing = 0,
			ColumnSpacing = 8
		};

		var props = new Dictionary<string, object>
		{
			{ "类型", act.Type },
			{ "持续时长", act.Duration },
			{ "开始时间", act.StartTime },
			{ "结束时间", act.EndTime },
			{ "起点", act.StartPoint },
			{ "终点", act.EndPoint },
			{ "范围", act.Scope },
			{ "识别时间", act.CheckTime },
			{ "描述", act.Description },
			{ "视频地址", act.VideoAddress },
		};

		var editors = new Dictionary<string, View>();
		int rowIndex = 0;

		foreach (var kv in props)
		{
			grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

			var rowBg = new Grid
			{
				BackgroundColor = (rowIndex % 2 == 0) ? Colors.White : Color.FromArgb("#F5F5F5"),
				ColumnDefinitions =
				{
					new ColumnDefinition { Width = new GridLength(100) },
					new ColumnDefinition { Width = GridLength.Star }
				},
				Padding = new Thickness(4, 2)
			};

			var keyLabel = new Label
			{
				Text = kv.Key + "：",
				FontAttributes = FontAttributes.Bold,
				FontSize = 14,
				VerticalOptions = LayoutOptions.Center
			};

			View valueEditor;

			// ---------- 视频地址行 ----------
			if (kv.Key == "视频地址")
			{
				var urlEntry = new Entry
				{
					Text = kv.Value?.ToString() ?? "",
					HorizontalOptions = LayoutOptions.FillAndExpand
				};

				// 保存到 editors
				editors[kv.Key] = urlEntry;

				valueEditor = urlEntry;

				// 视频地址行已经增加一个 RowDefinition
				// rowIndex 当前索引就是视频地址行
				// ------------------ 添加播放按钮行 ------------------
				grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

				var playBtnGrid = new Grid
				{
					ColumnDefinitions =
		{
			new ColumnDefinition { Width = new GridLength(100) }, // 左侧空
            new ColumnDefinition { Width = GridLength.Star }     // 右侧按钮
        },
					Padding = new Thickness(4, 2),
					BackgroundColor = (rowIndex % 2 == 0) ? Colors.White : Color.FromArgb("#F5F5F5")
				};

				var emptyLabel = new Label(); // 左列占位
				var playBtn = new Button
				{
					Text = "▶ 视频播放",
					TextColor = Colors.Blue,
					BackgroundColor = Colors.Transparent,
					HorizontalOptions = LayoutOptions.Start
				};

				playBtn.Clicked += async (s, e) =>
				{
					var videoUrl = urlEntry.Text;
					if (!string.IsNullOrEmpty(videoUrl) && videoUrl.EndsWith(".mp4", StringComparison.OrdinalIgnoreCase))
					{
						var popup = new Helper.VideoPopup(videoUrl);
						await Application.Current.MainPage.Navigation.PushModalAsync(popup);
					}
					else
					{
						await Application.Current.MainPage.DisplayAlert("提示", "请输入有效的 MP4 视频地址", "确定");
					}
				};

				playBtnGrid.Add(emptyLabel);
				playBtnGrid.Add(playBtn);
				Grid.SetColumn(playBtn, 1);

				// 将播放按钮行放到下一行
				Grid.SetRow(playBtnGrid, rowIndex + 1);
				Grid.SetColumn(playBtnGrid, 0);
				Grid.SetColumnSpan(playBtnGrid, 2);

				grid.Children.Add(playBtnGrid);

				// 增加 rowIndex 两次：视频地址行 + 播放按钮行
				rowIndex++;
				rowIndex++;
			}

			// ---------- 日期类型 ----------
			else if (kv.Value is DateTime dt)
			{
				var dp = new DatePicker { Date = dt };
				valueEditor = dp;
				editors[kv.Key] = dp;
			}
			// ---------- 默认 Entry ----------
			else
			{
				var entry = new Entry { Text = kv.Value?.ToString() ?? "", HorizontalOptions = LayoutOptions.FillAndExpand };
				valueEditor = entry;
				editors[kv.Key] = entry;
			}

			rowBg.Children.Add(keyLabel);
			Grid.SetColumn(keyLabel, 0);

			rowBg.Children.Add(valueEditor);
			Grid.SetColumn(valueEditor, 1);

			grid.Children.Add(rowBg);
			Grid.SetRow(rowBg, rowIndex);
			Grid.SetColumn(rowBg, 0);
			Grid.SetColumnSpan(rowBg, 2);

			rowIndex++;
		}

		// 保存 & 取消按钮
		var saveBtn = new Button
		{
			Text = "保存",
			BackgroundColor = Colors.SkyBlue,
			TextColor = Colors.White,
			CornerRadius = 8
		};

		var cancelBtn = new Button
		{
			Text = "取消",
			BackgroundColor = Colors.LightGray,
			CornerRadius = 8
		};

		saveBtn.Clicked += async (s, e) =>
		{
			try
			{
				foreach (var kv in editors)
				{
					var key = kv.Key;
					var editor = kv.Value;

					switch (key)
					{
						case "类型": act.Type = (editor as Entry)?.Text ?? act.Type; break;
						case "持续时长":
							if (int.TryParse((editor as Entry)?.Text, out var dur)) act.Duration = dur;
							break;
						case "开始时间": act.StartTime = (editor as DatePicker)?.Date ?? act.StartTime; break;
						case "结束时间": act.EndTime = (editor as DatePicker)?.Date ?? act.EndTime; break;
						case "起点":
							if (int.TryParse((editor as Entry)?.Text, out var sp)) act.StartPoint = sp;
							break;
						case "终点":
							if (int.TryParse((editor as Entry)?.Text, out var ep)) act.EndPoint = ep;
							break;
						case "范围": act.Scope = (editor as Entry)?.Text ?? act.Scope; break;
						case "描述": act.Description = (editor as Entry)?.Text ?? act.Description; break;
						case "视频地址": act.VideoAddress = (editor as Entry)?.Text ?? act.VideoAddress; break;
						case "识别时间": act.CheckTime = (editor as DatePicker)?.Date ?? act.CheckTime; break;
					}
				}

				var db = App.ServiceProvider.GetService<DatabaseService>();
				if (db != null)
				{
					await db.SaveAsync(act);
					isSaveClosed = true;
				}

				await this.CloseAsync();
			}
			catch (Exception ex)
			{
				await Application.Current.MainPage.DisplayAlert("保存失败", ex.Message, "确定");
			}
		};

		cancelBtn.Clicked += async (s, e) => await this.CloseAsync();

		var buttonsLayout = new HorizontalStackLayout
		{
			Spacing = 10,
			Children = { saveBtn, cancelBtn }
		};

		var mainLayout = new VerticalStackLayout
		{
			Spacing = 12,
			Children =
			{
				titleLayout,
				grid,
				buttonsLayout
			}
		};

		frame.Content = mainLayout;
		Content = frame;
	}

	public bool IsSaved()
	{
		return this.isSaveClosed;
	}
}
