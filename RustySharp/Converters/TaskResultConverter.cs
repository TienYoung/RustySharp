using Avalonia.Data;
using Avalonia.Data.Converters;
using DotNext;
using System;
using System.Threading.Tasks;

namespace RustySharp.Converters
{
    internal class TaskResultConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
        {
            if (value is Task<Result<double>> task)
            {
                if (task.Status < TaskStatus.RanToCompletion)
                {
                    return "In Progress...";
                }

                if (task.Result.IsSuccessful)
                {
                    return $"Completed with progress: {task.Result.Value}%";
                }
                else
                {
                    return $"Failed: {task.Result.Error.Message}";
                }
            }
            // converter used for the wrong type
            return new BindingNotification(new InvalidCastException(), BindingErrorType.Error);
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
