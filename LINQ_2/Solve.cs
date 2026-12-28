namespace LINQ_2
{
    static public class Solve
    {
       // 1. Get top 3 most expensive products
       static public void top3()
       {
            var res = Source.ProductList.OrderByDescending(x => x.UnitPrice).Take(3);

            foreach (var x in res)
            {
                Console.WriteLine(x);
            }
       }
    }
}
