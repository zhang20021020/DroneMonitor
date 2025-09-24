using DroneMonitor.Models;
using SQLite;

namespace DroneMonitor.Services;

public class DatabaseService
{
	private readonly SQLiteAsyncConnection _db;

	public DatabaseService(string dbPath)
	{
		_db = new SQLiteAsyncConnection(dbPath);
		_db.CreateTableAsync<WarningAct>().Wait();
	}

	// 获取全部记录
	public Task<List<WarningAct>> GetAsync()
	{
		return _db.Table<WarningAct>()
				  .OrderBy(a => a.Id) // 可按需要排序
				  .ToListAsync();
	}

	// 分页获取数据
	public Task<List<WarningAct>> GetPagedAsync(int pageIndex, int pageSize)
	{
		return _db.Table<WarningAct>()
				  .OrderBy(a => a.Id)
				  .Skip(pageIndex * pageSize)
				  .Take(pageSize)
				  .ToListAsync();
	}

	// 获取总记录数
	public Task<int> GetCountAsync()
	{
		return _db.Table<WarningAct>().CountAsync();
	}

	// 分页获取数据（可带筛选条件）
	public Task<List<WarningAct>> GetPagedAsync(
		int pageIndex,
		int pageSize,
		string typeFilter = null,
		DateTime? startTime = null,
		DateTime? endTime = null)
	{
		var query = _db.Table<WarningAct>().OrderBy(a => a.Id);

		// 类型筛选
		if (!string.IsNullOrWhiteSpace(typeFilter))
			query = query.Where(a => a.Type.Contains(typeFilter));

		// 时间筛选
		if (startTime.HasValue)
			query = query.Where(a => a.StartTime >= startTime.Value);
		if (endTime.HasValue)
			query = query.Where(a => a.EndTime <= endTime.Value);

		return query.Skip(pageIndex * pageSize)
					.Take(pageSize)
					.ToListAsync();
	}

	// 获取总记录数（可带筛选条件）
	public Task<int> GetCountAsync(
		string typeFilter = "",
		DateTime? startTime = null,
		DateTime? endTime = null)
	{
		var query = _db.Table<WarningAct>();

		if (!string.IsNullOrWhiteSpace(typeFilter))
			query = query.Where(a => a.Type.Contains(typeFilter));

		if (startTime.HasValue)
			query = query.Where(a => a.StartTime >= startTime.Value);
		if (endTime.HasValue)
			query = query.Where(a => a.EndTime <= endTime.Value);

		return query.CountAsync();
	}

	// 保存
	public Task<int> SaveAsync(WarningAct act)
	{
		if (act.Id != 0)
			return _db.UpdateAsync(act);
		else
			return _db.InsertAsync(act);
	}

	// 删除
	public Task<int> DeleteAsync(WarningAct act)
		=> _db.DeleteAsync(act);
}
