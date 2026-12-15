using BFK12_Spaceship_24_11_2026.models;

namespace BFK12_Spaceship_24_11_2026;

public class LinkedList<T>
{
    private Node<T> head;
    private int lenght = 0;

    public LinkedList(T data)
    {
        head = new Node<T>(data);
        lenght++;
    }
    
    public bool IsEmpty()
    {
         return head == null;
    }
    
    public int Length()
    {
        return lenght;
        
    }

    public T Get(int index)
    {
        var i = 0;
        var current = head;
        
        while (current != null)
        {
            if (i == index)
            {
                return current.GetData();
            }
            i++;
            current = current.GetNext();

        }
        return default(T);
    }
    
    public void Replace(int index, T data)
    {
        var i = 0;
        var current = head;
        
        while (current != null && index != i)
        {
            i++;
            current = current.GetNext();
        }

        current?.SetData(data);
    }
    
    public void Add(int index,T data)
    {
        var node = new Node<T>(data);
        
        var i = 0;
        var current = head;
        Node<T> previous = null;
        while (current != null && i != index)
        {
                
            i++;
            previous = current;
            current = current.GetNext();
        }
        
        if (previous != null)
        {
            previous.SetNextNode(node);
        } else 
        {
            head = node;
        }
                
        node.SetNextNode(current);
        lenght++;
    }

    public void AddFirst(T data)
    {
        var current = head;
        head = new Node<T>(data);
        head.SetNextNode(current);
        lenght++;
    }

    public void AddLast(T data)
    {
        if (head == null)
        {
            head = new Node<T>(data);
            lenght++;
            return;
        }
        var current = head;
        while (current.GetNext() != null )
        {
            current = current.GetNext();
        }
        
        current.SetNextNode(new Node<T>(data));
        lenght++;
    }
    
    public void RemoveAt(int index)
    {
        var i = 0;
        var current = head;
        Node<T> previous = null;
        
        while (current != null &&  index != i)
        {
            i++;
            previous = current;
            current = current.GetNext();
        }

        if (current == null)
        {
            return;
        }
        
        if (previous != null)
        {
            previous.SetNextNode(current.GetNext());
        }
        else
        {
            head = current.GetNext();
        }
        lenght--;
    }

    public void RemoveFirst()
    {
        head = head.GetNext();
        lenght--;
    }

    public void RemoveLast()
    {
        var current = head;
        Node<T> previous = null;
        
        if (current == null)
        {
            return;
        }
        
        while (current.GetNext() != null)
        {
            previous = current;
            current = current.GetNext();
            
        }
        
        if (previous != null)
        {
            previous.SetNextNode(null);
        }
        else
        {
            head = null;
        }
        
        lenght--;
    }
    
    
}