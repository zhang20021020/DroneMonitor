using SQLite;

namespace DroneMonitor.Models;

public class WarningAct
{
	[PrimaryKey, AutoIncrement]	
	public int Id { get; set; }
	public int Index { get; set; } //显示界面上的序号
	public string Type { get; set; }
	public int Duration { get; set; }
	public DateTime StartTime { get; set; }
	public DateTime EndTime { get; set; }
	public int StartPoint { get; set; }
	public int EndPoint { get; set; }
	public string Scope { get; set; }
	public DateTime CheckTime { get; set; }
	public string VideoAddress { get; set; }
	public string Description { get; set; }
}
