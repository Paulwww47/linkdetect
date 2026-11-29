using System.Windows;
using LinkDetect.Services;

namespace LinkDetect.Windows;

public partial class SettingsWindow : Window
{
    private readonly SettingsService _settingsService;
    private readonly Action<bool, double> _onSave;

    public SettingsWindow(SettingsService settingsService, Action<bool, double> onSave)
    {
        _settingsService = settingsService;
        _onSave = onSave;

        InitializeComponent();
        DefaultThresholdText.Text = $"推荐值 {BackgroundThreshold.DefaultPercent:0}%";
        ImageMonitoringCheckBox.IsChecked = settingsService.Current.ImageMonitoringEnabled;
        ThresholdSlider.Value = BackgroundThreshold.Normalize(
            settingsService.Current.BackgroundCropThresholdPercent);
        UpdateImageMonitoringState();
    }

    public void SyncImageMonitoring(bool enabled)
    {
        if (ImageMonitoringCheckBox.IsChecked != enabled)
        {
            ImageMonitoringCheckBox.IsChecked = enabled;
        }
    }

    private void ImageMonitoringCheckBox_OnChanged(object sender, RoutedEventArgs e)
        => UpdateImageMonitoringState();

    private void ThresholdSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (ThresholdSlider is not null && ThresholdValueText is not null && ResetThresholdButton is not null)
        {
            UpdateValueText();
        }
    }

    private void UpdateImageMonitoringState()
    {
        if (ImageMonitoringCheckBox is null ||
            ThresholdCard is null ||
            PreviewSection is null ||
            ImageMonitoringStateText is null)
        {
            return;
        }

        var enabled = ImageMonitoringCheckBox.IsChecked == true;
        ImageMonitoringStateText.Text = enabled ? "已开启" : "已关闭";
        ThresholdCard.IsEnabled = enabled;
        ThresholdCard.Opacity = enabled ? 1.0 : 0.45;
        PreviewSection.IsEnabled = enabled;
        PreviewSection.Opacity = enabled ? 1.0 : 0.45;
        UpdateValueText();
    }

    private void UpdateValueText()
    {
        ThresholdValueText.Text = $"{ThresholdSlider.Value:0}%";
        ResetThresholdButton.IsEnabled =
            ImageMonitoringCheckBox.IsChecked == true &&
            ThresholdSlider.Value != BackgroundThreshold.DefaultPercent;
    }

    private void ResetThresholdButton_OnClick(object sender, RoutedEventArgs e)
        => ThresholdSlider.Value = BackgroundThreshold.DefaultPercent;

    private void OkButton_OnClick(object sender, RoutedEventArgs e)
    {
        var imageMonitoringEnabled = ImageMonitoringCheckBox.IsChecked == true;
        _settingsService.SaveImageSettings(imageMonitoringEnabled, ThresholdSlider.Value);
        _onSave(imageMonitoringEnabled, ThresholdSlider.Value);
        Close();
    }

    private void CancelButton_OnClick(object sender, RoutedEventArgs e) => Close();
}
