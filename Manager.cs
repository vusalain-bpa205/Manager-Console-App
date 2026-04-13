using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp23
{
    internal class Manager<T> where T : BaseEntity
    {
        List<T> data = new List<T>();

        public void Add(T x)
        {
            for (int i = 0; i < data.Count; i++)
            {
                if (data[i].Id == x.Id)
                {
                    Console.WriteLine("var artiq");
                    return;
                }
            }

            data.Add(x);
            Console.WriteLine("elave olundu");
        }

        public void Remove(int id)
        {
            bool tapildi = false;

            for (int i = 0; i < data.Count; i++)
            {
                if (data[i].Id == id)
                {
                    data.RemoveAt(i);
                    Console.WriteLine("silindi");
                    tapildi = true;
                    break;
                }
            }

            if (!tapildi)
            {
                Console.WriteLine("yoxdu");
            }
        }

        public void Update(T x)
        {
            bool tapildi = false;

            for (int i = 0; i < data.Count; i++)
            {
                if (data[i].Id == x.Id)
                {
                    data[i] = x;
                    Console.WriteLine("yenilendi");
                    tapildi = true;
                    break;
                }
            }

            if (!tapildi)
            {
                Console.WriteLine("tapilmadi");
            }
        }

        public T GetById(int id)
        {
            for (int i = 0; i < data.Count; i++)
            {
                if (data[i].Id == id)
                {
                    return data[i];
                }
            }

            Console.WriteLine("yoxdu");
            return null;
        }

        public List<T> GetAll()
        {
            return data;
        }
    }
    
    }

