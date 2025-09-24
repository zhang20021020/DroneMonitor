using System;
using System.Collections.Generic;
using Esri.ArcGISRuntime.Geometry;
using Esri.ArcGISRuntime.Symbology;
using Esri.ArcGISRuntime.UI;
using Esri.ArcGISRuntime.Maui;
using System.Drawing;

namespace GISHelper
{
	public enum MeasureMode
	{
		Distance,
		Area
	}

	public class MeasureTool : IDisposable
	{
		private readonly MapView _mapView;
		private readonly GraphicsOverlay _graphicsOverlay = new();
		private readonly List<MapPoint> _points = new();

		private bool _isSubscribed = false;

		//橡皮筋效果
		private Graphic? _rubberLineGraphic;


		public MeasureMode CurrentMode { get; private set; }
		public bool IsActive { get; private set; }

		public event Action<bool>? CanUndoChanged;
			

		public event Action<string>? ResultChanged;

		public MeasureTool(MapView mapView, MeasureMode mode = MeasureMode.Distance)
		{
			_mapView = mapView ?? throw new ArgumentNullException(nameof(mapView));
			CurrentMode = mode;

			// 添加 overlay，但不订阅事件（订阅由 SetActive 控制）
			_mapView.GraphicsOverlays.Add(_graphicsOverlay);
		}

		private void RaiseCanUndoChanged()
		{
			CanUndoChanged?.Invoke(_points.Count > 0);
		}

		/// <summary>
		/// 激活或停用测量响应（订阅/退订 GeoViewTapped）
		/// </summary>
		public void SetActive(bool active)
		{
			if (active == IsActive) return;

			IsActive = active;
			if (IsActive) Subscribe();
			else Unsubscribe();
		}

		/// <summary>
		/// 切换测量模式（会重置当前测量）
		/// </summary>
		public void SetMode(MeasureMode mode)
		{
			CurrentMode = mode;
			Reset();
		}

		private void Subscribe()
		{
			if (_isSubscribed) return;
			_mapView.GeoViewTapped += OnMapTapped;			
			_isSubscribed = true;
		}

		private void Unsubscribe()
		{
			if (!_isSubscribed) return;
			_mapView.GeoViewTapped -= OnMapTapped;
			//_mapView -= OnTouchMoved;  // ✅ 适配 MAUI
			_isSubscribed = false;
		}

		/// <summary>
		/// 这个还没有用
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void OnTouchMoved(object? sender, GeoViewInputEventArgs e)
		{
			if (!IsActive) return;
			if (_points.Count == 0) return;

			var currentLocation = e.Location;
			if (currentLocation == null) return;

			var tempLine = new Polyline(new List<MapPoint> { _points[^1], currentLocation });

			if (_rubberLineGraphic == null)
			{
				var lineSymbol = new SimpleLineSymbol(SimpleLineSymbolStyle.Dash, Color.LightGray, 2);
				_rubberLineGraphic = new Graphic(tempLine, lineSymbol);
				_graphicsOverlay.Graphics.Add(_rubberLineGraphic);
			}
			else
			{
				_rubberLineGraphic.Geometry = tempLine;
			}
		}

		private void OnMapTapped(object? sender, GeoViewInputEventArgs e)
		{
			// 双重保险：只有激活时才处理
			if (!IsActive) return;

			var point = e.Location;
			if (point == null) return;

			_points.Add(point);

			// 绘制点
			var pointSymbol = new SimpleMarkerSymbol(SimpleMarkerSymbolStyle.Circle, Color.Red, 6);
			_graphicsOverlay.Graphics.Add(new Graphic(point, pointSymbol));

			RaiseCanUndoChanged(); // ✅ 新增

			if (CurrentMode == MeasureMode.Distance && _points.Count >= 2)
			{
				DrawPolyline();
			}
			else if (CurrentMode == MeasureMode.Area && _points.Count >= 3)
			{
				DrawPolygon();
			}
			else
			{
				// 如果还没达到最小点数，清空结果显示
				ResultChanged?.Invoke(string.Empty);
			}
		}

