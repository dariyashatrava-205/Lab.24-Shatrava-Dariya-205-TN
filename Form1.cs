using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace WindowsFormsApp24
{
    public partial class Form1 : Form
    {
        Thread thread1;
        Thread thread2;
        Thread thread3;

        public Form1()
        {
            InitializeComponent();

            thread1 = new Thread(LOKI);
            thread2 = new Thread(RIPEMD);
            thread3 = new Thread(DSA);
        }

        private void LOKI()
        {
            Random rnd = new Random();

            while (true)
            {
                Thread.Sleep(500);

                richTextBox1.Invoke((MethodInvoker)delegate
                {
                    richTextBox1.AppendText(
                        "LOKI: " +
                        rnd.Next(1000, 9999) +
                        Environment.NewLine);
                });
            }
        }

        private void RIPEMD()
        {
            while (true)
            {
                Thread.Sleep(500);

                string text = DateTime.Now.ToString();

                using (RIPEMD160 ripemd = RIPEMD160.Create())
                {
                    byte[] hash =
                        ripemd.ComputeHash(
                        Encoding.UTF8.GetBytes(text));

                    string result =
                        BitConverter.ToString(hash);

                    richTextBox2.Invoke((MethodInvoker)delegate
                    {
                        richTextBox2.AppendText(
                            result +
                            Environment.NewLine);
                    });
                }
            }
        }

        private void DSA()
        {
            while (true)
            {
                Thread.Sleep(1000);

                using (DSACryptoServiceProvider dsa =
                    new DSACryptoServiceProvider())
                {
                    byte[] data =
                        Encoding.UTF8.GetBytes("Lab24");

                    byte[] sign =
                        dsa.SignData(data);

                    string result =
                        Convert.ToBase64String(sign);

                    richTextBox3.Invoke((MethodInvoker)delegate
                    {
                        richTextBox3.AppendText(
                            result +
                            Environment.NewLine);
                    });
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!thread1.IsAlive)
            {
                thread1 = new Thread(LOKI);
                thread1.Start();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!thread2.IsAlive)
            {
                thread2 = new Thread(RIPEMD);
                thread2.Start();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!thread3.IsAlive)
            {
                thread3 = new Thread(DSA);
                thread3.Start();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (thread1.IsAlive)
                thread1.Abort();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (thread2.IsAlive)
                thread2.Abort();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (thread3.IsAlive)
                thread3.Abort();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            button1_Click(sender, e);
            button2_Click(sender, e);
            button3_Click(sender, e);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (thread1.IsAlive)
                thread1.Abort();

            if (thread2.IsAlive)
                thread2.Abort();

            if (thread3.IsAlive)
                thread3.Abort();
        }
    }
}