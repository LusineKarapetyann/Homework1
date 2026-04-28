using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework1
{
    internal class MyList
    {
        private int[] _items;
        private int _count;

        public void Print()
        {
            for (int i = 0; i < _count; i++)
                Console.Write(_items[i] + " ");

            Console.WriteLine();
        }

        public MyList()
        {
            _items = new int[4];
            _count = 0;
        }
        public void Add(int item)
        {
            EnsureCapacity();
            _items[_count++] = item;
        }
        public void AddRange(int[] items)
        {
            if (items == null)
                return;

            foreach (int item in items)
                Add(item);
        }
        public bool Remove(int item)
        {
            int index = -1;
            for(int i = 0; i < _count; i++)
            {
                if (_items[i] == item)
                {
                    index = i;
                    break;
                }
            }
            if (index == -1)
                return false; 

            for(int i = index; i < _count-1; i++) 
                _items[i] = _items[i+1];

            _count--;
            return true;
                
        }
        public bool TryGet(int index, out int value)
        {
            if (index < 0 || index >= _count)
            {
                value = 0;
                return false;
            }
            value = _items[index];
            return true;
        }
        private void EnsureCapacity()
        {
            if (_count < _items.Length)
                return;

            int newSize = _items.Length * 2;
            int[] newArray = new int[newSize];

            //Array.Copy(_items, newArray, _items.Length);
            for (int i = 0; i < _items.Length; i++)
                newArray[i] = _items[i];

            _items = newArray;
        }
        public int Count { get { return _count; } }
        public void Clear()
        {
            _count = 0;
        }
        public int IndexOf(int item)
        {
            for(int i =0; i < _count; i++)
            {
                if (_items[i] == item)
                    return i;
            }
            return -1;
        }
        public bool Contains(int item)
        {
            return IndexOf(item) != -1;
        }
        public int this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                    throw new IndexOutOfRangeException();

                return _items[index];
            }
            set 
            {
                if (index < 0 || index >= _count)
                    throw new IndexOutOfRangeException();

                _items[index] = value;
            }
        }

    }
}
