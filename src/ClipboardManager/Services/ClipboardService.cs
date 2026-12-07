using System.IO;
using System.Runtime.InteropServices;
using System.Windows;

namespace ClipboardManager.Services;

public static class ClipboardService
{
    /// <summary>
    /// Puts <paramref name="text"/> on the clipboard. When <paramref name="isSecret"/> is true the
    /// value is marked so Windows clipboard history (Win+V), cloud clipboard sync and clipboard
    /// monitors skip it.
    /// </summary>
    public static void SetText(string text, bool isSecret)
    {
        var data = new DataObject();
        data.SetText(text, TextDataFormat.UnicodeText);

        if (isSecret)
        {
            data.SetData("ExcludeClipboardContentFromMonitorProcessing", new MemoryStream(new byte[4]));
            data.SetData("CanIncludeInClipboardHistory", new MemoryStream(BitConverter.GetBytes(0)));
            data.SetData("CanUploadToCloudClipboard", new MemoryStream(BitConverter.GetBytes(0)));
        }

        // Another app may briefly hold the clipboard open; retry a few times.
        const int attempts = 5;
        for (int i = 1; ; i++)
        {
            try
            {
                Clipboard.SetDataObject(data, copy: true);
                return;
            }
            catch (COMException) when (i < attempts)
            {
                Thread.Sleep(60);
            }
        }
    }
}
