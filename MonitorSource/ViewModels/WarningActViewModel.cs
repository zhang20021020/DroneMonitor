using DroneMonitor.Models;
using DroneMonitor.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Input;


public class WarningActViewModel : INotifyPropertyChanged
{
	private readonly DatabaseService _databaseService;

	public ObservableCollection<WarningAct> PagedWarningActs { get; set; } = new();

	private int _pageIndex = 0;
	private int _pageSize = 20;
	private int _totalPages = 0;

	public string PageInfo => $"第 {_pageIndex + 1} 页 / 共 {_totalPages} 页";

	public List<int> PageSizeOptions { get; } = new List<int> { 10, 20, 50, 100 };

	public int PageSize
	{
		get => _pageSize;
		set
		{
			if (_pageSize != value)
			{
				_pageSize = value;
				OnPropertyChanged(nameof(PageSize));
				PagenIndex = 0; // 改变分页大小时回到第一页
				_ = RefreshCurrentPageAsync();
			}
		}
	}

	public int PagenIndex{
		get => _pageIndex;
		set
		{
			if (_pageIndex != value)
			{
				_pageIndex = value;
				OnPropertyChanged(nameof(PagenIndex));
			}
		}
	}

	public ICommand NextPageCommand { get; }
	public ICommand PrevPageCommand { get; }
	public ICommand SearchCommand { get; }
	public ICommand ClearSearchCommand { get; }

	private string _typeFilter;
	public string TypeFilter
	{
		get => _typeFilter;
		set
		{
			if (_typeFilter != value)
			{
				_typeFilter = value;
				OnPropertyChanged();
			}
		}
	}

	private DateTime? _startTimeFilter;
	public DateTime? StartTimeFilter
	{
		get => _startTimeFilter;
		set
		{
			if (_startTimeFilter != value)
			{
				_startTimeFilter = value;
				OnPropertyChanged();
			}
		}
	}

	private DateTime? _endTimeFilter;
	public DateTime? EndTimeFilter
	{
		get => _endTimeFilter;
		set
		{
			if (_endTimeFilter != value)
			{
				_endTimeFilter = value;
				OnPropertyChanged();
			}
		}
	}

	public WarningActViewModel(DatabaseService databaseService)
	{
		_databaseService = databaseService;

		NextPageCommand = new Command(async () =>
		{
			if (_pageIndex < _totalPages - 1)
			{
				_pageIndex++;
				await LoadPageAsync();
			}
		});

		PrevPageCommand = new Command(async () =>
		{
			if (_pageIndex > 0)
			{
				_pageIndex--;
				await LoadPageAsync();
			}
		});

		SearchCommand = new Command(async () =>
		{
			_pageIndex = 0; // 重置到第一页
			await LoadPageAsync();
		});

		ClearSearchCommand = new Command(() =>
		{
			TypeFilter = string.Empty;
			StartTimeFilter = null;
			EndTimeFilter = null;
			OnPropertyChanged(nameof(TypeFilter));
			OnPropertyChanged(nameof(StartTimeFilter));
			OnPropertyChanged(nameof(EndTimeFilter));
		});


		// 初始化分页
		Task.Run(async () => await InitAsync());
	}

	private async Task InitAsync()
	{
		int totalCount = await _databaseService.GetCountAsync();
		_totalPages = (int)Math.Ceiling((double)totalCount / _pageSize);
		await LoadPageAsync();
	}

	private async Task LoadPageAsync()
	{
		int totalCount = await _databaseService.GetCountAsync(TypeFilter, StartTimeFilter, EndTimeFilter);
		_totalPages = (int)Math.Ceiling((double)totalCount / _pageSize);

		var pageData = await _databaseService.GetPagedAsync(_pageIndex, _pageSize, TypeFilter, StartTimeFilter, EndTimeFilter);
		// 给每条记录加序号（当前页从1开始）
		int startIndex = _pageIndex * _pageSize + 1;
		int currentIndex = startIndex;
		
		PagedWarningActs.Clear();
		foreach (var act in pageData)
		{
			act.Index = currentIndex++;
			PagedWarningActs.Add(act);
		}			

		OnPropertyChanged(nameof(PageInfo));
	}

	public async Task DeleteWarningActAsync(WarningAct act)
	{
		await _databaseService.DeleteAsync(act);
		// 删除后刷新当前页
		int totalCount = await _databaseService.GetCountAsync();
		_totalPages = (int)Math.Ceiling((double)totalCount / _pageSize);
		if (_pageIndex >= _totalPages) _pageIndex = _totalPages - 1;
		if (_pageIndex < 0) _pageIndex = 0;

		await LoadPageAsync();
	}

	// 刷新当前页数据
	public async Task RefreshCurrentPageAsync()
	{
		int totalCount = await _databaseService.GetCountAsync();
		_totalPages = (int)Math.Ceiling((double)totalCount / _pageSize);

		var pageData = await _databaseService.GetPagedAsync(_pageIndex, _pageSize);

		// 给每条记录加序号（当前页从1开始）
		int startIndex = _pageIndex * _pageSize + 1;
		int currentIndex = startIndex;

		PagedWarningActs.Clear();
		foreach (var act in pageData)
		{
			act.Index = currentIndex++;
			PagedWarningActs.Add(act);
		}

		OnPropertyChanged(nameof(PageInfo));
	}


	public event PropertyChangedEventHandler PropertyChanged;
	protected void OnPropertyChanged([CallerMemberName] string name = null)
		=> PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
