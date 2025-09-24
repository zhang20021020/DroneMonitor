using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using System;
using System.Globalization;

namespace DroneMonitor.Converters
{
	/// <summary>
	/// 表格的斑马纹
	/// </summary>
	public class AlternatingRowConverter : IMultiValueConverter
	{
		public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
		{
			if (values[0] is not object item || values[1] is not CollectionView collectionView)
				return Colors.Transparent;

			var index = collectionView.ItemsSource.Cast<object>().ToList().IndexOf(item);
			return index % 2 == 0 ? Colors.White : Color.FromArgb("#F9F9F9"); // 斑马纹
		}

		public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
			=> throw new NotImplementedException();
	}
}
