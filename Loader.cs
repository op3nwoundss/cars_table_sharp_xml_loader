using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Deployment.Application;

namespace l3
{
    
    internal class Loader
    {
        public static Dictionary<Tuple<string, string>, List<auto>> AutoGenerate = new Dictionary< Tuple<string,string>, List<auto>>();
        static Random r = new Random();
        private static Random random = new Random();

        private static string[] marks = { "Toyota", "Ford", "BMW", "Audi", "Honda" };
        private static string[] models = { "Model X", "Model Y", "Model Z", "Model A", "Model B" };
        public static string[] multimediaOptions = { "Standard", "Premium", "Luxury" };
        private static string[] types = {"Легковой" ,"Грузовик"};
        private static int Progress = 0;

        public static Car GenerateRandomCar(string NameMarka, string NameModel,int Power,int MaxSpeed)
        {
            Car car = new Car("0", "", 1, 0);

            car.NameMarka = NameMarka;
            car.NameModel = NameModel;
            car.Power = Power;
            car.Type = "Легковой";
            car.MaxSpeed = MaxSpeed;
            car.RegNumber = GenerateRandomRegNumber();
            car.Multimedia = multimediaOptions[random.Next(multimediaOptions.Length)];
            car.CountPB = random.Next(2, 8);
            return car;
        }

        public static Truck GenerateRandomTruck(string NameMarka, string NameModel, int Power, int MaxSpeed)
        {
            Truck truck = new Truck("", "", 1, 1);
            truck.NameMarka = NameMarka;
            truck.NameModel = NameModel;
            truck.Power = Power;
            truck.Type = "Грузовик";
            truck.MaxSpeed = MaxSpeed;
            truck.RegNumber = GenerateRandomRegNumber();
            truck.CountKol = random.Next(4, 9);
            truck.Vkyz = random.Next(1, 10);
            return truck;
        }
        public static string GenerateRandomRegNumber()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, 6).Select(s => s[random.Next(s.Length)]).ToArray());
        }

        private static void UpdateProgress(int newProgress)
        {
            Progress = newProgress;
        }
        public static void load(auto auto)
        {
            List<auto> list = new List<auto>();
            Tuple<string, string> t = new Tuple<string, string>(auto.NameMarka, auto.NameModel);
            if (AutoGenerate.ContainsKey(t) == false)
            {
                int a = r.Next(10, 20);
                
                for (int i = 0; i < a; i++)
                {
                    if(auto.Type == "Легковой")
                    {
                        list.Add(GenerateRandomCar(auto.NameMarka, auto.NameModel, auto.Power, auto.MaxSpeed));
                        AutoGenerate[t] = list;
                    }
                    else
                    {
                        list.Add(GenerateRandomTruck(auto.NameMarka, auto.NameModel, auto.Power, auto.MaxSpeed));
                        AutoGenerate[t] = list;
                    }
                    int b = ((i+1) * 100) / a;
                    UpdateProgress(b);
                    Thread.Sleep(3000-a * 100);
                }
            }
            else //если зашли к уже готовому списку
            {
                UpdateProgress(100);
            }
            
        }

        public static int getProgress()
        {
            return Progress;
        }
    }
}
