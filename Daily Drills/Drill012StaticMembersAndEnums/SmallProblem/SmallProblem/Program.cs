namespace SmallProblem;

enum TicketStatus
{
    Open,
    InProgress,
    Resolved,
    Closed
}

class Program
{
    
    static void Main(string[] args)
    {
        List<SupportTicket> tickets = new List<SupportTicket>
        {
            new SupportTicket("Login page crashes"),
            new SupportTicket("Password reset email missing")
        };
        
        PrintTickets(tickets);
        Console.WriteLine();

        int id;

        while (true)
        {
            Console.Write("Ticket ID: ");

            if (int.TryParse(Console.ReadLine(), out id))
            {
                break;
            }

            Console.WriteLine("Invalid ID. Enter an integer.");
        }

        int index = FindTicketIndex(tickets, id);

        if (index == -1)
        {
            Console.WriteLine("Ticket not found.");
            return;
        }
        
        Console.Write("Action: ");
        
        string action = Console.ReadLine().ToLower();

        switch (action)
        {
            case "start":
                TryUpdateTicket(() => tickets[index].StartWork());
                break;
            case "resolve":
                TryUpdateTicket(() => tickets[index].Resolve());
                break;
            case "close":
                TryUpdateTicket(() => tickets[index].Close());
                break;
            case "reopen":
                TryUpdateTicket(() => tickets[index].Reopen());
                break;
            default:
                Console.WriteLine("Unknown Action");
                break;
        }

        Console.WriteLine();
        PrintTickets(tickets);

    }

    static void PrintTickets(List<SupportTicket> tickets)
    {
        foreach (var ticket in tickets)
        {
            Console.WriteLine($"{ticket.Id}. {ticket.Title} - {ticket.Status}");
        }
    }

    static int FindTicketIndex(List<SupportTicket> tickets, int id)
    {
        for (int i = 0; i < tickets.Count; i++)
        {
            if (tickets[i].Id == id) return i;
        }

        return -1;
    }
    
    static void TryUpdateTicket(Func<bool> action)
    {
        Console.WriteLine(action() ? "Status updated." : "Invalid status change.");
    }
}

class SupportTicket
{
    private static int nextId = 1;
    public int Id { get; }
    public TicketStatus Status { get; private set; } = TicketStatus.Open;
    public readonly string Title;
    
    public SupportTicket(string title)
    {
        Title = title;
        Id = nextId;
        nextId++;
    }

    public bool StartWork()
    {
        if (Status != TicketStatus.Open) return false;
        Status = TicketStatus.InProgress;
        return true;
    }

    public bool Resolve()
    {
        if (Status != TicketStatus.InProgress) return false;
        Status = TicketStatus.Resolved;
        return true;
    }

    public bool Close()
    {
        if (Status != TicketStatus.Resolved) return false;
        Status = TicketStatus.Closed;
        return true;
    }

    public bool Reopen()
    {
        if (Status != TicketStatus.Closed) return false;
        Status = TicketStatus.Open;
        return true;
    }
}