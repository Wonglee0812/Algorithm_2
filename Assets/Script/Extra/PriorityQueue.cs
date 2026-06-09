using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

//Data packet structure
public class PriorityQueue<T>
{
    private List<(T items, float priority)> elements = new List<(T items, float priority)>();
    public int Count => elements.Count;
    //Initiallize
    public void Enqueue(T item, float priority)
    {
        elements.Add((item, priority));
        int i = elements.Count - 1;
        while(i > 0)
        {
            //Take parent
            int Parent = (i - 1) / 2;
            //Check 
            if (elements[i].priority < elements[Parent].priority)
            {
                //Swap
                var temp = elements[Parent];
                elements[Parent] = elements[i];
                elements[i] = temp;
                //Update
                i = Parent;
            } 
            else
            {
                break;
            }    
        }    
    }

    public T Dequeue()
    {
        //Save the first element
        var firstEle = elements[0];
        //Overwrite first element by the last
        elements[0] = elements[elements.Count - 1];
        //Remove the last elements
        elements.RemoveAt((elements.Count - 1));
        int i = 0;
        //Whill i possesses left child
        while ((2 * i + 1) < elements.Count)
        {
            int leftChild = 2 * i + 1;
            int rightChild = 2 * i + 2;
            int smallestIndex = leftChild;
            //Check the right child
            if(rightChild < elements.Count && elements[rightChild].priority < elements[leftChild].priority)
            {
                smallestIndex = rightChild;
                if (elements[i].priority <= elements[smallestIndex].priority)
                {
                    break;
                }    
                else
                {
                    var temp = elements[smallestIndex];
                    elements[smallestIndex] = elements[i];
                    elements[i] = temp;
                    //Update
                    i = smallestIndex;
                }    
            }    
        }    
        return firstEle.items;
    }
}    