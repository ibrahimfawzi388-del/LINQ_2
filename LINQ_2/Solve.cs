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
        
        //2. show page 2 of products, with page size = 5
        static public void page2(int p,int s)
        {
            int page=p;
            int size=s;
            var res = Source.ProductList.Skip((p-1)*s).Take(s);
            foreach (var x in res)
            {
                Console.WriteLine(x);
            }
        }

    }
}
