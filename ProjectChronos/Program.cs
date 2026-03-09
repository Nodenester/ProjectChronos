using ProjectChronos.Data;
using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        Agent agent = new Agent();
        Console.Clear();

        await agent.StartInteraction();
    }
}
