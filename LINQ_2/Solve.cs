using System.Collections;
using System.Drawing;
using System.Text.RegularExpressions;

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
        static public void page2(int p, int s)
        {
            int page = p;
            int size = s;
            var res = Source.ProductList.Skip((p - 1) * s).Take(s);
            foreach (var x in res)
            {
                Console.WriteLine(x);
            }
        }
        //3. Take products from the list as long as Their UnitPrice is less than
        //$25 (list is ordered by price).
        static public void PriceLess25()
        {
            var res = Source.ProductList.OrderBy(x => x.UnitPrice).TakeWhile(x => x.UnitPrice < 25);
            foreach (var x in res)
            {
                Console.WriteLine(x);
            }
        }
        // 4. Check if ALL products in the "Seafood" category are in stock
        static public void CheckInStock()
        {
            var res = Source.ProductList.Where(x => x.Category == "Seafood").All(x => x.UnitsInStock > 0);
            Console.WriteLine(res);
        }
        //5. Check if the ID list contains 9
        //int[] ids = { 3, 9, 13, 18 };
        static public void CheckInList()
        {
            int[] ids = { 3, 9, 13, 18 };
            var res = ids.Contains(9);
            Console.WriteLine(res);
        }
        //6. Group all products by Category and print each group with its
        //product count.
        static public void groupbycategory()
        {
            var res = Source.ProductList.GroupBy(x => x.Category);
            foreach (var x in res)
            {
                Console.WriteLine($"{x.Key},{x.Count()}");
            }
        }
        //7. Group products by Category and project only product names per group
        static public void groupbycategory2()
        {
            var res = Source.ProductList.GroupBy(x => x.Category).Select(x => new { gname = x.Key, pname = x.Select(p => p.ProductName).ToList() });
            foreach (var g in res)
            {
                Console.WriteLine($"{g.gname} : ");
                foreach (var n in g.pname)
                {
                    Console.Write($"{n} , ");
                }
                Console.WriteLine("\n");
            }
        }
        //8. Find all categories that have MORE THAN 3 products
        static public void findcategories()
        {
            var res = Source.ProductList.GroupBy(x => x.Category).Where(x => x.Count() > 3);
            foreach (var x in res)
            {
                Console.WriteLine($"{x.Key},{x.Count()}");
            }
        }
        //9. Using QUERY SYNTAX, group customers by Country, and for each
        //group select { Country, Count, TotalOrderValue}.
        static public void QUERYGROUP()
        {
            var res = from c in Source.CustomerList
                      group c by c.Country into g
                      select new { g.Key, num = g.Count(), TotalOrderValue = g.Sum(x => x.Orders.Sum(o => o.Total)) };
            foreach (var x in res)
            {
                Console.WriteLine(x);
            }
        }
        //10. Calculate the total number of units in stock across all products
        static public void numberofunits()
        {
            var res = Source.ProductList.Where(x => x.UnitsInStock > 0).Count();
            Console.WriteLine(res);
        }
        //11. Find the CHEAPEST and MOST EXPENSIVE product prices
        static public void CHEAPESTEXPENSIVEproduct()
        {
            var res = Source.ProductList.OrderByDescending(x => x.UnitPrice);

            Console.WriteLine($"EXPENSIVE : {res.FirstOrDefault()} {"\n"}CHEAPEST : {res.LastOrDefault()}");
        }
        //12. Get a distinct list of all product categories
        static public void distinctlist()
        {
            var res = Source.ProductList.Select(p => p.Category).Distinct().ToList();
            foreach (var x in res)
            {
                Console.WriteLine(x);
            }
        }
        //13. find product IDs that are in setA but NOT in setB
        static public void insetANOTinsetB()
        {
            int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            int[] setB = { 3, 6, 9, 12, 15, 13 };
            var res = setA.Except(setB);
            foreach (var x in res)
            {
                Console.WriteLine(x);
            }
        }
        //14. Find countries that appear in list1 but NOT in list2
        //(case-insensitive).
        static public void inlist1NOTinlist2()
        {
            string[] list1 = { "Germany", "France", "UK", "Spain" };
            string[] list2 = { "france", "SPAIN", "Italy" };
            var res = list1.Except(list2, StringComparer.OrdinalIgnoreCase);
            foreach (var x in res)
            {
                Console.WriteLine(x);
            }
        }
        //15. Build a Dictionary<int, Product> keyed by ProductID.Then
        //retrieve and print the product with ID = 18.
        static public void BuildaDictionary()
        {
            Dictionary<int, Product> dic = Source.ProductList.ToDictionary(p => p.ProductID);
            if(dic.TryGetValue(18,out var p))
            {
                Console.WriteLine(p);
            }
        }
        //16. Get the first product whose price is greater than $50.
        static public void firstproductGreaterthan50()
        {
            var res = Source.ProductList.FirstOrDefault(x=>x.UnitPrice>50);
            Console.WriteLine(res);
        }
        //17. Try to get the first product with a price > $500. it returns null instead of throwing.
        static public void firstproductGreaterthan500()
        {
            var res = Source.ProductList.FirstOrDefault(x => x.UnitPrice > 500);
            Console.WriteLine(res);
        }
        //18. Generate a multiplication table row for 7
        static public void multiplication7()
        {
            var res = Enumerable.Range(1, 12).Aggregate("",(a, b) => a+$"7*{b}={b* 7} , ");
            Console.WriteLine(res);
        }
        //19. Generate even numbers between 1 and 30.
        static public void even1to30()
        {
            var res = Enumerable.Range(1,30).Where(x=>x%2==0);
            foreach(var x in res)
            {
                Console.WriteLine(x);
            }
        }
    }
}
