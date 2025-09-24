using Microsoft.Maui.Graphics;

namespace DroneMonitor.Models
{
	public class TrainingModel
	{
		public void Train(string folderPath)
		{
			// 这里将来写真正的深度学习训练逻辑
		}
	}

	public class WarningItem
	{
		public int Id { get; set; }          // 序号
		public string Type { get; set; }     // 类型
		public string Name { get; set; }
		public string Result { get; set; }
		public DateTime TrainDate { get; set; }
		public string Path { get; set; }
		public int Count { get; set; }       // 数量

		// 行号，用于计算斑马纹背景
		public int RowIndex { get; set; }

		// 斑马纹背景色
		public Color RowBackground => RowIndex % 2 == 0 ? Colors.White : Color.FromArgb("#F7F7F7");
	}
}
