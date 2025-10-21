using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Timers;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using System.IO;
using System.Xml.Serialization;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Net.Sockets;
using System.Net;
using System.Runtime.Remoting.Messaging;

namespace l3
{
    public class ClientData
    {
        [XmlAttribute("Key1")]
        public string Key1 { get; set; }

        [XmlAttribute("Key2")]
        public string Key2 { get; set; }

        [XmlArray("Autos")]
        [XmlArrayItem("auto", Type = typeof(auto))]
        public List<auto> Autos { get; set; }
    }
    public partial class Form1 : Form
    {
        public static List<auto> autos = new List<auto>();
        BindingSource b = new BindingSource();

        #region MarkiAuto
        public Form1()
        {
            InitializeComponent();
            //CreateList();
            button3.Visible = false;
            button5.Visible = false;
            button4.Visible = false;
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            UpdateList();
            dataGridView1.AutoGenerateColumns = false;
            b.DataSource = autos;
            dataGridView1.DataSource = b;
            dataGridView1.DataBindingComplete += (s, args) => UpdateColor();
            Conect.BackColor = Color.Red;
        }
        private void update()
        {
            b.ResetBindings(false);
        }
        private void CreateList()
        {
            autos.Add(new Car("Toyota", "Model Y", 100, 150));
            autos.Add(new Car("Ford", "Model Z", 55, 170));
            autos.Add(new Truck("Honda", "Model B", 115, 100));
            autos.Add(new Truck("Audi", "Model A", 133, 120));
            autos.Add(new Car("Ford", "Model A", 140, 190));
            autos.Add(new Car("Audi", "Model Z", 140, 210));
            autos.Add(new Truck("Toyota", "Model B", 105, 145));
            autos.Add(new Car("Honda", "Model A", 90, 130));
        }
        private void UpdateList()
        {
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NameMarka", HeaderText = "Марка" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NameModel", HeaderText = "Модель" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Power", HeaderText = "Мощность (л.с.)" });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaxSpeed", HeaderText = "Максимальная скорость" });
            DataGridViewComboBoxColumn comboColumn = new DataGridViewComboBoxColumn
            {
                HeaderText = "Тип",
                DataSource = new List<string> { "Легковой", "Грузовик" },
                DataPropertyName = "Type"
            };
            dataGridView1.Columns.Add(comboColumn);
            dataGridView1.CurrentCellDirtyStateChanged += (s, e) =>
            {
                if (dataGridView1.IsCurrentCellDirty)
                {
                    if (autos[dataGridView1.CurrentCell.RowIndex].Type == "Легковой")
                    {
                        MoveVehicle(dataGridView1.CurrentCell.RowIndex, typeof(Truck));
                    }
                    else
                    {
                        MoveVehicle(dataGridView1.CurrentCell.RowIndex, typeof(Car));
                    }
                    dataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit);
                    UpdateColor();
                }
            };
        }
        private Random random = new Random();
        public void MoveVehicle(int index, Type newType)
        {
            if (index < 0 || index >= autos.Count)
                throw new ArgumentOutOfRangeException("Индекс вне допустимого диапазона");

            auto vehicle = autos[index];

            string marka = vehicle.NameMarka;
            string model = vehicle.NameModel;
            int power = vehicle.Power;
            int maxSpeed = vehicle.MaxSpeed;
            string RegNumber = vehicle.RegNumber;
            auto newVehicle;

            if (newType == typeof(Car))
            {
                newVehicle = new Car(marka, model, power, maxSpeed)
                {
                    RegNumber = RegNumber,
                    Multimedia = Loader.multimediaOptions[random.Next(Loader.multimediaOptions.Length)],
                    CountPB = random.Next(2, 8)
                };
            }
            else if (newType == typeof(Truck))
            {
                newVehicle = new Truck(marka, model, power, maxSpeed)
                {
                    RegNumber = RegNumber,
                    CountKol = random.Next(2, 10),
                    Vkyz = random.Next(1, 11)
                };
            }
            else
            {
                throw new ArgumentException("Неверный тип транспортного средства");
            }
            autos[index] = newVehicle;
        }
        private void UpdateColor()
        {
            int i = 0;
            foreach (var s in autos)
            {
                dataGridView1.Rows[i].Tag = autos[i].NameMarka;
                if (s.Type == "Легковой")
                {
                    dataGridView1.Rows[i].DefaultCellStyle.BackColor = Color.Red;
                }
                else
                {
                    dataGridView1.Rows[i].DefaultCellStyle.BackColor = Color.Yellow;
                }
                i++;
            }
        }
        Random r = new Random();
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Form2 f = new Form2(autos[dataGridView1.CurrentCell.RowIndex]);
            f.ShowDialog();
        }
        private int Menu_click = 0;
        private void button2_Click(object sender, EventArgs e)
        {
            if (Menu_click == 0)
            {
                Menu_click = 1;
                button3.Visible = true;
                button5.Visible = true;
                button4.Visible = true;
                label1.Visible = true;
                label2.Visible = true;
                label3.Visible = true;
            }
            else
            {
                Menu_click = 0;
                button3.Visible = false;
                button4.Visible = false;
                button5.Visible = false;
                label1.Visible = false;
                label2.Visible = false;
                label3.Visible = false;

            }
        }//меню вкл выкл
        private void SaveMenuItem_Click(object sender, EventArgs e)
        {
            using (FileStream fs = new FileStream("autos.xml", FileMode.Create))
            {
                XmlSerializer serializer = new XmlSerializer(typeof(List<auto>), new Type[] { typeof(Car), typeof(Truck) });
                serializer.Serialize(fs, autos);
            }

            MessageBox.Show("Список марок сохранен.");
        }

        private void LoadMenuItem_Click(object sender, EventArgs e)
        {
            if (File.Exists("autos.xml"))
            {
                using (FileStream fs = new FileStream("autos.xml", FileMode.Open))
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(List<auto>), new Type[] { typeof(Car), typeof(Truck) });
                    autos = (List<auto>)serializer.Deserialize(fs);
                }

                dataGridView1.DataSource = null;
                b.DataSource = autos;
                dataGridView1.DataSource = b;
                b.ResetBindings(false);
                MessageBox.Show("Список марок загружен.");
            }
            else
            {
                MessageBox.Show("Файл не найден.");
            }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }//close form

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 f = new Form3();
            f.ShowDialog();
            if (f.DialogResult == DialogResult.OK)
            {
                if (f.Type == "Легковой")
                {
                    autos.Add(new Car(f.Marka, f.Model, f.Power, f.MaxSpeed));
                }
                else
                {
                    autos.Add(new Truck(f.Marka, f.Model, f.Power, f.MaxSpeed));
                }
            }
            update();
        }//новая марка
        #endregion

        private string serverIP;
        private TcpClient client;
        private NetworkStream stream;
        private int serverPort;
        private StreamWriter writer;
        private StreamReader reader;
        private bool conect = false;

        private async void button6_Click(object sender, EventArgs e)
        {
            if (!conect)
            {
                serverIP = GetLocalIPAddress();
                serverPort = 12355;
                client = new TcpClient(serverIP, serverPort);
                var stream = client.GetStream();
                reader = new StreamReader(stream);
                writer = new StreamWriter(stream) { AutoFlush = true };
                await writer.WriteLineAsync("Connect");
                await writer.WriteLineAsync("SendData");
                foreach (var item in Loader.AutoGenerate)
                {
                    string xmlData = Serialize(item.Value);
                    byte[] data = Encoding.UTF8.GetBytes(xmlData);
                    byte[] dataLength = BitConverter.GetBytes(data.Length);
                    stream.Write(dataLength, 0, dataLength.Length);
                    stream.Write(data, 0, data.Length);
                }
                byte[] endMarker = BitConverter.GetBytes(0);
                stream.Write(endMarker, 0, endMarker.Length);
                Console.WriteLine("Данные отправлены на сервер.");
                Conect.BackColor = Color.Green;
                conect = true;

                _ = ReadMessages();
            }
            else
            {
                conect = false;
                await writer.WriteLineAsync("Disconnect");
                client.Close();
                Conect.BackColor = Color.Red;

                if (reader != null)
                {
                    reader.Dispose();
                    reader = null;
                }
            }
        }

        private async Task ReadMessages()
        {
            try
            {
                if (conect && reader != null)
                {
                    string message;
                    while (true)
                    {
                        message = await reader.ReadLineAsync();
                        if (message == null) break;

                        if (message.StartsWith("Сервер был выключен"))
                        {
                            HandleMessage(message);
                            conect = false;
                            Conect.BackColor = Color.Red;
                            break;
                        }

                        HandleMessage(message);
                    }
                }
            }
            catch (ObjectDisposedException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            finally
            {
                client.Close();
                reader?.Dispose();
                writer?.Dispose();
            }
        }

        public static string Serialize(List<auto> autos)
        {
            var xmlSerializer = new XmlSerializer(typeof(List<auto>));
            using (var stringWriter = new StringWriter())
            {
                xmlSerializer.Serialize(stringWriter, autos);
                return stringWriter.ToString();
            }
        }

        // Метод десериализации
        public static List<auto> Deserialize(string xml)
        {
            var xmlSerializer = new XmlSerializer(typeof(List<auto>));
            using (var stringReader = new StringReader(xml))
            {
                return (List<auto>)xmlSerializer.Deserialize(stringReader);
            }
        }
        private void HandleMessage(string message)
        {
            Console.WriteLine($"Сообщение от сервера: {message}");
        }

        public static string GetLocalIPAddress()
        {
            string hostName = Dns.GetHostName();
            var hostEntry = Dns.GetHostEntry(hostName);

            foreach (var ip in hostEntry.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork) 
                {
                    return ip.ToString();
                }
            }
            throw new Exception("IPv4-адрес не найден.");
        }
    }
}
