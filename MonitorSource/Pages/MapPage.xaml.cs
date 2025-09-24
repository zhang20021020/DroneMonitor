//   Copyright 2023 Esri
//   Licensed under the Apache License, Version 2.0 (the "License");
//   you may not use this file except in compliance with the License.
//   You may obtain a copy of the License at
//
//   https://www.apache.org/licenses/LICENSE-2.0
//
//   Unless required by applicable law or agreed to in writing, software
//   distributed under the License is distributed on an "AS IS" BASIS,
//   WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
//   See the License for the specific language governing permissions and
//   limitations under the License.
using DroneMonitor.Models;
using DroneMonitor.Services;
using DroneMonitor.ViewModels;
using Esri.ArcGISRuntime.Data;
using Esri.ArcGISRuntime.Geometry;
using Esri.ArcGISRuntime.Mapping;
using Esri.ArcGISRuntime.Maui;
using Esri.ArcGISRuntime.Portal;
using Esri.ArcGISRuntime.Symbology;
using Esri.ArcGISRuntime.UI;
using GISHelper;
using Markdig.Extensions.Tables;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Reflection.PortableExecutable;
using System.Xml.Linq;
using static Microsoft.Maui.ApplicationModel.Permissions;
using static SQLite.SQLite3;
namespace DroneMonitor.Pages;

[QueryProperty(nameof(itemId), "itemId")]
public partial class MapPage : ContentPage
{
	private MapViewModel _viewModel;

	private bool _isDrawerOpen = false;

	private bool _legendVisible = false;

	//用于页面跳转时候接收参数
	public string itemId { get; set; }

	private bool _isMeasureActive = false;
	private MeasureTool _measureTool;



	//helm add 2025.8.26
	// Hold a reference to the OGC feature collection table.
	private OgcFeatureCollectionTable _featureTable;
	
	//helm add 2025.8.26
	
