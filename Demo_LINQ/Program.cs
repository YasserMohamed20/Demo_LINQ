using Demo_LINQ.Data;
using System.Collections;
using System.Linq;
using System.Net.WebSockets;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using static Demo_LINQ.ListGenerator;


namespace Demo_LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region LINQ 
            #region Part1
            #region Linq Syntax [Fluent Syntax , Query Syntax ]
            //   List<int> Numbers = new List<int>() { 1,2,3,4,5,6,7,8,9,10 };
            //================ Fluent Syntax =====================
            // 1.1 Static Method
            //// var OddNumber= Enumerable.Where(Numbers,X=>X%2==1);
            ////foreach (int num in OddNumber)
            ////{
            ////    Console.WriteLine(num);
            ////}
            //1.2 Extension Method[Recommended]

            //List<int> OddNumber = Numbers.Where(X => X % 2 == 1).ToList();
            //foreach (var number in OddNumber)
            //{
            //    Console.WriteLine(number);
            //}

            //================== Query Syntax =========================
            // is like SQl Style 
            //--- is begin => From 
            //--- is End  => Select or Group By

            ////var oddNumber =from N in Numbers
            ////               where N%2==1
            ////               select N;
            ////foreach (int n in oddNumber)
            ////{
            ////    Console.WriteLine(n);
            ////}

            #endregion

            #region Execution ways 
            #region Deferred Execution <مؤجل exection>
            //List<int> Numbers= new List<int>() { 1, 2,3,4,5,7,8,9,10};
            //var OddNumber = Numbers.Where(N => N % 2 == 1);
            //Numbers.AddRange(new int[] {11,12,13,14,15 });
            //foreach (var n in OddNumber)
            //{
            //    Console.Write($"{n }  "); // 1  3  5  7  9  11  13  15
            //}
            #endregion
            #region Immediate Execution [Calling Immediate Execution By Using Any Elements From =>>  1- Ellements operators 2- Caasting Operators 3- Aggregate Operators]
            //List<int> Numbers = new List<int>() { 1, 2, 3, 4, 5, 7, 8, 9, 10 };
            //var OddNumber = Numbers.Where(N => N % 2 == 1).ToList();
            //Numbers.AddRange(new int[] { 11, 12, 13, 14, 15 });
            //foreach (var n in OddNumber)
            //{
            //    Console.Write($"{n}  "); // 1  3  5  7  9
            //}
            #endregion

            #endregion

            #region LINQ Categories

            #region Filteration(Restriction) operator -- where --
            /*
           Console.WriteLine(CustomersList[0]);
          Console.WriteLine(ProductsList[0]);
          */

            //----------------->>>> Filtration [Restrication] Operators - Where ------->>>>>>>>

            //=================  By Using Fluent Syntax ==========================

            //-1-Get Elements Out Of Stock
            //var Result = ProductsList.Where(p => p.UnitsInStock == 0).ToList();
            //foreach (var Unit in Result)
            //{
            //    Console.WriteLine(Unit);
            //}
            //2- Get Elements In Stock And In Category Of Meat / Poultry
            // var Result = ProductsList.Where(p => p.UnitsInStock>0 && p.Category== "Meat/Poultry").ToList();

            // Indexed Where 
            //// var Result = ProductsList.Where((P, I) => I < 10 && P.UnitsInStock > 0);
            ////foreach (var Unit in Result)
            //// {
            ////     Console.WriteLine(Unit);
            //// }

            #endregion

            #region Transformation [Projection] Operators [Select , Select Many]
            //============  Transformation [Projection] Operators [Select , Select Many] ======


            // [1] ---------- Select Product Name -------------
            // Fluent Syntax
            //var Result = ProductsList.Select(p => p.ProductName);
            //// Query Syntax
            //Result= from p in ProductsList
            //        select p.ProductName;

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}

            // [2] ----------- Select Customer Name --------------
            ////fluent Syntax
            //var Result = CustomersList.Select(C => C.CustomerName);

            //// Query Syntax
            //Result =from C in CustomersList
            //        select C.CustomerName;
            //// [3] ------------------ Select Customer Orders -------------
            // //fluent Syntax
            //// var Result = CustomersList.SelectMany(O => O.Orders);

            // // Query Syntax
            // Result = from c in CustomersList
            //          from o in c.Orders
            //          select o;
            // foreach (var item in Result)
            // {
            //     Console.WriteLine(item);
            // }

            // [4] -----------Select Product Id and Product Name ------------------------------
            //// // fluent Syntax
            ////// var Result = ProductsList.Select(p => new {p.ProductID, p.ProductName});

            //// // Query Syntax
            ////var  Result = from p in ProductsList
            ////          select new
            ////          {
            ////              p.ProductID,
            ////              p.ProductName

            ////          };

            //// foreach (var item in Result)
            //// {
            ////     Console.WriteLine(item);
            //// }
            // [5] -----------Select Product In Stock And Apply Discount 10 % On Its Price---------
            /*
            //Fluent Syntax
            var Result = ProductsList.Where(p => p.UnitsInStock > 0)
                .Select(p => new
                {
                   id= p.ProductID,
                   Name= p.ProductName,
                   OldPrice= p.UnitPrice,
                   NewPrice=p.UnitPrice-(p.UnitPrice*0.1m)
                });

            //Query Syntax
            Result = from p in ProductsList
                     where p.UnitsInStock > 0
                     select new
                     {
                         id = p.ProductID,
                         Name = p.ProductName,
                         OldPrice = p.UnitPrice,
                         NewPrice = p.UnitPrice - (p.UnitPrice * 0.1m)

                     };
            foreach (var item in Result)
            {
                Console.WriteLine(item);
            }

            */

            #endregion

            #region Ordering Operators [Ascending , Descending , Reverse , ThenBy , ThenByDescending]

            #region Get Products Ordered By Price Asc

            ////Fluent Syntax
            //var Result = ProductsList.OrderBy(p => p.UnitPrice);
            ////Query Syntax
            //Result = from p in ProductsList
            //         orderby p.UnitPrice
            //         select p;

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Get Products Ordered By Price Desc
            //////Fluent Syntax
            //var Result = ProductsList.OrderByDescending(p => p.UnitPrice);
            //////Query Syntax
            // Result = from p in ProductsList
            //         orderby p.UnitPrice descending
            //         select p;

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region  Get Products Ordered By Price Asc and Number Of Items In Stock

            //var Result = ProductsList.OrderBy(p => p.UnitPrice).Count(p => p.UnitsInStock > 0);

            //Console.WriteLine(Result);


            #endregion

            #region Get Products Ordered By Price Asc , Order by Name Desc And Reverse Order
            //var Result = ProductsList.OrderBy(p => p.UnitPrice)
            //    .ThenBy(p => p.ProductName).Reverse();
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion



            #endregion

            #region Elements Operator - Immediate Execution [Valid Only With Fluent Syntax]
            /*
             * [ First , Last , LastOrDefault , FirstOrDefault , ElementAt , ElementAtOrDefault , Single , SingleOrDefault ]
             */
            // ==> First ====
            //var Result=ProductsList.First(p=>p.UnitPrice<1); // throw Exception
            //Result = ProductsList.First(); // Return first element

            //===> FirstOrDefault ===
            //var Result = ProductsList.FirstOrDefault(); // if sequence empty (throw exception)
            //Result = ProductsList.FirstOrDefault(p => p.UnitPrice < 1);// return null (Not Found)

            //====> Last <<<===========
            //var Result = ProductsList.Last();// return last element and if sequence is empty throw exception
            // ======>>>>> LastOrDefault <<<===========
            //Result=ProductsList.LastOrDefault();// return last element and if sequence is empty return null (Not Found)
            //====>>>>>>>>>>>>>>>>>> ElementAt , ElementAtOrDefault <<<<<<<<<<<<<
            //// var Result = ProductsList.ElementAt(0212); // throw exception if indext not match any element
            //var Result = ProductsList.ElementAtOrDefault(2232); // return null(Not Found) if indext not match any element
            //===>>>>>>>>>>>>>>> Single , SingleOrDefault <<<<<<<<<<<<<<<
            //var Result = ProductsList.Single();
            //Result = ProductsList.SingleOrDefault();
            //Console.WriteLine(Result?.ProductName??"Not Found");



            #endregion

            #region Aggregate Operators  - Immediate Execution [Count , Sum , Min , Max , Average,Aggregate]

            //var Result =ProductsList.Count();
            //Console.WriteLine(Result);//77

            //var Result = ProductsList.Sum(p=>p.UnitPrice);
            //Console.WriteLine(Result);// 2222.7100

            //var Result = ProductsList.Min(p=>p.UnitPrice);
            //Console.WriteLine(Result); // 2.5000

            //var Result = ProductsList.Max(p => p.UnitPrice);
            //Console.WriteLine(Result); // 263.5000

            //var Result = ProductsList.Average(p => p.UnitPrice);
            //Console.WriteLine(Result); //  28.866363636363636363636363636

            //======>> Aggregate <<======
            //string[] Names = { "Yasser", "Maryam", "Ali", "Shaimaa" };
            //Names.Aggregate((str01, str02) => $"{str01} {str02}");
            //foreach (string name in Names)
            //{
            //    Console.Write(name); // YasserMaryamAliShaimaa
            //}



            #endregion

            #endregion

            #endregion

            #region Part2

            #region Casting [Conversion] Operators - Immediate Execution

            //[1] ToList()
            //List<Product> Result = ProductsList.Where(p => p.UnitsInStock == 0).ToList();
            //[2] ToArray()
            //Product[] Result=ProductsList.Where(p=>p.UnitsInStock==0).ToArray();
            //[3] ToDictionary(,)
            //Dictionary<long, Product> Result = ProductsList.Where(p => p.UnitsInStock == 0).ToDictionary(p => p.ProductID);
            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"key= {item.Key}  value={item.Value} ");
            //}
            //[4] ToHashSet()
            //HashSet<Product> Result=ProductsList.Where(p=>p.UnitsInStock==0).ToHashSet();
            //foreach (var p in Result)
            //{
            //    Console.WriteLine(p);
            //}
            //[5] OfType()

            //ArrayList arrayList = new ArrayList() 
            //{
            //    "Maryam",
            //    "Yasser",
            //    "Mohamed",
            //    1,2,3
            //};
            //var Result=arrayList.OfType<int>(); // Type is change will be is (double , string , int , float, decimal)
            //foreach(var R in Result )
            //{
            //    Console.WriteLine(R);
            //}





            #endregion

            #region Generation Operators - Deferred Execution

            //[1] Range 
            //var Result = Enumerable.Range(0, 100).ToList();

            //[2] Repeat 
            // var Result = Enumerable.Repeat(22, 10).ToList();
            //[3] Empty 
            //var Result = Enumerable.Empty<Product>();

            //foreach (var item in Result)
            //{
            //    Console.Write($"{item} ");
            //}
            #endregion

            #region  Set Operators [Union Family] - Deferred Execution[Union ,Concat [UnionAll] ,Intersect ,Except,Distinct ]
            var List01 = Enumerable.Range(0, 100); //0 :99
            var List02 = Enumerable.Range(50, 100); //50:149
            #region Union
            //Console.WriteLine("/n============================== >> List01 << =================================");
            //foreach (var item in List01)
            //    Console.Write($"{item} ");
            //Console.WriteLine();
            //Console.WriteLine("/n============================== >> List02 << =================================");
            //foreach (var item in List02)
            //    Console.Write($"{item} ");
            //var Result = List01.Union(List02);
            //Console.WriteLine();
            //Console.WriteLine("/n============================== >> Union << =================================");
            //foreach (var item in Result)
            //    Console.Write($"{item} ");
            #endregion

            #region Concat [UnionAll]

            //Console.WriteLine("/n============================== >> List01 << =================================");
            //foreach (var item in List01)
            //    Console.Write($"{item} ");
            //Console.WriteLine();
            //Console.WriteLine("/n============================== >> List02 << =================================");
            //foreach (var item in List02)
            //    Console.Write($"{item} ");
            //var Result = List01.Concat(List02);
            //Console.WriteLine();
            //Console.WriteLine("/n============================== >> Concat [UnionAll] << =================================");
            //foreach (var item in Result)
            //    Console.Write($"{item} ");

            #endregion

            #region  Intersect
            //Console.WriteLine("/n============================== >> List01 << =================================");
            //foreach (var item in List01)
            //    Console.Write($"{item} ");
            //Console.WriteLine();
            //Console.WriteLine("/n============================== >> List02 << =================================");
            //foreach (var item in List02)
            //    Console.Write($"{item} ");
            //var Result = List01.Intersect(List02);
            //Console.WriteLine();
            //Console.WriteLine("/n============================== >> Intersect << =================================");
            //foreach (var item in Result)
            //    Console.Write($"{item} ");
            #endregion

            #region Except
            //Console.WriteLine("/n============================== >> List01 << =================================");
            //foreach (var item in List01)
            //    Console.Write($"{item} ");
            //Console.WriteLine();
            //Console.WriteLine("/n============================== >> List02 << =================================");
            //foreach (var item in List02)
            //    Console.Write($"{item} ");
            //var Result = List01.Except(List02);
            //Console.WriteLine();
            //Console.WriteLine("/n============================== >> Except << =================================");
            //foreach (var item in Result)
            //    Console.Write($"{item} ");
            #endregion

            #region  Distinct
            //Console.WriteLine("/n============================== >> List01 << =================================");
            //foreach (var item in List01)
            //    Console.Write($"{item} ");
            //Console.WriteLine();
            //Console.WriteLine("/n============================== >> List02 << =================================");
            //foreach (var item in List02)
            //    Console.Write($"{item} ");
            //var Result = List01.Union(List02).Distinct();
            //Console.WriteLine();
            //Console.WriteLine("/n============================== >> Distinct << =================================");
            //foreach (var item in Result)
            //    Console.Write($"{item} ");

            #endregion



            #endregion


            #region Quantifier Operator - Return boolean
            #region Any 
            //var Result = ProductsList.Any(); // ProductsList Contain Elements if yes return True or no return false
            //Result=ProductsList.Any(p=>p.UnitsInStock <0); // Result = False 
            //Console.WriteLine(Result);
            #endregion
            #region All 
            //var Result = ProductsList.All(p=>p.UnitsInStock==0); // if all element in sequence match condition return true
            //Console.WriteLine(Result); // false
            #endregion
            #region SequenceEqual 
            //var Result=List01.SequenceEqual(List02);// Check if sequence in List01 =  sequence in List02
            //Console.WriteLine(Result);//False
            #endregion
            #endregion

            #region Zipping Operator - ZIP <Comperation More than Sequence in one Sequence  >
            //int[] Numbers = {1,2,3,4,5 };
            //string[] Names = { "Yasser", "Maryam", "Mohamed", "Ali", "Shaimaa",};
            //char[] Degree = { 'A', 'B', 'C', 'D', };
            //var Result=Names.Zip(Numbers, Degree);
            ////>>> Result <<<
            ////  (Yasser, 1, A)
            ////  (Maryam, 2, B)
            ////  (Mohamed, 3, C)
            ////  (Ali, 4, D)
            ////  (Shaimaa, 5, E)
            //foreach (var R in Result)
            //    Console.WriteLine(R);  



            #endregion

            #region Grouping Operators
            #region Get Products Grouped by Category
            //// Fluent Syntax
            //var Result = ProductsList.GroupBy(p => p.Category);

            //// Query Syntax
            //Result = from p in ProductsList
            //         group p by p.Category;
            //foreach (var product in Result)
            //{
            //    Console.WriteLine($"Count Of Product in Category = {product.Count()}");
            //    Console.WriteLine($"Catergories Name = {product.Key}");
            //    foreach (var item in product)
            //    {
            //        Console.WriteLine($"                          {item.ProductName}");
            //    }
            //}
            #endregion
            #region Get Products in Stock Grouped by Category
            //// Fluent Syntax
            //var Result = ProductsList.Where(p => p.UnitsInStock > 0)
            //                        .GroupBy(p => p.Category);


            //// Query Syntax

            //Result = from p in ProductsList
            //         where p.UnitsInStock > 0
            //         group p by p.Category
            //         into Category
            //         select Category;


            //foreach (var product in Result)
            //{
            //    Console.WriteLine($"Catergories Name = {product.Key}");
            //    foreach (var item in product)
            //    {
            //        Console.WriteLine($"                          {item.ProductName}");
            //    }
            //}
            #endregion
            #region  Get Products in Stock Grouped by Category That Contains More Than 10 Product
            //// fluent Syntax 
            //var Result = ProductsList.Where(p => p.UnitsInStock > 0)
            //                        .GroupBy(p => p.Category)
            //                        .Where(c => c.Count() > 10);
            //// Query Stntax

            //Result = from p in ProductsList
            //         where p.UnitsInStock > 0
            //         group p by p.Category
            //       into c
            //         where c.Count() > 10
            //         select c;
            //foreach (var product in Result)
            //{
            //    Console.WriteLine($"Count Of Product in Category = {product.Count()}");
            //    Console.WriteLine($"Catergories Name = {product.Key}");
            //    foreach (var item in product)
            //    {
            //        Console.WriteLine($"                          {item.ProductName}");
            //    }
            //}




            #endregion
            #region Get Category Name of Products in Stock That Contains More Than 10 Product and Number of Product In Each Category
            //// fluent Syntax 
            //var Result = ProductsList.Where(p => p.UnitsInStock > 0)
            //                        .GroupBy(p => p.Category)
            //                        .Where(c => c.Count() > 10);
            //// Query Stntax

            //Result = from p in ProductsList
            //         where p.UnitsInStock > 0
            //         group p by p.Category
            //       into c
            //         where c.Count() > 10
            //         select c;
            //foreach (var product in Result)
            //{
            //    Console.WriteLine($"Count Of Product in Category = {product.Count()}");
            //    Console.WriteLine($"Catergories Name = {product.Key}");
            //    foreach (var item in product)
            //    {
            //        Console.WriteLine($"                          {item.ProductName}");
            //    }
            //}
            #endregion


            #endregion

            #region Partitioning Operators ==> is Important in pagenation

            #region Take 
            //var Result = ProductsList.Take(10);
            //Result= ProductsList.Where(p=>p.UnitsInStock==0).Take(5);


            #endregion
            #region Skip 
            //var Result = ProductsList.Skip(10);
            //Result = ProductsList.Where(p => p.UnitsInStock == 0).Skip(2);

            #endregion
            #region TakeLast 
            //var Result = ProductsList.TakeLast(10);
            //Result = ProductsList.Where(p=>p.UnitPrice>22).TakeLast(10);


            #endregion
            #region SkipLast 
            //  var Result = ProductsList.SkipLast(10);
            #endregion
            #region TakeWhile 
            //int[] Number = { 1, 3,5,2, 5, 3, 6, 7, 8, 3 };
            //var Result=Number.TakeWhile(p => p %2== 1);
            #endregion
            #region SkipWhile 
            //int[] Number = { 1, 3, 5, 2, 5, 3, 6, 7, 8, 3 };
            //var Result = Number.SkipWhile(p => p % 2 == 1);

            #endregion
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Let and Into [Valid With Query Syntax Only]
            //// let
            //List<string> Names = new List<string>() { "Yasser", "Mohamed", "Ali", "Maraym", };
            ////var Result=from n in Names
            ////             let Noviello=Regex.Replace(n,"[AEIOUaeiou]",string.Empty) // Continue query
            ////             where(n.Length>3)
            ////             select Noviello;
            //// into
            //var Result = from n in Names
            //             select Regex.Replace(n, "[AEIOUaeiou]", string.Empty)
            //             into Noviello // Restart query
            //             where Noviello.Length > 3
            //             select Noviello;

            //foreach (var n in Result)
            //    Console.WriteLine(n);
            #endregion

            #endregion

            #endregion



        }
    }
}
