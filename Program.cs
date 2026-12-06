// // kor1

// List<Product> products = new List<Product>
// {
//     new Product("laptop", 1000, 3),
//     new Product("phone", 500, 10),
//     new Product("mouse", 20, 50),
//     new Product("keyboard", 45, 15)
// };

// foreach (Product p in products)
// {
//     Console.WriteLine($"{p.Name} - {p.Price} - in stock: {p.Quantity}");
// }
    
// Product first = products[0];
// first.Sell(5);
// first.Sell(3);
// Console.WriteLine(first.IsAvailable);
// first.AddStock(2);
// Console.WriteLine(first.IsAvailable);

// Product second = products[1];
// second.AddReview("great phone");
// second.AddReview("batari is the best.");
// foreach (string r in second.Reviews)
//     Console.WriteLine(r);

// Console.WriteLine(first.GetPriceWithVat());

// kor2

// List<Employee> employees = new List<Employee>
// {
//     new Manager("Ali", 2000, 500),
//     new Developer("Vali", 1500, 3)
// };

// foreach (Employee e in employees)
// {
//     Console.WriteLine(e);
//     Console.WriteLine(e.GetSalary());
// }

// kor3




// try
// {
//     IMyQueue<int> numbers = new MyQueue<int>();


//     numbers.Enqueue(10);

//     numbers.Enqueue(20);

//     numbers.Enqueue(30);

//     Console.WriteLine(numbers.Peek());

//     Console.WriteLine(numbers.Dequeue());

//     Console.WriteLine(numbers.Count);

//     IMyQueue<string> words = new MyQueue<string>();

//     words.Enqueue("first");

//     words.Enqueue("second");

//     Console.WriteLine(words.Dequeue());

//     Console.WriteLine(words.Dequeue());

//     Console.WriteLine(words.Dequeue());
// }
// catch (Exception ex)
// {
//     Console.WriteLine("karochi gavarit xatohay: " + ex.Message);
// }


//kor4 


List<int> first = new List<int> { 5, 2, 1, 4, 3, 5, 2 };
List<int> second = new List<int> { 2, 1, 2 };

Analyze(first);
Analyze(second);

static void Analyze(List<int> marks)
{
    for (int i = marks.Count - 1; i >= 0; i--)
    {
        if (marks[i] < 3)
            marks.RemoveAt(i);
    }

    if (marks.Count == 0)
    {
        Console.WriteLine("No marks left");
        return;
    }

    Console.WriteLine("Left: " + string.Join(" ", marks));

    int sum = 0;
    foreach (int m in marks)
        sum += m;
    double average = (double)sum / marks.Count;
    Console.WriteLine("Average: " + average);

    int above = 0;
    foreach (int m in marks)
    {
        if (m > average)
            above++;
    }
    Console.WriteLine("Above average: "+ above);
}