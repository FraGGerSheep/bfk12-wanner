using System.Data;
using BFK12_Spaceship_24_11_2026.models;

namespace BFK12_Spaceship_24_11_2026;

class Program
{
    static void Main(string[] args)
    {
        var node1 = new Node<SpaceShip>(new SpaceShip("Space", 10, "B"));
        var node2 = new Node<SpaceShip>(new SpaceShip("Space", 20, "B"));
        var node3 = new Node<SpaceShip>(new SpaceShip("Space", 30, "B"));
        
        node1.SetNextNode(node2);
        node2.SetNextNode(node3);
        node2.SetNextNode(node3);

        while (node1 != null)
        {
            Console.WriteLine(node1.GetData().Fuel);
            node1 = node1.GetNext();
        }
        
    }
}