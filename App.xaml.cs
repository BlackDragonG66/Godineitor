using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Godineitor.Services;

namespace Godineitor;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : System.Windows.Application
{
	protected override void OnStartup(StartupEventArgs e)
	{
		RegisterGlobalExceptionHandlers();
		base.OnStartup(e);

		var culture = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("es", StringComparison.OrdinalIgnoreCase)
			? "es-ES"
			: "en-US";

		var localizationService = new LocalizationService();
		localizationService.SetLanguage(culture);
	}

	private void RegisterGlobalExceptionHandlers()
	{
		DispatcherUnhandledException += (_, args) =>
		{
			LogException(args.Exception, "DispatcherUnhandledException");
			System.Windows.MessageBox.Show(args.Exception.Message, "Godineitor - Error", MessageBoxButton.OK, MessageBoxImage.Error);
			args.Handled = true;
		};

		AppDomain.CurrentDomain.UnhandledException += (_, args) =>
		{
			if (args.ExceptionObject is Exception exception)
			{
				LogException(exception, "UnhandledException");
			}
		};

		TaskScheduler.UnobservedTaskException += (_, args) =>
		{
			LogException(args.Exception, "UnobservedTaskException");
			args.SetObserved();
		};
	}

	private static void LogException(Exception exception, string category)
	{
		try
		{
			var logPath = Path.Combine(Path.GetTempPath(), "Godineitor.log");
			var builder = new StringBuilder();
			builder.AppendLine($"[{DateTime.Now:O}] {category}");
			builder.AppendLine(exception.ToString());
			builder.AppendLine(new string('-', 60));
			File.AppendAllText(logPath, builder.ToString());
		}
		catch
		{
			// Ignore logging failures.
		}
	}
}

