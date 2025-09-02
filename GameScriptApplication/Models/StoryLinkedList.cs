using System.Collections.Generic;

namespace GameScriptManager.Models
{
    public class StoryLinkedList
    {
        private StoryNode? _head;
        public int Count { get; private set; }

        public void AddLast(int number, string text)
        {
            var node = new StoryNode(number, text);
            if (_head == null)
            {
                _head = node;
                Count = 1;
                return;
            }

            var current = _head;
            while (current.Next != null) current = current.Next;
            current.Next = node;
            Count++;
        }

        public IEnumerable<StoryNode> Enumerate()
        {
            var current = _head;
            while (current != null)
            {
                yield return current;
                current = current.Next;
            }
        }

        public void Clear()
        {
            _head = null;
            Count = 0;
        }

        // In-place Insertion Sort by relinking nodes
        public void InsertionSort()
        {
            StoryNode? sorted = null;
            var current = _head;

            while (current != null)
            {
                var next = current.Next;   // detach
                sorted = SortedInsert(sorted, current);
                current = next;
            }

            _head = sorted;
        }

        private static StoryNode SortedInsert(StoryNode? sortedHead, StoryNode node)
        {
            node.Next = null; // detach safety

            if (sortedHead == null || node.Number < sortedHead.Number)
            {
                node.Next = sortedHead;
                return node;
            }

            var current = sortedHead;
            while (current.Next != null && current.Next.Number <= node.Number)
            {
                current = current.Next;
            }

            node.Next = current.Next;
            current.Next = node;
            return sortedHead;
        }
    }
}
