using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssSoulation.GenericClass
{
    internal class FixedSizeList<T>
    {

        private List<T> _list;
        private int _capacity;
        public FixedSizeList(int capacity)
        {
            _capacity = capacity;
            _list = new List<T>(capacity);
        }

        public void Add(T val)
        {
            if (_list.Count == _capacity) throw new InvalidOperationException("Cannot add more items — the list is full.");
            _list.Add(val);
        }
        public T Get(int index)
        {
            if (index < 0 || index >= _list.Count)
                throw new IndexOutOfRangeException("Invalid index — out of range.");
            return _list[index];
        }



    }
}
