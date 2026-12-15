using System.Dynamic;

namespace BFK12_Spaceship_24_11_2026.models;

public class Node<T>
{
    private T data;
    private Node<T> next;

    public Node(T data)
    {
        this.data = data;
    }
    public T GetData()
    {
        return data;
    }

    public Node<T> GetNext()
    {
        return next;
    }

    public void SetData(T data)
    {
        this.data = data;
    }
    public void SetNextNode(Node<T> node)
    {
        next = node;
    }
    
    
}