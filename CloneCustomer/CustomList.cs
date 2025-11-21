using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CloneCustomer
{
    public class CustomList<T> : IEnumerable<T>
    {

        private List<T> List = new();

        public int Count { get; }

        public T this[int index]
        {
            get { return List[index]; }
            set { List[index] = value; }
        }

        public void Add(T item) => List.Add(item);


        public IEnumerator<T> GetEnumerator() => List.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator()
        {
            throw new NotImplementedException();
        }


    }
}
