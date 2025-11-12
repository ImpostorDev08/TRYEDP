using System.Runtime.InteropServices;

namespace basicThreading
{
    public partial class Form1 : Form
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool AllocConsole();

        private Thread ThreadA;
        private Thread ThreadB;
        private bool begin = false;
        public Form1()
        {
            InitializeComponent();
            AllocConsole();
            ThreadA = new Thread(MythreadClass.Thread1);
            ThreadA.Name = "Thead A Process";
            ThreadB = new Thread(MythreadClass.Thread1);
            ThreadB.Name = "Thead B Process";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!begin)
            {
                Console.WriteLine("-Before starting thread-");
                begin = true;
                ThreadA.Start();
                ThreadB.Start();
                Thread.Sleep(1500 * 6);
                ThreadA.Join();
                ThreadB.Join();
                Console.WriteLine("-End Of Thread-");
                label1.Text = "-End of Thread-";
            }
        }
    }
}
