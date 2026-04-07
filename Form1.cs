using System;
using System.Management;
using System.Windows.Forms;
using System.IO;

namespace ElectronicComputerLabs
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Console.WriteLine("aboba1");
            this.Load += new System.EventHandler(this.Form1_Load);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            GetBaseBoard();
            GetCPU();
            GetRAM();
            Console.WriteLine("aboba");
        }

        private void GetBaseBoard()
        {
            ManagementObjectSearcher searcher =
                new ManagementObjectSearcher("SELECT * FROM Win32_BaseBoard");

            foreach (ManagementObject obj in searcher.Get())
            {
                labelManufacturer.Text = "Производитель: " + obj["Manufacturer"];
                labelModel.Text = "Модель: " + obj["Product"];
            }
        }

        private void GetCPU()
        {
            ManagementObjectSearcher searcher =
                new ManagementObjectSearcher("SELECT * FROM Win32_Processor");

            foreach (ManagementObject obj in searcher.Get())
            {
                string name = obj["Name"].ToString();
                int cores = Convert.ToInt32(obj["NumberOfCores"]);
                double mhz = Convert.ToDouble(obj["MaxClockSpeed"]);
                double ghz = Math.Round(mhz / 1000, 2);

                labelCPUName.Text = "Модель: " + name;
                labelCores.Text = "Ядра: " + cores;
                labelFrequency.Text = "Частота: " + ghz + " ГГц";
            }
        }

        private void GetRAM()
        {
            ManagementObjectSearcher searcher =
                new ManagementObjectSearcher("SELECT * FROM Win32_PhysicalMemory");

            int count = 0;
            double totalMB = 0;

            listBoxRAM.Text = "";

            foreach (ManagementObject obj in searcher.Get())
            {
                count++;

                double bytes = Convert.ToDouble(obj["Capacity"]);
                double mb = bytes / 1024 / 1024;
                double gb = mb / 1024;

                totalMB += mb;

                listBoxRAM.Text += $"Модуль {count}: {Math.Round(mb)} МБ ({Math.Round(gb, 2)} ГБ)\n";
            }

            double totalGB = totalMB / 1024;

            labelTotalRAM.Text = $"Итого: {Math.Round(totalMB)} МБ ({Math.Round(totalGB, 2)} ГБ)";
        }
    }
}
