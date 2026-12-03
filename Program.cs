using System.Windows.Forms;
using QLVLXD.GUI;

namespace QLVLXD;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        using var login = new FrmLogin();
        if (login.ShowDialog() == DialogResult.OK)
            Application.Run(new FrmMain());
    }
}
