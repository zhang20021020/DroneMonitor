// using:
// using Esri.ArcGISRuntime.Geometry;
// using Esri.ArcGISRuntime.UI.Controls; // MapView
// using Microsoft.Maui.Controls;
// using Microsoft.Maui.Graphics;

using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Views;
using Esri.ArcGISRuntime.Geometry;
using Esri.ArcGISRuntime.Maui;
using Microsoft.Maui.Graphics;
using Syncfusion.Maui.Core;

namespace Helper;

public class CustomCalloutHelper
{
	//根据传入的key value 动态生成表格
	public static void Show(
	MapView mapView,
	MapPoint location,
	string title,
	Dictionary<string, string> attributes,
	string buttonText = "",
	Action? buttonAction = null)
	{
		var frame = new Frame
		{
			BackgroundColor = Colors.White,
			CornerRadius = 12,
			HasShadow = true,
			Padding = 12,
			MinimumWidthRequest = 260,
			MaximumWidthRequest = 380
		};

		var grid = new Grid
		{
			ColumnDefinitions =
		{
			new ColumnDefinition { Width = new GridLength(100) },
			new ColumnDefinition { Width = GridLength.Star }
		},
			ColumnSpacing = 8,
			RowSpacing = 0  // ✅ 避免斑马纹中间留白
		};

		int rowIndex = 0;

		// 顶部标题行
		var titleLabel = new Label
		{
			Text = title,
			FontAttributes = FontAttributes.Bold,
			FontSize = 16,
			TextColor = Colors.Black
		};

		var closeBtn = new Button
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
		closeBtn.Clicked += (s, e) => mapView.DismissCallout();

		grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		Grid.SetRow(titleLabel, rowIndex);
		Grid.SetColumn(titleLabel, 0);
		grid.Children.Add(titleLabel);

		Grid.SetRow(closeBtn, rowIndex);
		Grid.SetColumn(closeBtn, 1);
		grid.Children.Add(closeBtn);

		rowIndex++;

		// 动态属性行（带斑马纹）
		int attrIndex = 0;
		foreach (var kv in attributes)
		{
			grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

			var rowBg = new Grid
			{
				BackgroundColor = (attrIndex % 2 == 0) ? Colors.White : Color.FromArgb("#F5F5F5"),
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
				TextColor = Colors.Black,
				VerticalOptions = LayoutOptions.Center
			};

			View valueView;

			// ✅ 判断是不是 MP4 链接
			if (!string.IsNullOrEmpty(kv.Value) && kv.Value.EndsWith(".mp4", StringComparison.OrdinalIgnoreCase))
			{
				var linkBtn = new Button
				{
					Text = "▶ 播放视频",
					FontSize = 14,
					TextColor = Colors.Blue,
					BackgroundColor = Colors.Transparent,
					HorizontalOptions = LayoutOptions.Start
				};

				linkBtn.Clicked += async (s, e) =>
				{
					var videoPage = new Helper.VideoPopup(kv.Value);
					await Application.Current.MainPage.Navigation.PushModalAsync(videoPage);
				};
				valueView = linkBtn;
			}	
			else
			{
				// 普通文本
				valueView = new Label
				{
					Text = kv.Value,
					FontSize = 14,
					TextColor = Colors.Black,
					LineBreakMode = LineBreakMode.WordWrap,
					VerticalOptions = LayoutOptions.Center
				};
			}

			rowBg.Children.Add(keyLabel);
			Grid.SetColumn(keyLabel, 0);

			rowBg.Children.Add(valueView);
			Grid.SetColumn(valueView, 1);

			Grid.SetRow(rowBg, rowIndex);
			Grid.SetColumnSpan(rowBg, 2);
			grid.Children.Add(rowBg);

			rowIndex++;
			attrIndex++;
		}

		// 动作按钮
		if (!string.IsNullOrEmpty(buttonText))
		{
			grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

			var actionBtn = new Button
			{
				Text = buttonText,
				BackgroundColor = Colors.SkyBlue,
				TextColor = Colors.White,
				CornerRadius = 8,
				Padding = new Thickness(10, 6),
				HorizontalOptions = LayoutOptions.Start
			};
			actionBtn.Clicked += (s, e) =>
			{
				buttonAction?.Invoke();
				mapView.DismissCallout();
			};

			Grid.SetRow(actionBtn, rowIndex);
			Grid.SetColumn(actionBtn, 1);
			grid.Children.Add(actionBtn);
		}

		frame.Content = grid;
		mapView.ShowCalloutAt(location, frame);
	}


