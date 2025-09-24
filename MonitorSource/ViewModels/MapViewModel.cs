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

using Esri.ArcGISRuntime.Data;
using Esri.ArcGISRuntime.Geometry;
using Esri.ArcGISRuntime.Mapping;
using Esri.ArcGISRuntime.Symbology;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Map = Esri.ArcGISRuntime.Mapping.Map;

namespace DroneMonitor.ViewModels
{
	public class LayerItem : INotifyPropertyChanged
	{
		private Layer _layer;
		public Layer Layer
		{
			get => _layer;
			set
			{
				_layer = value;
				OnPropertyChanged();
			}
		}

		public string Name { get; set; }

		public bool IsVisible
		{
			get => _layer.IsVisible;
			set
			{
				if (_layer.IsVisible != value)
				{
					_layer.IsVisible = value;
					OnPropertyChanged();
				}
			}
		}

		public LayerItem(string name, Layer layer)
		{
			Name = name;
			_layer = layer;
		}

		public event PropertyChangedEventHandler PropertyChanged;
		protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}
	}


	internal class MapViewModel : INotifyPropertyChanged
    {
		private string tdtKey = "a5c170f0c918ea7043f3bdc951d5e113";
		// 子域
		private List<string> subDomains = new List<string> { "0", "1", "2", "3", "4", "5", "6", "7" };

		// 图层集合 (绑定到 UI)
		private ObservableCollection<LayerItem> _layers = new ObservableCollection<LayerItem>();
		public ObservableCollection<LayerItem> Layers
		{
			get => _layers;
			set
			{
				_layers = value;
				OnPropertyChanged();
			}
		}


		public MapViewModel()
        {
            SetupMap();			
		}

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private Map _map;
        public Map Map
        {
            get => _map;
            set
            {
                _map = value;
                OnPropertyChanged();
            }
        }

        private void SetupMap()
        {

			// Create a new map with a 'topographic vector' basemap.
			Map = new Map(BasemapStyle.ArcGISTopographic);//ArcGISStreets /ArcGISTopographic

			//用下面这个加载地图的时候会从其他地图切换，目前还是上面的感觉好,上面其实也是切换的，只是比较快
			//Map = new Map();

			if (Map == null)
				return;
			// 配置天地图WMTS服务


			//c 是经纬度: 矢量:vec_c 影像：img_c 注记：cva_c 影像注记：cia_c
			//w w是球面墨卡托 注记：矢量:vec_w 影像：img_w 注记：cva_w 影像注记：cia_w

			//// URL 模板 (WebTiledLayer) 矢量
			//string vecUrl = "http://t{subDomain}.tianditu.gov.cn/vec_w/wmts?SERVICE=WMTS&REQUEST=GetTile&VERSION=1.0.0" +
			//				"&LAYER=vec&STYLE=default&TILEMATRIXSET=w&FORMAT=tiles" +
			//				"&TILEMATRIX={level}&TILEROW={row}&TILECOL={col}&tk=" + tdtKey;

			//string cvaUrl = "http://t{subDomain}.tianditu.gov.cn/cva_w/wmts?SERVICE=WMTS&REQUEST=GetTile&VERSION=1.0.0" +
			//				"&LAYER=cva&STYLE=default&TILEMATRIXSET=w&FORMAT=tiles" +
			//				"&TILEMATRIX={level}&TILEROW={row}&TILECOL={col}&tk=" + tdtKey;

			////下面是影像
			//string imgUrl = "http://t{subDomain}.tianditu.gov.cn/img_w/wmts?SERVICE=WMTS&REQUEST=GetTile&VERSION=1.0.0" +
			//	"&LAYER=img&STYLE=default&TILEMATRIXSET=w&FORMAT=tiles" +
			//	"&TILEMATRIX={level}&TILEROW={row}&TILECOL={col}&tk=" + tdtKey;

			//string ciaUrl = "http://t{subDomain}.tianditu.gov.cn/cia_w/wmts?SERVICE=WMTS&REQUEST=GetTile&VERSION=1.0.0" +
			//				"&LAYER=cia&STYLE=default&TILEMATRIXSET=w&FORMAT=tiles" +
			//				"&TILEMATRIX={level}&TILEROW={row}&TILECOL={col}&tk=" + tdtKey;


			// 创建 WebTiledLayer
			//var vecLayer = new WebTiledLayer(imgUrl, subDomains); //
			//var cvaLayer = new WebTiledLayer(ciaUrl, subDomains); //
			var imgLayer = CreateTdtImgLayer();
			var ciaLayer = CreateTdtCiaLayer();

			// 加入到地图
			Map.Basemap.BaseLayers.Clear();
			Map.Basemap.BaseLayers.Add(imgLayer);
			Map.Basemap.ReferenceLayers.Add(ciaLayer);

			//var mapCenterPoint = new MapPoint(120.12, 30.16, SpatialReferences.Wgs84);
			//Map.InitialViewpoint = new Viewpoint(mapCenterPoint, 100000);

			// 绑定到 ObservableCollection			
			Layers.Insert(0,new LayerItem("天地图卫星", imgLayer));
			Layers.Insert(0,new LayerItem("天地图标注", ciaLayer));
		}

		//c 是经纬度: 矢量:vec_c 影像：img_c 注记：cva_c 影像注记：cia_c
		//w w是球面墨卡托 注记：矢量:vec_w 影像：img_w 注记：cva_w 影像注记：cia_w

		public WebTiledLayer? CreateTdtImgLayer()
		{
			//下面是影像
			string imgUrl = "http://t{subDomain}.tianditu.gov.cn/img_w/wmts?SERVICE=WMTS&REQUEST=GetTile&VERSION=1.0.0" +
				"&LAYER=img&STYLE=default&TILEMATRIXSET=w&FORMAT=tiles" +
				"&TILEMATRIX={level}&TILEROW={row}&TILECOL={col}&tk=" + tdtKey;

			var layer = new WebTiledLayer(imgUrl, subDomains); //
			return layer;
		}

		public WebTiledLayer? CreateTdtCiaLayer()
		{
			//下面是影像
			string ciaUrl = "http://t{subDomain}.tianditu.gov.cn/cia_w/wmts?SERVICE=WMTS&REQUEST=GetTile&VERSION=1.0.0" +
							"&LAYER=cia&STYLE=default&TILEMATRIXSET=w&FORMAT=tiles" +
							"&TILEMATRIX={level}&TILEROW={row}&TILECOL={col}&tk=" + tdtKey;

			var layer = new WebTiledLayer(ciaUrl, subDomains); //
			return layer;
		}

		public WebTiledLayer? CreateTdtVecLayer()
		{
			// URL 模板 (WebTiledLayer) 矢量
			string vecUrl = "http://t{subDomain}.tianditu.gov.cn/vec_w/wmts?SERVICE=WMTS&REQUEST=GetTile&VERSION=1.0.0" +
							"&LAYER=vec&STYLE=default&TILEMATRIXSET=w&FORMAT=tiles" +
							"&TILEMATRIX={level}&TILEROW={row}&TILECOL={col}&tk=" + tdtKey;

			var layer = new WebTiledLayer(vecUrl, subDomains); //
			return layer;
		}

		public WebTiledLayer? CreateTdtCvaLayer()
		{
			string cvaUrl = "http://t{subDomain}.tianditu.gov.cn/cva_w/wmts?SERVICE=WMTS&REQUEST=GetTile&VERSION=1.0.0" +
							"&LAYER=cva&STYLE=default&TILEMATRIXSET=w&FORMAT=tiles" +
							"&TILEMATRIX={level}&TILEROW={row}&TILECOL={col}&tk=" + tdtKey;

			var layer = new WebTiledLayer(cvaUrl, subDomains); //
			return layer;
		}

		public void RefreshLayers()
		{
			foreach (var l in Layers)
			{
				// 可以做一些刷新逻辑，比如重新加载
				l.IsVisible = l.IsVisible;
			}
		}

		public void SyncLayerOrder()
		{
			// UI 层顺序从上到下
			var uiOrder = Layers.ToList();

			// ArcGIS 绘制顺序：最后一个在最上面，所以反转
			var targetOrder = uiOrder.Reverse<LayerItem>()
									 .Select(x => x.Layer)
									 .Where(l => Map.OperationalLayers.Contains(l)) // 只保留已经在 Map 的 Layer
									 .ToList();

			// 遍历目标顺序，逐一调整 Map.OperationalLayers
			for (int i = 0; i < targetOrder.Count; i++)
			{
				var layer = targetOrder[i];
				int currentIndex = Map.OperationalLayers.IndexOf(layer);

				if (currentIndex >= 0 && currentIndex != i)
				{
					// Move 必须保证索引在 [0, Count-1]
					Map.OperationalLayers.Move(currentIndex, i);
				}
			}
		}
	}
}
