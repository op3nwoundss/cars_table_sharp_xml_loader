using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace l3
{
    public partial class Form2 : Form
    {
        System.Timers.Timer timer;
        private void UpdateListCar()
        {
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NameMarka", HeaderText = "Марка" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NameModel", HeaderText = "Модель" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Power", HeaderText = "Мощность (л.с.)" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaxSpeed", HeaderText = "Максимальная скорость" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Type", HeaderText = "Тип" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "RegNumber", HeaderText = "Номер регистрации" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Multimedia", HeaderText = "Мультмедия" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CountPB", HeaderText = "Количество п/б" });
            
        }
        private void UpdateListTruck()
        {
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NameMarka", HeaderText = "Марка" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NameModel", HeaderText = "Модель" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Power", HeaderText = "Мощность (л.с.)" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaxSpeed", HeaderText = "Максимальная скорость" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Type", HeaderText = "Тип" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "RegNumber", HeaderText = "Номер регистрации" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CountKol", HeaderText = "Кол-во колес" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Vkyz", HeaderText = "Обьем кузова" });
            
        }
        

        List<auto> Au = new List<auto>();
        int k = 0;
        int progress = 0;
        int FlagNewAdd = 0;
        private void Timer_Tick(object sender, EventArgs e)
        {
            if (FlagNewAdd == 0)
            {
                if (Loader.getProgress() == 100 && progress == 0)
                {
                    List<auto> list = new List<auto>();
                    progress = 100;
                    list = Loader.AutoGenerate[t].ToList();
                    progressBar1.Invoke(new Action(() => progressBar1.Value = 100));
                    FlagNewAdd = 1;
                    for (int i = 0; i < list.Count; i++)
                    {
                        int b = ((i + 1) * 100) / list.Count;
                       
                        progressBar1.Invoke(new Action(() => progressBar1.Value = b));

                        auto A = list[i];
                        if (A.Type == "Легковой")
                        {
                            if (dataGridView1.InvokeRequired)
                            {
                                dataGridView1.Invoke(new Action(() => dataGridView1.Rows.Add(A.NameMarka, A.NameModel, A.Power, A.MaxSpeed, A.Type, A.RegNumber, (A as Car).Multimedia, (A as Car).CountPB)),progress);
                            }
                            else
                            {
                                dataGridView1.Rows.Add(A.NameMarka, A.NameModel, A.Power, A.MaxSpeed, A.Type, A.RegNumber, (A as Car).Multimedia, (A as Car).CountPB);
                            }
                        }
                        else
                        {
                            if (dataGridView1.InvokeRequired)
                            {
                                dataGridView1.Invoke(new Action(() => dataGridView1.Rows.Add(A.NameMarka, A.NameModel, A.Power, A.MaxSpeed, A.Type, A.RegNumber, (A as Truck).CountKol, (A as Truck).Vkyz)),progress);
                            }
                            else
                            {
                                dataGridView1.Rows.Add(A.NameMarka, A.NameModel, A.Power, A.MaxSpeed, A.Type, A.RegNumber, (A as Truck).CountKol, (A as Truck).Vkyz);
                            }
                        }
                    }
                    timer.Stop();
                }
                else
                {
                    if (Loader.getProgress() > progress)
                    {
                        progress = Loader.getProgress();
                       

                        progressBar1.Invoke(new Action(() => progressBar1.Value = progress));
                        List<auto> list = new List<auto>();
                        list = Loader.AutoGenerate[t].ToList();
                        auto A = list[list.Count - 1];
                        if (A.Type == "Легковой")
                        {
                            if (dataGridView1.InvokeRequired)
                            {
                                dataGridView1.Invoke(new Action(() => dataGridView1.Rows.Add(A.NameMarka, A.NameModel, A.Power, A.MaxSpeed, A.Type, A.RegNumber, (A as Car).Multimedia, (A as Car).CountPB)));
                            }
                            else
                            {
                                dataGridView1.Rows.Add(A.NameMarka, A.NameModel, A.Power, A.MaxSpeed, A.Type, A.RegNumber, (A as Car).Multimedia, (A as Car).CountPB);
                            }
                        }
                        else
                        {
                            if (dataGridView1.InvokeRequired)
                            {
                                dataGridView1.Invoke(new Action(() => dataGridView1.Rows.Add(A.NameMarka, A.NameModel, A.Power, A.MaxSpeed, A.Type, A.RegNumber, (A as Truck).CountKol, (A as Truck).Vkyz)));
                            }
                            else
                            {
                                dataGridView1.Rows.Add(A.NameMarka, A.NameModel, A.Power, A.MaxSpeed, A.Type, A.RegNumber, (A as Truck).CountKol, (A as Truck).Vkyz);
                            }
                        }
                        if(progress == 100)
                        {
                            timer.Stop();
                        }
                    }
                }
            }
        }
        Random r = new Random();
        private Tuple<string, string> t;
        public Form2(auto auto)
        {
            InitializeComponent();
            timer = new System.Timers.Timer(r.Next(500));
            Thread thread = new Thread(()=> Loader.load(auto));
            t = new Tuple<string, string>(auto.NameMarka, auto.NameModel);
            thread.Start();
            if (auto.Type == "Легковой")
            {
                UpdateListCar();
            }
            else
            {
                UpdateListTruck();
            }
            progress = 0;
            FlagNewAdd = 0;
            timer.Elapsed += Timer_Tick;
            timer.AutoReset = true;
            timer.Start();
        }
    }
  
}
