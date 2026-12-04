using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Windows.Forms;
using Windows.ApplicationModel.DataTransfer;
using Windows.Storage;

internal sealed class SharePicture : Form
{
    [ComImport, Guid("3A3DCD6C-3EAB-43DC-BCDE-45671CE800C8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IManagerInterop
    {
        // IDataTransferManagerInterop inherits IUnknown.
        [return: MarshalAs(UnmanagedType.Interface)]
        DataTransferManager GetForWindow(IntPtr window, ref Guid iid);
        void ShowShareUIForWindow(IntPtr window);
    }

    private readonly string path;
    private DataTransferManager manager;
    private StorageFile picture;
    private bool opened;

    private SharePicture(string path)
    {
        this.path = path;
        Text = "When the Candle Die — Share";
        Width = 360;
        Height = 120;
        StartPosition = FormStartPosition.CenterScreen;
        var button = new Button { Text = "Share screenshot", Dock = DockStyle.Fill };
        button.Click += delegate { OpenShare(); };
        Controls.Add(button);
        Shown += delegate { OpenShare(); };
        FormClosed += delegate { if (manager != null) manager.DataRequested -= OnDataRequested; };
    }

    private async void OpenShare()
    {
        if (opened) return;
        opened = true;
        try
        {
            var ready = new System.Threading.Tasks.TaskCompletionSource<StorageFile>();
            var fileRequest = StorageFile.GetFileFromPathAsync(path);
            fileRequest.Completed = (operation, status) =>
            {
                try { ready.SetResult(operation.GetResults()); }
                catch (Exception error) { ready.SetException(error); }
            };
            picture = await ready.Task;
            var factory = (IManagerInterop)WindowsRuntimeMarshal.GetActivationFactory(typeof(DataTransferManager));
            if (manager == null)
            {
                Guid iid = new Guid("a5caee9b-8708-49d1-8d36-67d25a8da00c");
                manager = factory.GetForWindow(Handle, ref iid);
                manager.DataRequested += OnDataRequested;
            }
            factory.ShowShareUIForWindow(Handle);
        }
        catch (Exception error) { MessageBox.Show(this, error.Message, Text); }
        finally { opened = false; }
    }

    private void OnDataRequested(DataTransferManager sender, DataRequestedEventArgs args)
    {
        args.Request.Data.Properties.Title = Path.GetFileName(path);
        args.Request.Data.SetStorageItems(new IStorageItem[] { picture });
    }

    [STAThread]
    private static void Main(string[] args)
    {
        if (args.Length != 1 || !File.Exists(args[0])) return;
        Application.EnableVisualStyles();
        Application.Run(new SharePicture(Path.GetFullPath(args[0])));
    }
}
