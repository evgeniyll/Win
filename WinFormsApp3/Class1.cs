using System;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace WinFormsApp3
{


    public class Subscriber : IComparable<Subscriber>
    {
        public string LastName { get; set; }
        public string Email { get; set; }
        public Dictionary<string, decimal> Subscriptions { get; set; }

        public Subscriber()
        {
            Subscriptions = new Dictionary<string, decimal>();
        }

        public Subscriber(string lastName, string email) : this()
        {
            LastName = lastName;
            Email = email;
        }

        public decimal TotalCost => Subscriptions.Values.Sum();

        public int CompareTo(Subscriber other)
        {
            if (other == null) return 1;
            return this.TotalCost.CompareTo(other.TotalCost);
        }

        public override string ToString()
        {
            return $"{LastName};{Email};{TotalCost}";
        }
    }

    public class Collection<T> : IEnumerable<T> where T : IComparable<T>, new()
    {
        private T[] _items;
        private int _count;

        public Collection()
        {
            _items = new T[4];
            _count = 0;
        }

        public void Add(T item)
        {
            if (_count == _items.Length)
            {
                Array.Resize(ref _items, _items.Length * 2);
            }
            _items[_count++] = item;
        }

        public void Sort()
        {
            for (int i = 0; i < _count - 1; i++)
            {
                for (int j = 0; j < _count - i - 1; j++)
                {
                    if (_items[j].CompareTo(_items[j + 1]) > 0)
                    {
                        T temp = _items[j];
                        _items[j] = _items[j + 1];
                        _items[j + 1] = temp;
                    }
                }
            }
        }

        public void Work(Action<T> action)
        {
            for (int i = 0; i < _count; i++)
            {
                action(_items[i]);
            }
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < _count; i++)
            {
                yield return _items[i];
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
    public partial class MainForm : Form
    {
        public Collection<Subscriber> _myCollection ;

        public  void LoadData(string filePath)
        {
            _myCollection = new Collection<Subscriber>();
            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                string[] parts = line.Split(';');
                if (parts.Length < 4) continue;

                Subscriber sub = new Subscriber(parts[0], parts[1]);
                for (int i = 2; i < parts.Length; i += 2)
                {
                    if (i + 1 < parts.Length)
                    {
                        sub.Subscriptions[parts[i]] = decimal.Parse(parts[i + 1]);
                    }
                }
                _myCollection.Add(sub);
            }
        }
        public void SaveData(string filePath)
        {
            

            List<string> lines = new List<string>();

            foreach (var sub in _myCollection)
            {
                
                StringBuilder sb = new StringBuilder();
                sb.Append($"{sub.LastName};{sub.Email}");

                
                foreach (var pair in sub.Subscriptions)
                {
                    sb.Append($";{pair.Key};{pair.Value}");
                }

                lines.Add(sb.ToString());
            }

           
            File.WriteAllLines(filePath, lines, Encoding.UTF8);
        }
        private void DoublePriceForJournal(string journalName)
        {
            _myCollection.Work(sub => {
                if (sub.Subscriptions.ContainsKey(journalName))
                {
                    sub.Subscriptions[journalName] *= 2;
                }
            });
        }

        private void ShowRichSubscriber()
        {
            var topSub = _myCollection.OrderByDescending(s => s.TotalCost).FirstOrDefault();
            if (topSub != null)
            {
                MessageBox.Show($"{topSub.LastName}: {topSub.TotalCost}");
            }
        }

        private void ShowAverageForJournal(string journalName)
        {
            var prices = _myCollection
                .Where(s => s.Subscriptions.ContainsKey(journalName))
                .Select(s => s.Subscriptions[journalName]);

            if (prices.Any())
            {
                MessageBox.Show(prices.Average().ToString());
            }
        }
        public void UpdateDataGridView(DataGridView w)
        {
           
           


            w.DataSource = _myCollection.Select(s => new
            {
                Фамилия = s.LastName,
                Электронная_Почта = s.Email,
                Количество_Журналов = s.Subscriptions.Count,
                Общая_Стоимость = s.TotalCost
            }).ToList();

            
            
        }
    }
}