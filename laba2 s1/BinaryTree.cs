using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba2_s1
{
    public class BinaryTree<T> : IEnumerable<T> where T : class
    {
        private class Node
        {
            public T Value;
            public Node Left;
            public Node Right;

            public Node(T value)
            {
                Value = value;
            }
        }

        private Node root;
        private IComparer<T> comparer;

        public BinaryTree(IComparer<T> comp)
        {
            comparer = comp;
        }

        public void Add(T value)
        {
            root = AddRecursive(root, value);
        }

        private Node AddRecursive(Node node, T value)
        {
            if (node == null)
                return new Node(value);

            if (comparer.Compare(value, node.Value) < 0)
                node.Left = AddRecursive(node.Left, value);
            else
                node.Right = AddRecursive(node.Right, value);

            return node;
        }

        public IEnumerator<T> GetEnumerator()
        {
            return InOrder(root).GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        private IEnumerable<T> InOrder(Node node)
        {
            if (node != null)
            {
                foreach (var v in InOrder(node.Left))
                    yield return v;

                yield return node.Value;

                foreach (var v in InOrder(node.Right))
                    yield return v;
            }
        }
    }
}
