using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DotNext;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace RustySharp.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        [ObservableProperty]
        private string _greeting = "Welcome to Avalonia!";

        public MainWindowViewModel()
        {
            _progressReporter = new Progress<double>(value => Progress = value);
        }

        [RelayCommand(FlowExceptionsToTaskScheduler = true, IncludeCancelCommand = true)]
        private async Task<Result<double>> StartAsync(CancellationToken token)
        {
            try
            {
                for (int i = 1; i <= 100; i++)
                {
                    (_progressReporter as IProgress<double>).Report(i);
                    await Task.Delay(TimeSpan.FromSeconds(0.01), token);
                }
            }
            catch (OperationCanceledException e)
            {
                if (token.IsCancellationRequested)
                {
                    (_progressReporter as IProgress<double>).Report(0.0);
                }
                else
                { 
                    (_progressReporter as IProgress<double>).Report(100.0);
                }
                return Result.FromException<double>(e);
            }
            return Progress;
        }

        [ObservableProperty]
        private double _progress;

        private Progress<double> _progressReporter;
    }
}
