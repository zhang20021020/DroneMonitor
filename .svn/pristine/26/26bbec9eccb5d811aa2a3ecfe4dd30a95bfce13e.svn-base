
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace DroneMonitor.ViewModels;

public class Employee
{
	public int EmployeeID { get; set; }
	public string Name { get; set; }
	public string Department { get; set; }
	public DateTime JoiningDate { get; set; }
	public double Salary { get; set; }
}

public class EmployeeViewModel : INotifyPropertyChanged
{
	public ObservableCollection<Employee> Employees { get; set; } = new();
	public ObservableCollection<Employee> PagedEmployees { get; set; } = new();

	private int _pageIndex = 0;
	private int _pageSize = 10;

	public string PageInfo => $"第 {_pageIndex + 1} 页 / 共 {TotalPages} 页";
	public int TotalPages => (int)Math.Ceiling((double)Employees.Count / _pageSize);

	public ICommand NextPageCommand { get; }
	public ICommand PrevPageCommand { get; }

	public ICommand NavigateCommand { get; }

	public EmployeeViewModel()
	{
		// 模拟数据
		for (int i = 1; i <= 95; i++)
		{
			Employees.Add(new Employee
			{
				EmployeeID = i,
				Name = $"员工{i}",
				Department = "研发部",
				JoiningDate = DateTime.Now.AddDays(-i),
				Salary = 3000 + i * 10
			});
		}

		LoadPage();

		NextPageCommand = new Command(() =>
		{
			if (_pageIndex < TotalPages - 1)
			{
				_pageIndex++;
				LoadPage();
			}
		});

		PrevPageCommand = new Command(() =>
		{
			if (_pageIndex > 0)
			{
				_pageIndex--;
				LoadPage();
			}
		});

		// 定义跳转命令
		NavigateCommand = new Command<Employee>(async (emp) =>
		{
			if (emp == null) return;

			// 跳转到详情页（Shell导航）
			
			await Shell.Current.GoToAsync($"//mapPage?itemId={emp.EmployeeID}");
		});
	}

	private void LoadPage()
	{
		PagedEmployees.Clear();
		foreach (var emp in Employees.Skip(_pageIndex * _pageSize).Take(_pageSize))
			PagedEmployees.Add(emp);

		OnPropertyChanged(nameof(PageInfo));
	}

	public event PropertyChangedEventHandler PropertyChanged;
	protected void OnPropertyChanged([CallerMemberName] string name = null) =>
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}