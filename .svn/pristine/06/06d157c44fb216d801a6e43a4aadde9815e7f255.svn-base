using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;


namespace DroneMonitor.Services
{
	public class FfmpegService
	{
		/// <summary>
		/// 使用本地 ffmpeg 提取帧（按帧间隔）。
		/// 依赖：ffmpeg 可执行文件在 PATH 环境中或与可执行文件同目录。
		/// </summary>
		/// <param name="inputPath"></param>
		/// <param name="start"></param>
		/// <param name="end"></param>
		/// <param name="frameInterval">每隔 N 帧抽一帧</param>
		/// <param name="outputFolder"></param>
		/// <returns></returns>
		public Task<bool> ExtractFramesAsync(string inputPath, TimeSpan start, TimeSpan end, int frameInterval, string outputFolder)
		{
			return Task.Run(() =>
			{
				try
				{
					if (!File.Exists(inputPath)) return false;


					var startStr = ToFfmpegTime(start);
					var duration = end - start;
					var durationStr = ToFfmpegTime(duration);


					// 使用 select 过滤每隔 N 帧取一帧：select=not(mod(n\,N))
					// vsync vfr 保持逐帧输出
					var outTemplate = Path.Combine(outputFolder, "frame_%04d.jpg");


					var args = $"-ss {startStr} -t {durationStr} -i \"{inputPath}\" -vf \"select=not(mod(n\\,{frameInterval}))\" -vsync vfr \"{outTemplate}\"";


					var psi = new ProcessStartInfo
					{
						FileName = "ffmpeg",
						Arguments = args,
						CreateNoWindow = true,
						UseShellExecute = false,
						RedirectStandardOutput = true,
						RedirectStandardError = true
					};


					using (var p = Process.Start(psi))
					{
						if (p == null) return false;
						// 可选：读取输出以防死锁
						var err = p.StandardError.ReadToEnd();
						var outp = p.StandardOutput.ReadToEnd();
						p.WaitForExit(2000); //最多等2秒
						return p.ExitCode == 0;
					}
				}
				catch
				{
					return false;
				}
			});
		}


		private string ToFfmpegTime(TimeSpan t)
		{
			// ffmpeg 接受 hh:mm:ss.xxx 或 秒格式
			return t.ToString(@"hh\:mm\:ss\.fff");
		}
	}
}


