//////////////////////////////////////////////////////////////////////////
//
//	IPriorityQueue.cs
//	Автор: Crooked Head
//  Unity Store: https://assetstore.unity.com/packages/templates/systems/turn-based-strategy-framework-50282
//	
//	Описание:	Интерфейс представляет очередь с приоритетом
//		    
/////////////////////////////////////////////////////////////////////////////////

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MG_HexGameTBS.Pathfinding
{
    public interface IPriorityQueue<T>
    {
        int Count { get; }
        void Enqueue(T item, float priority);
        T Dequeue();
    }

    class PriorityQueueNode<T> : IComparable
    {
        public T Item { get; private set; }
        public float Priority { get; private set; }

        public PriorityQueueNode(T item, float priority)
        {
            //Debug.Log("<color=green>PriorityQueueNode PriorityQueueNode()</green>");
            Item = item;
            Priority = priority;
        }

        public int CompareTo(object obj)
        {
            //Debug.Log("<color=green>PriorityQueueNode CompareTo()</green>");
            return Priority.CompareTo((obj as PriorityQueueNode<T>).Priority);
        }
    }
}
