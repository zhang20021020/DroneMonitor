using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using System;
using CommunityToolkit.Maui.Views;


#if ANDROID || IOS || WINDOWS || MACCATALYST
using CommunityToolkit.Maui.Views;
#endif

namespace Helper
{
	public class VideoPopup : ContentPage
	{
		private readonly Frame _card;

		public VideoPopup(string videoUrl)
		{
			Title = "视频播放";
			BackgroundColor = new Color(0, 0, 0, 0.6f); // 半透明背景

			var media = new MediaElement
			{
				Source = videoUrl,
				ShouldAutoPlay = true,
				ShouldShowPlaybackControls = true,
				Aspect = Microsoft.Maui.Aspect.AspectFit,
				HorizontalOptions = LayoutOptions.Fill,
				VerticalOptions = LayoutOptions.Fill
			};

			var closeBtn = new Button
			{
				Text = "✖ 关闭",
				BackgroundColor = Colors.Red,
				TextColor = Colors.White,
				CornerRadius = 12,
				Padding = new Thickness(10, 6),
				HorizontalOptions = LayoutOptions.End
			};
			closeBtn.Clicked += async (s, e) => await Navigation.PopModalAsync();

			
			var showPlaybackControlsBtn = new Button
			{
				Text = "🙈",
				BackgroundColor = new Color(0, 0, 0, 0f),// 透明背景,
				TextColor = Colors.White,
				CornerRadius = 12,
				Padding = new Thickness(10, 6),
				HorizontalOptions = LayoutOptions.Start
			};
			showPlaybackControlsBtn.Clicked += (s, e) =>
			{	
				showPlaybackControlsBtn.Text = media.ShouldShowPlaybackControls ? "👁️" : "🙈";
				media.ShouldShowPlaybackControls = !media.ShouldShowPlaybackControls;
			};

			var contentGrid = new Grid
			{
				RowDefinitions =
				{
					new RowDefinition { Height = GridLength.Star },
					new RowDefinition { Height = GridLength.Auto }
				},
				RowSpacing = 8
			};

			contentGrid.Children.Add(media);
			Grid.SetRow(media, 0);

			contentGrid.Children.Add(closeBtn);
			Grid.SetRow(closeBtn, 1);
			contentGrid.Children.Add(showPlaybackControlsBtn);
			Grid.SetRow(showPlaybackControlsBtn, 1);

			_card = new Frame
			{
				Padding = 8,
				CornerRadius = 12,
				HasShadow = true,
				BackgroundColor = Colors.White,
				Content = contentGrid,
				HorizontalOptions = LayoutOptions.Center,
				VerticalOptions = LayoutOptions.Center
			};

			var wrapper = new Grid
			{
				HorizontalOptions = LayoutOptions.Center,
				VerticalOptions = LayoutOptions.Center,
				Children = { _card }
			};

			Content = wrapper;

			// 动态调整窗口大小
			SizeChanged += (s, e) => UpdateCardSize();
		}

		private void UpdateCardSize()
		{
			if (Width > 0 && Height > 0)
			{
				double targetWidth = Width * 0.8;
				double targetHeight = Height * 0.8;

				// 限制宽度 [500, 1000]
				targetWidth = Math.Max(500, Math.Min(1000, targetWidth));
				// 限制高度最大 800
				targetHeight = Math.Min(800, targetHeight);

				_card.WidthRequest = targetWidth;
				_card.HeightRequest = targetHeight;
			}
		}
	}
}