		private void DrawPolyline()
		{
			// 移除上一次绘制的线（保留点），以实现每次只显示当前线
			RemoveGraphicsOfType<Polyline>();

			var polyline = new Polyline(_points);
			var lineSymbol = new SimpleLineSymbol(SimpleLineSymbolStyle.Solid, Color.Yellow, 2);
			_graphicsOverlay.Graphics.Add(new Graphic(polyline, lineSymbol));

			// 采用地理测量（米/公里可按需改）
			var lengthMeters = GeometryEngine.LengthGeodetic(polyline, LinearUnits.Meters, GeodeticCurveType.Geodesic);
			string text = lengthMeters >= 1000
				? $"长度: {lengthMeters / 1000.0:F2} km"
				: $"长度: {lengthMeters:F2} m";

			ResultChanged?.Invoke(text);
		}

		private void DrawPolygon()
		{
			// 移除上一次绘制的面
			RemoveGraphicsOfType<Polygon>();

			var polygon = new Polygon(_points);
			var fillSymbol = new SimpleFillSymbol(SimpleFillSymbolStyle.Solid,
				Color.FromArgb(80, 0, 0, 255),
				new SimpleLineSymbol(SimpleLineSymbolStyle.Solid, Color.Blue, 2));
			_graphicsOverlay.Graphics.Add(new Graphic(polygon, fillSymbol));

			var areaSqMeters = GeometryEngine.AreaGeodetic(polygon, AreaUnits.SquareMeters, GeodeticCurveType.Geodesic);
			string text;
			if (areaSqMeters >= 1_000_000)
				text = $"面积: {areaSqMeters / 1_000_000.0:F4} km²";
			else if (areaSqMeters >= 10_000)
				text = $"面积: {areaSqMeters / 10_000.0:F2} ha";
			else
				text = $"面积: {areaSqMeters:F2} m²";

			ResultChanged?.Invoke(text);
		}

		private void RemoveGraphicsOfType<T>() where T : Geometry
		{
			var toRemove = new List<Graphic>();
			foreach (var g in _graphicsOverlay.Graphics)
			{
				if (g.Geometry is T) toRemove.Add(g);
			}
			foreach (var r in toRemove) _graphicsOverlay.Graphics.Remove(r);
		}

		/// <summary>
		/// 重置（清空全部）
		/// </summary>
		public void Reset()
		{
			_points.Clear();
			_graphicsOverlay.Graphics.Clear();
			ResultChanged?.Invoke(string.Empty);
			RaiseCanUndoChanged(); // ✅ 新增
		}

		/// <summary>
		/// 释放资源并退订事件
		/// </summary>
		public void Dispose()
		{
			Unsubscribe();
			if (_mapView.GraphicsOverlays.Contains(_graphicsOverlay))
				_mapView.GraphicsOverlays.Remove(_graphicsOverlay);
		}

		/// <summary>
		/// 撤销最后一个点
		/// </summary>
		public void UndoLastPoint()
		{
			if (_points.Count == 0)
				return;

			// 移除最后一个点
			_points.RemoveAt(_points.Count - 1);

			// 移除 GraphicsOverlay 里的最后一个点
			// 注意点和线/面是分开的，所以这里只移除点
			for (int i = _graphicsOverlay.Graphics.Count - 1; i >= 0; i--)
			{
				if (_graphicsOverlay.Graphics[i].Geometry is MapPoint)
				{
					_graphicsOverlay.Graphics.RemoveAt(i);
					break;
				}
			}

			// 根据剩余点数重新绘制
			if (CurrentMode == MeasureMode.Distance && _points.Count >= 2)
			{
				DrawPolyline();
			}
			else if (CurrentMode == MeasureMode.Area && _points.Count >= 3)
			{
				DrawPolygon();
			}
			else
			{
				// 点数不够了，清空结果
				RemoveGraphicsOfType<Polyline>();
				RemoveGraphicsOfType<Polygon>();
				ResultChanged?.Invoke(string.Empty);
			}

			RaiseCanUndoChanged(); // ✅ 新增
		}

	}
}
