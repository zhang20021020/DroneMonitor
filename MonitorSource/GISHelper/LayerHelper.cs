
using Esri.ArcGISRuntime.Data;
using Esri.ArcGISRuntime.Geometry;
using Esri.ArcGISRuntime.Mapping;
using Esri.ArcGISRuntime.Maui;
using Esri.ArcGISRuntime.Portal;
using Esri.ArcGISRuntime.Symbology;
using Esri.ArcGISRuntime.UI;
using System.Reflection;

namespace GISHelper;

public class CustomCalloutHelper
{
	public static async Task<FeatureLayer> CreateFeatureLayer(Esri.ArcGISRuntime.Mapping.Map map,string featName, List<Field> fields, GeometryType geoType,
		Renderer render)
	{
		if (map == null)
			return null;

		var fct = new FeatureCollectionTable(fields, geoType, SpatialReferences.Wgs84)
		{
			Renderer = render
		};

		//用表构建 FeatureCollectionLayer 并添加到地图
		var featureCollection = new FeatureCollection();
		featureCollection.Tables.Add(fct);
		var fcLayer = new FeatureCollectionLayer(featureCollection);

		//添加到地图
		map.OperationalLayers.Add(fcLayer);

		await fcLayer.LoadAsync();

		FeatureLayer fTmpLayer = fcLayer.Layers.First() as FeatureLayer;
		FeatureLayer featLayer = fTmpLayer.Clone() as FeatureLayer;
		featLayer.Name = featName;
		// 设置样式
		//featLayer.Renderer = render;

		map.OperationalLayers.Remove(fcLayer);
		map.OperationalLayers.Add(featLayer);
		return featLayer;
	}

	public static async void CreateFeatureCollectionLayer(Esri.ArcGISRuntime.Mapping.Map map, List<Field> fields, GeometryType geoType,
		Renderer render)
	{
		var fct = new FeatureCollectionTable(fields, geoType, SpatialReferences.Wgs84)
		{
			Renderer = render
		};

		//用表构建 FeatureCollectionLayer 并添加到地图
		var featureCollection = new FeatureCollection();
		featureCollection.Tables.Add(fct);
		var fcLayer = new FeatureCollectionLayer(featureCollection);

		//添加到地图
		map.OperationalLayers.Add(fcLayer);

		await fcLayer.LoadAsync();
	}

	public static async void HightFeature(FeatureLayer featureLayer, string whereClause)
	{
		if (featureLayer == null)
			return;

		var queryParams = new QueryParameters
		{
			WhereClause = whereClause
		};
		var result = await featureLayer!.FeatureTable!.QueryFeaturesAsync(queryParams);
		if (result != null)
		{
			foreach (var feature in result)
			{
				// 清除之前的选择
				featureLayer.ClearSelection();
				// 高亮选中的要素
				featureLayer.SelectFeature(feature);
			}
		}
	}

	public static void HightPopupFeature(MapView mapView, FeatureLayer featureLayer,
		Feature feature,bool showAlias = true, MapPoint popPoint = null)
	{
		if (mapView == null || featureLayer == null || feature == null)
			return;
		// 清除之前的选择
		featureLayer.ClearSelection();
		// 高亮选中的要素
		featureLayer.SelectFeature(feature);

		//下面是弹出框
		//string content = "";
		var attributes = new Dictionary<string, string>();
		foreach (string key in feature.Attributes.Keys)
		{
			//content += (key + ":" + (feature.Attributes[key] == null ? "" : feature.Attributes[key].ToString()) + "\r\n");
			if (showAlias == true)
			{
				string? alias = GetFieldAlias(feature, key);
				if (string.IsNullOrEmpty(alias))
					alias = key;
				attributes.Add(alias, (feature.Attributes[key] == null ? "" : feature.Attributes[key].ToString()));
			}
			else
				attributes.Add(key, (feature.Attributes[key] == null ? "" : feature.Attributes[key].ToString()));
		}

		if (popPoint == null)
			popPoint = GetFeatureCenter(feature); //这里对于不是点，找中心点
												  //mapView.ShowCalloutAt(popPoint, new CalloutDefinition("详情:", content)); //粗糙版本

		//Helper.CustomCalloutHelper.Show(mapView, popPoint, "详情:", content);
		Helper.CustomCalloutHelper.Show(mapView, popPoint, "详情:", attributes);
	}

	public static async void HightPopupFeature(MapView mapView, FeatureLayer featureLayer,
		string whereClause, bool showAlias = true, MapPoint? popPoint = null)
	{
		if(mapView == null || featureLayer == null || featureLayer.FeatureTable == null) 
			return;

		var queryParams = new QueryParameters
		{
			WhereClause = whereClause
		};
		var result = await featureLayer.FeatureTable.QueryFeaturesAsync(queryParams);
		if (result != null)
		{
			foreach (var feature in result)
			{
				HightPopupFeature(mapView, featureLayer, feature, true);
			}
		}
	}


	public static MapPoint? GetFeatureCenter(Feature feature)
	{
		MapPoint? centerPoint = null;
		// 假设你已经有一个 Feature
		if (feature == null || feature.Geometry == null)
			return centerPoint;
		switch (feature.Geometry.GeometryType)
		{
			case GeometryType.Point:
				centerPoint = feature.Geometry as MapPoint;
				break;

			case GeometryType.Polyline:
				// 获取中点
				var extentCenter = feature?.Geometry?.Extent?.GetCenter();
				centerPoint = extentCenter;
				break;

			case GeometryType.Polygon:
				// 获取质心
				centerPoint = GeometryEngine.LabelPoint(feature.Geometry as Polygon) as MapPoint;
				break;

			default:
				// 通用方法，取范围中心
				if(feature.Geometry.Extent != null)
					centerPoint = feature.Geometry.Extent.GetCenter();
				break;
		}
		return centerPoint;
	}

	public static string? GetFieldAlias(Feature feature, string fieldName)
	{
		if (feature == null)
			return "";
		var field = feature.FeatureTable.Fields
			.FirstOrDefault(f => f.Name.Equals(fieldName, StringComparison.OrdinalIgnoreCase));
		return field?.Alias;
	}

}

