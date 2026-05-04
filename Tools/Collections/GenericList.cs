using System;
using System.Collections.Generic;
using System.Text;

namespace Tools.Collections
{
    public class GenericList<T> : IGenericList<T>
    {
        private T[] _genericList;
        private int _size;
        private int _countedSize;

        public GenericList(int size = 100)
        {
            _size = size;
            _genericList = new T[size];
            _countedSize = 0;
        }

        public void AddItem(T item)
        {
            if (_countedSize + 1 > _size)
                throw new Exception("Error: The eleent cannot store any more information!");

            _genericList[_countedSize++] = item;

            Console.WriteLine(_countedSize);
        }

        public void DeleteItem(int index)
        {
            if (CheckForValidIndex(index))
                throw new Exception("Error: Out of bound index.");

            _genericList[index] = default;
            _countedSize--;
        }

        public T GetItem(int index)
        {
            if (CheckForValidIndex(index))
                throw new Exception("Error: Out of bound index.");

            return _genericList[index];
        }
        
        private bool CheckForValidIndex(int index) => (index < 0 || index >= _countedSize);
    }

    interface IGenericList<T>
    {
        void AddItem(T item);
        void DeleteItem(int index);
        T GetItem(int index);
    }
}