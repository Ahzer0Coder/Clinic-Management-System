using Datastructure_project.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datastructure_project.DataStructures
{
    internal class HashTable
    {
        private class Node
        {
            public string Key;
            public Patient Value;
            public Node Next;

            public Node(string key, Patient value)
            {
                Key = key;
                Value = value;
                Next = null;
            }
        }

        private Node[] buckets;  
        private int size;         

        public int Count { get; private set; }

        public HashTable(int size = 101)
        {
            this.size = size;
            buckets = new Node[size];
            Count = 0;
        }

        private int GetIndex(string key)
        {
            int hash = 0;
            foreach (char c in key)
            {
                hash = (hash * 31 + c) % size;
            }
            return hash;
        }

        public bool Add(string key, Patient value)
        {
            int index = GetIndex(key);

            Node current = buckets[index];
            while (current != null)
            {
                if (current.Key == key)
                    return false;          
                current = current.Next;
            }

            Node newNode = new Node(key, value);
            newNode.Next = buckets[index]; 
            buckets[index] = newNode;
            Count++;
            return true;
        }

        public Patient Find(string key)
        {
            int index = GetIndex(key);

            Node current = buckets[index];
            while (current != null)
            {
                if (current.Key == key)
                    return current.Value;
                current = current.Next;
            }
            return null;
        }

        public bool Remove(string key)
        {
            int index = GetIndex(key);

            Node current = buckets[index];
            Node previous = null;

            while (current != null)
            {
                if (current.Key == key)
                {
                    if (previous == null)
                        buckets[index] = current.Next;   
                    else
                        previous.Next = current.Next;

                    Count--;
                    return true;
                }
                previous = current;
                current = current.Next;
            }
            return false;
        }

        public List<Patient> GetAll()
        {
            List<Patient> result = new List<Patient>();
            for (int i = 0; i < size; i++)
            {
                Node current = buckets[i];
                while (current != null)
                {
                    result.Add(current.Value);
                    current = current.Next;
                }
            }
            return result;
        }
    }

}
