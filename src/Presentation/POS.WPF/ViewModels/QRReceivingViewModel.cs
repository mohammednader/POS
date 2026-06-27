using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace POS.WPF.ViewModels;

public partial class QRReceivingViewModel : ObservableObject
{
    [ObservableProperty] private string _senderSignature = string.Empty;
    [ObservableProperty] private string _generatedQrCode = string.Empty;
    [ObservableProperty] private string _scanCode = string.Empty;
    [ObservableProperty] private string _scanReceivedBy = string.Empty;
    [ObservableProperty] private bool _scanHasDiscrepancy;
    [ObservableProperty] private string _statusMessage = string.Empty;

    public ObservableCollection<QRSessionItem> ActiveSessions { get; } = new();

    public QRReceivingViewModel()
    {
        ActiveSessions.Add(new QRSessionItem
        {
            QrCode = "QR-demo-001",
            SenderSignature = "Supplier ABC",
            ExpiresAt = DateTime.Now.AddHours(1),
            IsUsed = false
        });
    }

    [RelayCommand]
    private void GenerateQr()
    {
        if (string.IsNullOrWhiteSpace(SenderSignature))
        {
            StatusMessage = "Sender signature required.";
            return;
        }
        GeneratedQrCode = $"QR-{Guid.NewGuid()}";
        ActiveSessions.Insert(0, new QRSessionItem
        {
            QrCode = GeneratedQrCode,
            SenderSignature = SenderSignature,
            ExpiresAt = DateTime.Now.AddHours(1),
            IsUsed = false
        });
        StatusMessage = "QR generated.";
    }

    [RelayCommand]
    private void ScanQr()
    {
        if (string.IsNullOrWhiteSpace(ScanCode) || string.IsNullOrWhiteSpace(ScanReceivedBy))
        {
            StatusMessage = "Scan code and receiver required.";
            return;
        }
        var match = ActiveSessions.FirstOrDefault(s => s.QrCode == ScanCode);
        if (match is null)
        {
            StatusMessage = "QR code not found.";
            return;
        }
        match.IsUsed = true;
        match.ReceivedBy = ScanReceivedBy;
        match.HasDiscrepancy = ScanHasDiscrepancy;
        StatusMessage = $"Scan confirmed by {ScanReceivedBy}.";
    }
}

public class QRSessionItem
{
    public string QrCode { get; set; } = string.Empty;
    public string SenderSignature { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public bool IsUsed { get; set; }
    public string? ReceivedBy { get; set; }
    public bool HasDiscrepancy { get; set; }
}