	//直接文本显示
	public static void Show(
	MapView mapView,
	MapPoint location,
	string title,
	string message,
	string buttonText = "",
	Action? buttonAction = null)
	{
		// 卡片外壳
		var frame = new Frame
		{
			BackgroundColor = Colors.White,
			CornerRadius = 12,
			HasShadow = true,
			Padding = 12,
			MinimumWidthRequest = 220,
			MaximumWidthRequest = 320
		};

		// 主 Grid
		var grid = new Grid
		{
			RowDefinitions =
		{
			new RowDefinition { Height = GridLength.Auto }, // 标题行
            new RowDefinition { Height = GridLength.Auto }, // 内容行
            new RowDefinition { Height = GridLength.Auto }  // 操作行
        }
		};

		// 标题 + 关闭按钮
		var titleLayout = new Grid
		{
			ColumnDefinitions =
		{
			new ColumnDefinition { Width = GridLength.Star },
			new ColumnDefinition { Width = GridLength.Auto }
		}
		};

		var titleLabel = new Label
		{
			Text = title,
			FontAttributes = FontAttributes.Bold,
			FontSize = 16,
			VerticalOptions = LayoutOptions.Center
		};

		var closeBtn = new Button
		{
			Text = "✖",
			BackgroundColor = Colors.Transparent,
			TextColor = Colors.Gray,
			FontSize = 14,
			Padding = new Thickness(0),
			WidthRequest = 28,
			HeightRequest = 28,
			HorizontalOptions = LayoutOptions.End,
			VerticalOptions = LayoutOptions.Start
		};
		closeBtn.Clicked += (s, e) => mapView.DismissCallout();

		// ✅ 关键：用 SetColumn/SetRow 再 Add
		Grid.SetColumn(titleLabel, 0);
		Grid.SetRow(titleLabel, 0);
		titleLayout.Children.Add(titleLabel);

		Grid.SetColumn(closeBtn, 1);
		Grid.SetRow(closeBtn, 0);
		titleLayout.Children.Add(closeBtn);

		// 内容
		var messageLabel = new Label
		{
			Text = message,
			FontSize = 14,
			TextColor = Colors.Black,
			LineBreakMode = LineBreakMode.WordWrap
		};

		// 操作按钮（可选）
		View? actionView = null;
		if (!string.IsNullOrEmpty(buttonText))
		{
			var actionBtn = new Button
			{
				Text = buttonText,
				BackgroundColor = Colors.SkyBlue,
				TextColor = Colors.White,
				CornerRadius = 8,
				Padding = new Thickness(10, 6)
			};
			actionBtn.Clicked += (s, e) =>
			{
				buttonAction?.Invoke();
				mapView.DismissCallout();
			};
			actionView = actionBtn;
		}

		// 把子元素放入主 grid（同样用 SetRow/SetColumn）
		Grid.SetRow(titleLayout, 0);
		grid.Children.Add(titleLayout);

		Grid.SetRow(messageLabel, 1);
		grid.Children.Add(messageLabel);

		if (actionView != null)
		{
			Grid.SetRow(actionView, 2);
			grid.Children.Add(actionView);
		}

		frame.Content = grid;

		mapView.ShowCalloutAt(location, frame);
	}


	private static Frame BuildCalloutContent(string title, string message, string? buttonText, Action? buttonAction)
	{
		var layout = new VerticalStackLayout
		{
			Spacing = 6,
			Children =
			{
				new Label { Text = title, FontSize = 16, FontAttributes = FontAttributes.Bold, TextColor = Colors.DarkBlue },
				new Label { Text = message, FontSize = 14, LineBreakMode = LineBreakMode.WordWrap }
			}
		};

		if (!string.IsNullOrEmpty(buttonText))
		{
			var btn = new Button
			{
				Text = buttonText,
				CornerRadius = 10,
				Padding = new Thickness(10, 6),
				BackgroundColor = Colors.SteelBlue,
				TextColor = Colors.White
			};
			if (buttonAction != null)
				btn.Clicked += (_, __) => buttonAction();
			layout.Children.Add(btn);
		}

		return new Frame
		{
			Content = layout,
			Padding = 10,
			CornerRadius = 12,
			HasShadow = true,
			BackgroundColor = Colors.White,
			BorderColor = Colors.LightGray,
			MaximumWidthRequest = 320
		};
	}
}
