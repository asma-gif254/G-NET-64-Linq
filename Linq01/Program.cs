using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Xml.Linq;
using LINQ.Models;
using Linq01.DataSources;
using Linq01.Models;
using static Linq01.DataSources.Source;

namespace Linq01
{
    internal class Program
    {
        public static dynamic Result;
        private static IEnumerable<object> Digits;

        static void Main(string[] args)
        {



            //var student = new List<Student>()
            //{
            //	new Student{ Name = "Alice", Grade = 85, Major = "Computer Science" },
            //	new Student{ Name = "Bob", Grade = 92, Major = "Mathematics" },
            //	new Student{ Name = "Charlie", Grade = 78, Major = "Physics" },
            //	new Student{ Name = "David", Grade = 88, Major = "Computer Science" },

            //};
            ////Query Syntax==>SQL
            ////must start with from
            ////must end with select or group by

            //var result= from s in student
            //			where s.Grade > 80 && s.Major == "Computer Science"	
            //			orderby s.Grade descending
            //			select new { s.Name, s.Grade };

            ////Method syntax ==> Fluent
            ////1- call as static method
            ////2- extention method 

            //result = student.Where(s=>s.Grade>=80&&s.Major== "Computer Science").OrderByDescending(s=>s.Grade).
            //	Select(s => new { s.Name, s.Grade });
            //result= Enumerable.Where(student, s => s.Grade >= 80 && s.Major == "Computer Science").OrderByDescending(s => s.Grade).
            //	Select(s => new { s.Name, s.Grade });

            //foreach (var item in result)
            //	Console.WriteLine(item);



            // Q1:: Get all products from the "Seafood" category.Print each product's name and price. 
            // Result = ProductList.Where(s => s.Category == "Seafood").Select(s => new { s.ProductName, s.UnitPrice });
            //foreach (var item in Result)
            //Console.WriteLine(item);


            // Q2:: Get a list of only the product names from ProductList.Print each name.

            //Result = ProductList.Select(s => new { s.ProductName });
            //foreach (var item in Result)
            //Console.WriteLine(item);



            // Q3:: Sort all products by UnitPrice (ascending). Print each product's name and price. 

            // Result = ProductList.OrderByDescending(s=>s.UnitPrice).Select(s => new { s.ProductName ,s.UnitPrice});
            //foreach (var item in Result)
            //    Console.WriteLine(item);



            // Q4::  Get all products where UnitPrice is between 10 and 30


            // var Result = ProductList
            //.Where(s => s.UnitPrice >= 10 && s.UnitPrice <= 30)
            //.Select(s => new { s.ProductName, s.UnitPrice })
            //.ToList();


            // Q5:: 
            //var result = ProductList
            // .Where(p => p.UnitsInStock > 0 && p.Category == "Condiments")
            // .Select(p => new { p.ProductName, p.UnitsInStock });

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}





            //Q6::
            //var result = ProductList
            //.Select(p => new
            // {
            //   Name = p.ProductName,
            //   Price = p.UnitPrice,
            //   StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            // });

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Name} - {item.Price} - {item.StockStatus}");
            //}



            // Q7
            //var result = ProductList
            //.Select((p, index) => $"{index + 1}. {p.ProductName}");

            //foreach (var item in result)
            //    Console.WriteLine(item);


            // Q8:

            //var result = ProductList
            // .OrderBy(p => p.Category)
            // .ThenByDescending(p => p.UnitPrice);

            //foreach (var p in result)
            //    Console.WriteLine($"{p.Category} - {p.ProductName} - {p.UnitPrice}");





            // Q9:
            //        var result = ProductList
            //.Where(p => p.Category == "Beverages")
            //.OrderByDescending(p => p.UnitsInStock)
            //.Select(p => new { p.ProductName, p.UnitsInStock });

            //        foreach (var item in result)
            //            Console.WriteLine($"{item.ProductName} - {item.UnitsInStock}");









            // Q10:


            //var result =
            //   from c in Customer
            // from o in Orders
            //  where c.CustomerID == o.CustomerID
            //   && o.OrderDate.Year >= 1997
            //select new
            //  {
            //  o.CustomerID,
            //   o.OrderDate
            // };

            //foreach (var item in result)
            //    Console.WriteLine($"{item.CustomerID} - {item.OrderDate:d}");






            // q11
            var result = ProductList
           .Select((p, i) => new { Position = i + 1, p.ProductName });

            foreach (var item in result)
                Console.WriteLine($"{item.Position}. {item.ProductName}");




            // Q12
            //    string[] Arr =
            //{
            //     "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry"
            //};

            //    var result = Arr
            //        .OrderBy(w => w.Length)
            //        .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

            //    foreach (var word in result)
            //        Console.WriteLine(word);


            // Q 13
            //var result = Digits
            // .Where(d => d.Length > 1 && d[1] == 'i')
            // .Reverse();

            //foreach (var digit in result)
            //    Console.WriteLine(digit);








        }
    }
}
