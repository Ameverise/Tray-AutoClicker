using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using System.Drawing;

class AutoClicker : Form
{
    [DllImport("user32.dll")]
    static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, IntPtr dwExtraInfo);

    [DllImport("user32.dll")]
    static extern short GetAsyncKeyState(int vKey);

    const uint LEFTDOWN = 0x02;
    const uint LEFTUP = 0x04;
    const int HOTKEY = 0x06; // Mouse Button 5

    static Random rand = new Random();
    private NotifyIcon trayIcon;
    private Thread clickThread;
    private bool running = true;

    public AutoClicker()
    {
        this.ShowInTaskbar = false;
        this.WindowState = FormWindowState.Minimized;
        this.FormBorderStyle = FormBorderStyle.None;  
        this.Opacity = 0;  
        
        trayIcon = new NotifyIcon()
        {
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath),
            ContextMenuStrip = new ContextMenuStrip(),
            Visible = true
        };

        trayIcon.ContextMenuStrip.Items.Add("Exit", null, Exit);
        
        clickThread = new Thread(ClickLoop);
        clickThread.Start();
    }

    private void ClickLoop()
    {
        while (running)
        {
            if (GetAsyncKeyState(HOTKEY) < 0)
            {
                MouseClick();
            }
            const int CLICK_DELAY = 10;
            Thread.Sleep(CLICK_DELAY);
        }
    }

    static void MouseClick()
    {
        mouse_event(LEFTDOWN, 0, 0, 0, IntPtr.Zero);
        mouse_event(LEFTUP, 0, 0, 0, IntPtr.Zero);
    }

    private void Exit(object sender, EventArgs e)
    {
        running = false;
        trayIcon.Visible = false;
        trayIcon.Dispose();
        Application.Exit();
    }

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new AutoClicker());
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        this.Hide();
    }

    protected override CreateParams CreateParams
    {
        get
        {
            CreateParams cp = base.CreateParams;
            cp.ExStyle |= 0x80;
            return cp;
        }
    }
}