	public MapPage()
    {
        InitializeComponent();

		// 创建 ViewModel 实例，并绑定
		_viewModel = new MapViewModel();
		BindingContext = _viewModel;
		MainMapView.Map = _viewModel.Map;

		//下面是测量工具
		// 创建 measure tool（默认模式）
		_measureTool = new MeasureTool(MainMapView, MeasureMode.Distance);

		// 初始为未激活（只有当用户按下 MeasureToggleButton 时才激活）
		_measureTool.SetActive(false);

		_measureTool.ResultChanged += result =>
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				ResultLabel.Text = string.IsNullOrWhiteSpace(result) ? "" : result;
			});
		};

		_measureTool.CanUndoChanged += canUndo =>
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				UndoButton.IsEnabled = canUndo;
			});
		};



		Initialize();
	}

	private void Initialize()
	{
		// Create the map with topographic basemap.
		//Map = new Map(BasemapStyle.ArcGISTopographic);
		// Constants for the service URL and collection id.
		//const string ServiceUrl = "https://demo.ldproxy.net/daraa";

		// Note that the service defines the collection id which can be accessed via OgcFeatureCollectionInfo.CollectionId.
		//const string CollectionId = "TransportationGroundCrv";
		//this.LoadOgcLayer(ServiceUrl, CollectionId);

		LoadWarningFeatureLayer();
		//test
		//Esri.ArcGISRuntime.Toolkit.Maui.
		//var geoJsonDataSource = new GeoJSONDataSource(new Uri("data.geojson"));
		//var featureLayer = new FeatureLayer(geoJsonDataSource);
		// 示例GeoJSON字符串
		//string geoJsonString = @"{""type"":""FeatureCollection"",""features"":[{""type"":""Feature"",""geometry"":{""type"":""Point"",""coordinates"":[120.12, 30.16]},""properties"":{""prop0"":""value0""}}]}";

		//// 使用 FeatureCollection 从 GeoJSON 创建 dataset			
		//FeatureCollection collection = FeatureCollection.FromJson(geoJsonString);
		//FeatureCollectionLayer layer = new FeatureCollectionLayer(collection);
		//MainMapView.Map.OperationalLayers.Add(layer);
		//// 创建要素集合并添加要素
		//var featureCollectionTable = new FeatureCollectionTable(collection);
		//var featureLayer = new FeatureLayer(featureCollectionTable);
		//featureLayer.Renderer = new SimpleRenderer(new SimpleMarkerSymbol(SimpleMarkerSymbolStyle.Circle, System.Drawing.Color.Red, 10)); // 设置符号样式

		//// 例子：你可以切换成本地或在线地址
		//string localFileName = "sample.geojson";
		//string onlineUrl = "https://raw.githubusercontent.com/glynnbird/usstatesgeojson/master/california.geojson";
		//// 自动选择
		//LoadGeoJsonLayer(onlineUrl);   // 如果要本地，就改成 localFileName

		//this.LoadGeoJsonLayer(onlineUrl);

		// 注册点击事件
		MainMapView.GeoViewTapped += OnMapTapped;
	}

	private async void OnToggleDrawerClicked(object sender, EventArgs e)
	{
		if (_isDrawerOpen)
		{
			// 关闭抽屉
			await LayerDrawer.TranslateTo(-220, 0, 250, Easing.CubicIn);
			_isDrawerOpen = false;
		}
		else
		{
			// 打开抽屉
			await LayerDrawer.TranslateTo(0, 0, 250, Easing.CubicOut);
			_isDrawerOpen = true;
		}
	}

	private async void LoadWarningFeatureCollectionLayer()
	{
		// 1) 定义内存要素表的结构（字段 + 几何类型 + 空间参考）
		var fields = new List<Field>
		{
			new Field(FieldType.Int64,   "Id", "Id",  16),
			new Field(FieldType.Text,   "Type", "Type",  100),
			//new Field(FieldType.Float32, "Lat",  "Lat",   8),
			//new Field(FieldType.Float32, "Lon",  "Lon",   8),
		};

		var fct = new FeatureCollectionTable(fields, GeometryType.Point, SpatialReferences.Wgs84)
		{
			// 渲染：红色圆点，半径 10
			Renderer = new SimpleRenderer(
			new SimpleMarkerSymbol(SimpleMarkerSymbolStyle.Circle, System.Drawing.Color.Red, 10))
		};


		//2. 读取数据
		var Database = App.ServiceProvider.GetService<DatabaseService>();

		List<WarningAct> list = await Database?.GetAsync();
		if (list != null && list.Count > 0)
		{
			foreach (WarningAct item in list)
			{
				string strLoc = item.Scope.ToString();
				if (!string.IsNullOrEmpty(strLoc))
				{
					int start = strLoc.IndexOf("(");
					string latlon = strLoc.Substring(start + 1, strLoc.IndexOf(")") - start - 1);
					string[] s = latlon.Trim().Split(new char[] { ' ' });
					if(s.Length == 2)
					{
						double lat = double.Parse(s[1]);
						double lon = double.Parse(s[0]);


						// 3. 创建点和要素
						var point = new MapPoint(lon, lat, SpatialReferences.Wgs84);
						var feature = fct.CreateFeature();
						feature.Geometry = point;
						
						feature.SetAttributeValue("Id", (Int64)item.Id);
						feature.SetAttributeValue("Type", item.Type);
						//feature.SetAttributeValue("Lat", lat);
						//feature.SetAttributeValue("Lon", lon);

						await fct.AddFeatureAsync(feature);
					}

				}
			}

			// 4. 创建 FeatureLayer 这个要出错的
			//var featureLayer = new FeatureLayer(fct)
			//{
			//	Renderer = new SimpleRenderer(
			//		new SimpleMarkerSymbol(SimpleMarkerSymbolStyle.Circle, System.Drawing.Color.Red, 10))
			//};
			//var fcLayer = featureLayer;

			//// 4) 用表构建 FeatureCollectionLayer 并添加到地图
			var featureCollection = new FeatureCollection();
			featureCollection.Tables.Add(fct);
			var fcLayer = new FeatureCollectionLayer(featureCollection);

			// 5. 添加到地图
			MainMapView?.Map?.OperationalLayers.Add(fcLayer);
									
			// 可选：缩放到图层范围
			// 6) 缩放到数据范围
			await fcLayer.LoadAsync();
			if (fcLayer.FullExtent != null)
				await MainMapView.SetViewpointGeometryAsync(fcLayer.FullExtent, 50);

			
		}
	}

	private async void LoadWarningFeatureLayer()
	{
		string layerName = "结果图层";
		// 1) 定义内存要素表的结构（字段 + 几何类型 + 空间参考）
		var fields = new List<Field>
		{
			new Field(FieldType.Int64,   "Id", "Id",  16),
			new Field(FieldType.Text,   "Type", "类型",  100),
			new Field(FieldType.Int32,   "Duration", "时长",  4),
			new Field(FieldType.Text,   "StartTime", "开始时间",  100),
			new Field(FieldType.Text,   "EndTime", "结束时间",  100),
			new Field(FieldType.Int32,   "StartPoint", "起点",  4),
			new Field(FieldType.Int32,   "EndPoint", "终点",  4),
			new Field(FieldType.Text,   "CheckTime", "识别时间",  100),
			new Field(FieldType.Text,   "Description", "描述",  100),
			new Field(FieldType.Text,   "VideoAddress", "视频地址",  100),
		};
		//Renderer renderer = new SimpleRenderer(new SimpleMarkerSymbol(
		//		SimpleMarkerSymbolStyle.Circle, System.Drawing.Color.Red, 10));
		
		var renderer = new UniqueValueRenderer
		{
			FieldNames = { "Type" },
			DefaultLabel = "其他类型",
			DefaultSymbol = new SimpleMarkerSymbol(SimpleMarkerSymbolStyle.Circle, System.Drawing.Color.Red, 15)
		};

		

		// 获取本地图片路径（MAUI 资源）
		// 打开本地图片为 Stream
		// UniqueValueRenderer
		string dir = "Resources/Images/MapImages/"; //注意这个是从资源目录复制到目标目录，还是有Resources/Images/MapImages
		string imageFile = dir + "swim.png";		
		if (await FileSystem.AppPackageFileExistsAsync(imageFile))
		{
			var stream = await FileSystem.OpenAppPackageFileAsync(imageFile);
			var symbol = await PictureMarkerSymbol.CreateAsync(stream);
			symbol.Width = 30;
			symbol.Height = 30;
			renderer.UniqueValues.Add(new UniqueValue("水域游泳", "游泳", symbol, new[] { "游泳" }));
		}

		imageFile = dir + "dig.png";
		if (await FileSystem.AppPackageFileExistsAsync(imageFile))
		{
			var stream = await FileSystem.OpenAppPackageFileAsync(imageFile);
			var symbol = await PictureMarkerSymbol.CreateAsync(stream);
			symbol.Width = 30;
			symbol.Height = 30;
			renderer.UniqueValues.Add(new UniqueValue("挖掘机开挖施工", "开挖施工", symbol, new[] { "开挖施工" }));
		}

		imageFile = dir + "rubbish.png";
		if (await FileSystem.AppPackageFileExistsAsync(imageFile))
		{
			var stream = await FileSystem.OpenAppPackageFileAsync(imageFile);
			var symbol = await PictureMarkerSymbol.CreateAsync(stream);
			symbol.Width = 30;
			symbol.Height = 30;
			renderer.UniqueValues.Add(new UniqueValue("固体废弃物倾倒", "废弃物倾倒", symbol, new[] { "废弃物倾倒" }));
		}

		imageFile = dir + "burn.png";
		if (await FileSystem.AppPackageFileExistsAsync(imageFile))
		{
			var stream = await FileSystem.OpenAppPackageFileAsync(imageFile);
			var symbol = await PictureMarkerSymbol.CreateAsync(stream);
			symbol.Width = 30;
			symbol.Height = 30;
			renderer.UniqueValues.Add(new UniqueValue("秸秆燃烧", "秸秆燃烧", symbol, new[] { "秸秆燃烧" }));
		}

		imageFile = dir + "fishing.png";
		if (await FileSystem.AppPackageFileExistsAsync(imageFile))
		{
			var stream = await FileSystem.OpenAppPackageFileAsync(imageFile);
			var symbol = await PictureMarkerSymbol.CreateAsync(stream);
			symbol.Width = 30;
			symbol.Height = 30;
			renderer.UniqueValues.Add(new UniqueValue("钓鱼", "钓鱼", symbol, new[] { "钓鱼" }));
		}

		//为了防止多次加载（特别是刷新的时候）
		//先找到并删除目标图层，再加
		var layersToRemove = MainMapView.Map.OperationalLayers
						.Where(l => l.Name == layerName)
						.ToList();
		if (layersToRemove != null && layersToRemove.Count > 0)
		{
			foreach (var layer1 in layersToRemove)
			{
				MainMapView.Map.OperationalLayers.Remove(layer1);
			}
		}
		var layer = await CustomCalloutHelper.CreateFeatureLayer(MainMapView.Map, layerName, fields, GeometryType.Point, renderer);
		if (layer == null)
			return;

		//2. 读取数据
		var Database = App.ServiceProvider.GetService<DatabaseService>();

		if (Database == null)
			return;

		List<WarningAct> list = await Database.GetAsync();
		if (list != null && list.Count > 0)
		{
			foreach (WarningAct item in list)
			{
				string strLoc = item.Scope.ToString();
				if (!string.IsNullOrEmpty(strLoc))
				{
					int start = strLoc.IndexOf("(");
					string latlon = strLoc.Substring(start + 1, strLoc.IndexOf(")") - start - 1);
					string[] s = latlon.Trim().Split(new char[] { ' ' });
					if (s.Length == 2)
					{
						double lat = double.Parse(s[1]);
						double lon = double.Parse(s[0]);

						if (layer.FeatureTable == null)
							break;
						// 3. 创建点和要素
						var point = new MapPoint(lon, lat, SpatialReferences.Wgs84);
						var feature = layer.FeatureTable.CreateFeature();
						feature.Geometry = point;

						feature.SetAttributeValue("Id", (Int64)item.Id);
						feature.SetAttributeValue("Type", item.Type);
						feature.SetAttributeValue("Duration", item.Duration);
						feature.SetAttributeValue("StartTime", (item.StartTime.Equals(DateTime.MinValue)) ? DateTime.Today.ToString() : item.StartTime.ToString());
						feature.SetAttributeValue("EndTime", (item.EndTime.Equals(DateTime.MinValue)) ? DateTime.Today.ToString() : item.EndTime.ToString());
						feature.SetAttributeValue("StartPoint", item.StartPoint);
						feature.SetAttributeValue("EndPoint", item.EndPoint);
						feature.SetAttributeValue("CheckTime", (item.CheckTime.Equals(DateTime.MinValue)) ? DateTime.Today.ToString() : item.CheckTime.ToString());
						feature.SetAttributeValue("Description", item.Description);
						feature.SetAttributeValue("VideoAddress", item.VideoAddress);

						await layer.FeatureTable.AddFeatureAsync(feature);
					}
				}
			}
			
			// 可选：缩放到图层范围
			// 缩放到数据范围
			await layer.LoadAsync();

			//去掉重复
			List<LayerItem> listItems = _viewModel.Layers.Where(l => l.Name == layerName).ToList();
			if (listItems != null && listItems.Count > 0)
			{
				foreach (var item in listItems)
				{
					_viewModel.Layers.Remove(item);
				}
			}
			//添加到图层控制
			_viewModel.Layers.Insert(0,new LayerItem(layerName, layer));

			if (layer.FullExtent != null)
				await MainMapView.SetViewpointGeometryAsync(layer.FullExtent, 50);			
		}
	}

	private async void LoadWarningFeatureLayer2()
	{
		// 1) 定义内存要素表的结构（字段 + 几何类型 + 空间参考）
		var fields = new List<Field>
		{
			new Field(FieldType.Int64,   "Id", "Id",  16),
			new Field(FieldType.Text,   "Type", "Type",  100),
			//new Field(FieldType.Float32, "Lat",  "Lat",   8),
			//new Field(FieldType.Float32, "Lon",  "Lon",   8),
		};

		var fct = new FeatureCollectionTable(fields, GeometryType.Point, SpatialReferences.Wgs84)
		{
			// 渲染：红色圆点，半径 10
			Renderer = new SimpleRenderer(
			new SimpleMarkerSymbol(SimpleMarkerSymbolStyle.Circle, System.Drawing.Color.Red, 10))
		};


		//2. 读取数据
		var Database = App.ServiceProvider.GetService<DatabaseService>();

		List<WarningAct> list = await Database.GetAsync();
		if (list != null && list.Count > 0)
		{
			foreach (WarningAct item in list)
			{
				string strLoc = item.Scope.ToString();
				if (!string.IsNullOrEmpty(strLoc))
				{
					int start = strLoc.IndexOf("(");
					string latlon = strLoc.Substring(start + 1, strLoc.IndexOf(")") - start - 1);
					string[] s = latlon.Trim().Split(new char[] { ' ' });
					if (s.Length == 2)
					{
						double lat = double.Parse(s[1]);
						double lon = double.Parse(s[0]);


						// 3. 创建点和要素
						var point = new MapPoint(lon, lat, SpatialReferences.Wgs84);
						var feature = fct.CreateFeature();
						feature.Geometry = point;

						feature.SetAttributeValue("Id", (Int64)item.Id);
						feature.SetAttributeValue("Type", item.Type);
						//feature.SetAttributeValue("Lat", lat);
						//feature.SetAttributeValue("Lon", lon);

						await fct.AddFeatureAsync(feature);
					}

				}
			}

			// 4. 创建 FeatureLayer
			//var featureLayer = new FeatureLayer(fct)
			//{
			//	Renderer = new SimpleRenderer(
			//		new SimpleMarkerSymbol(SimpleMarkerSymbolStyle.Circle, System.Drawing.Color.Red, 10))
			//};
			//var fcLayer = featureLayer;

			//// 4) 用表构建 FeatureCollectionLayer 并添加到地图
			var featureCollection = new FeatureCollection();
			featureCollection.Tables.Add(fct);
			var fcLayer = new FeatureCollectionLayer(featureCollection);



			// 5. 添加到地图
			MainMapView.Map.OperationalLayers.Add(fcLayer);


			// 可选：缩放到图层范围
			// 6) 缩放到数据范围
			await fcLayer.LoadAsync();


			FeatureLayer featureLayer = fcLayer.Layers.First() as FeatureLayer;
			FeatureLayer fLayer = featureLayer.Clone() as FeatureLayer;
			// 设置样式
			fLayer.Renderer = new SimpleRenderer(new SimpleMarkerSymbol(
				SimpleMarkerSymbolStyle.Circle, System.Drawing.Color.Red, 10));

			MainMapView.Map.OperationalLayers.Remove(fcLayer);
			MainMapView.Map.OperationalLayers.Add(fLayer);

			if (fLayer.FullExtent != null)
				await MainMapView.SetViewpointGeometryAsync(fLayer.FullExtent, 50);
		}
	}


	private async void LoadOgcLayer(string ServiceUrl, string CollectionId)
	{
		try
		{
			if (MainMapView == null || MainMapView.Map == null)
			{
				return;
			}
			// Create the feature table from URI and collection id.
			_featureTable = new OgcFeatureCollectionTable(new Uri(ServiceUrl), CollectionId);

			if (_featureTable == null)
				return;

			// Set the feature request mode to manual (only manual is currently supported).
			// In this mode, you must manually populate the table - panning and zooming won't request features automatically.
			_featureTable.FeatureRequestMode = FeatureRequestMode.ManualCache;

			// Load the table.
			await _featureTable.LoadAsync();

			// Create a feature layer to visualize the OAFeat features.
			FeatureLayer ogcFeatureLayer = new FeatureLayer(_featureTable);

			// Apply a renderer.
			ogcFeatureLayer.Renderer = new SimpleRenderer(new SimpleLineSymbol(SimpleLineSymbolStyle.Solid, System.Drawing.Color.Blue, 3));

			// Add the layer to the map.
			MainMapView.Map.OperationalLayers.Add(ogcFeatureLayer);

			

			// Use the navigation completed event to populate the table with the features needed for the current extent.
			MainMapView.NavigationCompleted += MapView_NavigationCompleted;

			
			// Zoom to a small area within the dataset by default.
			Envelope datasetExtent = _featureTable.Extent;
			if (datasetExtent != null && !datasetExtent.IsEmpty)
			{
				await MainMapView.SetViewpointGeometryAsync(new Envelope(datasetExtent.GetCenter(), datasetExtent.Width / 3, datasetExtent.Height / 3));
			}
		}
		catch (Exception ex)
		{
			await Application.Current?.Windows[0]?.Page?.DisplayAlert("Error", ex.Message, "OK");
		}
	}

	private async void MapView_NavigationCompleted(object sender, EventArgs e)
	{
		// Show the loading bar.
		//LoadingProgressBar.IsVisible = true;

		// Get the current extent.
		Envelope currentExtent = MainMapView?.VisibleArea?.Extent;

		// Create a query based on the current visible extent.
		QueryParameters visibleExtentQuery = new QueryParameters();
		visibleExtentQuery.Geometry = currentExtent;
		visibleExtentQuery.SpatialRelationship = SpatialRelationship.Intersects;

		// Set a limit of 5000 on the number of returned features per request,
		// because the default on some services could be as low as 10.
		visibleExtentQuery.MaxFeatures = 5000;

		try
		{
			// Populate the table with the query, leaving existing table entries intact.
			// Setting outFields to null requests all fields.
			await _featureTable.PopulateFromServiceAsync(visibleExtentQuery, false, null);
		}
		catch (Exception ex)
		{
			await Application.Current.Windows[0].Page.DisplayAlert("Couldn't populate table.", ex.Message, "OK");
		}
		finally
		{
			// Hide the loading bar.
			//LoadingProgressBar.IsVisible = false;
		}
	}

	private async void OnMapTapped(object? sender, GeoViewInputEventArgs e)
	{
		try
		{
			// 在点击位置 Identify 图层
			var identifyResult = await MainMapView.IdentifyLayersAsync(e.Position, 10, false);

			if (identifyResult.Count > 0)
			{
				IdentifyLayerResult rst = identifyResult.First();
				if (rst.LayerContent is FeatureCollectionLayer fcLayer)
				{
					foreach (var subLayer in fcLayer.Layers)
					{
						if (subLayer is FeatureLayer featureLayer)
						{
							// 可以操作这个子 FeatureLayer
							var it = await MainMapView.IdentifyLayerAsync(featureLayer, e.Position, 5, false);
							if (it.GeoElements.Any())
							{
								var feature = it.GeoElements.FirstOrDefault() as Feature;
								if (feature != null)
									CustomCalloutHelper.HightPopupFeature(MainMapView,featureLayer,feature, true, (MapPoint)e.Location);								
							}
						}
					}
				}
				else
				{
					// 找到第一个要素
					var geoElement = identifyResult.First().GeoElements.FirstOrDefault();

					if (geoElement is Feature feature)
					{
						//下面是高亮
						Layer layer = feature.FeatureTable.Layer;
						if (layer is FeatureLayer featureLayer && feature.FeatureTable != null)
						{
							CustomCalloutHelper.HightPopupFeature(MainMapView, featureLayer, feature, true, (MapPoint)e.Location);
						}
					}
				}
				
			}
		}
		catch (Exception ex)
		{
			await DisplayAlert("Error", ex.Message, "OK");
		}
	}

	private async void LoadGeoJsonLayer(string source)
	{
		try
		{
			Uri geoJsonUri;
			string strGeoJson;

			if (source.StartsWith("http", StringComparison.OrdinalIgnoreCase))
			{
				// 网络 URL
				geoJsonUri = new Uri(source);
			}
			else
			{
				// 本地文件：先复制到 AppDataDirectory
				string localPath = Path.Combine(FileSystem.AppDataDirectory, source);

				if (!File.Exists(localPath))
				{
					var assembly = typeof(MapPage).Assembly;
					using var stream = assembly.GetManifestResourceStream($"MauiGeoJsonDemo.Resources.Raw.{source}");
					if (stream == null)
						throw new FileNotFoundException($"找不到嵌入的 GeoJSON 文件 {source}");

					using var file = File.Create(localPath);
					stream.CopyTo(file);
				}

				geoJsonUri = new Uri(localPath);				
			}
			// 读取内容
			strGeoJson = await UriToStringAsync(geoJsonUri);

			//FeatureCollectionTable pointsTable = new FeatureCollectionTable(null, GeometryType.Point, SpatialReferences.Wgs84);
			//pointsTable.Renderer = CreateRenderer(GeometryType.Point);
			
			// 创建 GeoJSON 图层
			//var geoJsonLayer = new GeoJsonLayer(geoJsonUri);			
			FeatureCollection collection = FeatureCollection.FromJson(strGeoJson);
			FeatureCollectionLayer geoJsonLayer = new FeatureCollectionLayer(collection);
			

			await geoJsonLayer.LoadAsync();

			//MainMapView.Map.OperationalLayers.Clear();
			MainMapView.Map.OperationalLayers.Add(geoJsonLayer);

			// 缩放到图层范围
			if (geoJsonLayer.FullExtent != null)
				await MainMapView.SetViewpointGeometryAsync(geoJsonLayer.FullExtent, 50);
		}
		catch (Exception ex)
		{
			await DisplayAlert("Error", ex.Message, "OK");
		}
	}

	private Renderer CreateRenderer(GeometryType rendererType)
	{
		// Return a simple renderer to match the geometry type provided
		Symbol? sym = null;

		switch (rendererType)
		{
			case GeometryType.Point:
			case GeometryType.Multipoint:
				// Create a marker symbol
				sym = new SimpleMarkerSymbol(SimpleMarkerSymbolStyle.Triangle, System.Drawing.Color.Red, 18);
				break;

			case GeometryType.Polyline:
				// Create a line symbol
				sym = new SimpleLineSymbol(SimpleLineSymbolStyle.Dash, System.Drawing.Color.Green, 3);
				break;

			case GeometryType.Polygon:
				// Create a fill symbol
				SimpleLineSymbol lineSym = new SimpleLineSymbol(SimpleLineSymbolStyle.Solid, System.Drawing.Color.DarkBlue, 2);
				sym = new SimpleFillSymbol(SimpleFillSymbolStyle.DiagonalCross, System.Drawing.Color.Cyan, lineSym);
				break;

			default:
				break;
		}

		// Return a new renderer that uses the symbol created above
		return new SimpleRenderer(sym);
	}

	public static async Task<string> UriToStringAsync(Uri uri)
	{
		if (uri.IsFile)
		{
			return File.ReadAllText(uri.LocalPath);
		}
		else if (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
		{
			using var httpClient = new HttpClient();
			return await httpClient.GetStringAsync(uri);
		}
		else
		{
			throw new NotSupportedException($"不支持的 URI 类型: {uri.Scheme}");
		}
	}

	private void HightLightFeature(string itemId)
	{
		if (string.IsNullOrEmpty(itemId))
			return;

		bool bFound = false;
		//找到对应的Feature
		foreach (Layer layer in MainMapView.Map.AllLayers)
		{
			if (bFound) //找到了就结束
				break;
			if (layer is FeatureLayer featureLayer)
			{
				string whereClause = "Id=" + itemId;
				CustomCalloutHelper.HightPopupFeature(MainMapView, featureLayer, whereClause);				
			}
			else if (layer is FeatureCollectionLayer fcLayer)
			{
				foreach (Layer layer1 in fcLayer.Layers)
				{
					if (layer1 is FeatureLayer featureLayer1)
					{
						string whereClause = "Id=" + itemId;
						CustomCalloutHelper.HightPopupFeature(MainMapView, featureLayer1, whereClause);
					}
				}

			}
		}
	}


	/// <summary>
	/// 窗口显示都会调用这个函数
	/// 注意第一次显示的时候itemId为null，传不过来
	/// </summary>
	protected async override void OnAppearing()
	{		
		base.OnAppearing();
		//HightLightFeature(itemId);


		// 让 OverviewMap 使用同一个 Basemap,OverviewMap默认是Arcgis地图	

		var imgLayer = _viewModel.CreateTdtImgLayer();
		var ciaLayer = _viewModel.CreateTdtCiaLayer();
													   	
		var overviewBasemap = new Basemap(imgLayer);
		overviewBasemap.ReferenceLayers.Add(ciaLayer);
		OverviewMapControl.Map.Basemap = overviewBasemap;

		//下面是搜索绑定

	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		base.OnNavigatedTo(args);

		if (!string.IsNullOrEmpty(itemId))
		{
			HightLightFeature(itemId);
		}
	}

	private void OnRefreshClicked(object sender, EventArgs e)
	{
		LoadWarningFeatureLayer();

	}

	private LayerItem _draggedItem;

	private void OnDragStarting(object sender, DragStartingEventArgs e)
	{
		if (sender is Element element && element.BindingContext is LayerItem item)
		{
			_draggedItem = item;
			e.Data.Properties.Add("LayerItem", item);
		}
	}

	private void OnDrop(object sender, DropEventArgs e)
	{
		if (sender is Element element && element.BindingContext is LayerItem targetItem && _draggedItem != null)
		{
			var layers = _viewModel.Layers;
			int oldIndex = layers.IndexOf(_draggedItem);
			int newIndex = layers.IndexOf(targetItem);

			if (oldIndex != newIndex)
			{
				layers.Move(oldIndex, newIndex);

				// 同步到 Map.OperationalLayers（注意要倒序写回）
				_viewModel.SyncLayerOrder();
			}
		}
		_draggedItem = null;
	}

	private async void OnToggleLegendClicked(object sender, EventArgs e)
	{
		if (_legendVisible)
		{
			// 隐藏
			await LegendDrawer.TranslateTo(260, 0, 250, Easing.CubicIn);
			_legendVisible = false;
		}
		else
		{
			// 显示
			await LegendDrawer.TranslateTo(0, 0, 250, Easing.CubicOut);
			_legendVisible = true;
		}
	}

	#region 测量工具
	private void OnDistanceClicked(object sender, EventArgs e)
	{
		if (_measureTool.IsActive)
			_measureTool.SetMode(MeasureMode.Distance);
	}

	private void OnAreaClicked(object sender, EventArgs e)
	{
		if (_measureTool.IsActive)
			_measureTool.SetMode(MeasureMode.Area);
	}

	private void OnResetClicked(object sender, EventArgs e)
	{
		_measureTool.Reset();
	}

	private void OnUndoClicked(object sender, EventArgs e)
	{
		if (_isMeasureActive)
		{
			_measureTool.UndoLastPoint();
		}
	}


	private void OnToggleMeasure(object sender, EventArgs e)
	{
		_isMeasureActive = !_isMeasureActive;

		// 视觉上的按下效果（你可以改为改变图片或缩放）
		MeasureToggleButton.BackgroundColor = _isMeasureActive ? Colors.DarkGray : Colors.Gray;

		// 让 MeasureTool 开始/停止响应地图点击
		_measureTool.SetActive(_isMeasureActive);

		// 测距和测面积按钮是否可用
		DistanceButton.IsEnabled = _isMeasureActive;
		AreaButton.IsEnabled = _isMeasureActive;

		if (!_isMeasureActive)
		{
			// 取消测量状态时清空测量
			_measureTool.Reset();
			ResultLabel.Text = string.Empty;
		}
	}

	#endregion
}
