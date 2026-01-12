using System;
using System.Collections.Generic;
using System.Linq;
using Task1.DoNotChange;

namespace Task1
{
    public static class LinqTask
    {
        public static IEnumerable<Customer> Linq1(IEnumerable<Customer> customers, decimal limit)
        {
            return customers.Where(c => c.Orders.Sum(o => o.Total) > limit);
        }

        public static IEnumerable<(Customer customer, IEnumerable<Supplier> suppliers)> Linq2(
            IEnumerable<Customer> customers,
            IEnumerable<Supplier> suppliers
        )
        {

            return customers.Select(c => (c, suppliers.Where(s => s.City == c.City && s.Country == c.Country)));

        }

        public static IEnumerable<(Customer customer, IEnumerable<Supplier> suppliers)> Linq2UsingGroup(
            IEnumerable<Customer> customers,
            IEnumerable<Supplier> suppliers
        )
        {

            return customers.GroupJoin(
                suppliers, 
                (c) => new { c.City, c.Country }, 
                (s) => new { s.City, s.Country}, 
                (c, s) => (c, s)
             );

        }

        public static IEnumerable<Customer> Linq3(IEnumerable<Customer> customers, decimal limit)
        {
            return customers.Where(c => c.Orders.Length != 0 && c.Orders.Where(o => o.Total > limit).Count() != 0);
        }

        public static IEnumerable<(Customer customer, DateTime dateOfEntry)> Linq4(
            IEnumerable<Customer> customers
        )
        {
            return customers.Where(c => c.Orders.Length != 0).Select(c => (c, c.Orders.Min(o => o.OrderDate)));
        }

        public static IEnumerable<(Customer customer, DateTime dateOfEntry)> Linq5(
            IEnumerable<Customer> customers
        )
        {
            return customers
                .Where(c => c.Orders.Length != 0)
                .Select(c => new
                {
                    Customer = c,
                    FirstDate = c.Orders.Min(o => o.OrderDate),
                    Turnover = c.Orders.Sum(o => o.Total)
                })
                .OrderBy(x => x.FirstDate)
                .ThenByDescending(x => x.Turnover)
                .Select(x => (x.Customer, x.FirstDate));
        }

        public static IEnumerable<Customer> Linq6(IEnumerable<Customer> customers)
        {
            var result = customers
                .Where(c => 
                    c.PostalCode.Any(ch => !char.IsDigit(ch)) || 
                    string.IsNullOrEmpty(c.Region) || 
                    !c.Phone.Contains('(')
                );

            return result;
        }

        public static IEnumerable<Linq7CategoryGroup> Linq7(IEnumerable<Product> products)
        {
            /* example of Linq7result

             category - Beverages
	            UnitsInStock - 39
		            price - 18.0000
		            price - 19.0000
	            UnitsInStock - 17
		            price - 18.0000
		            price - 19.0000
             */

            return products
                .GroupBy(p => p.Category)
                .Select(categoryGroup => new Linq7CategoryGroup
                {
                    Category = categoryGroup.Key,
                    UnitsInStockGroup = categoryGroup
                        .GroupBy(p => p.UnitsInStock)
                        .Select(unitsGroup => new Linq7UnitsInStockGroup
                        {
                            UnitsInStock = unitsGroup.Key,
                            Prices = unitsGroup.Select(p => p.UnitPrice),
                        })
                });
        }

        public static IEnumerable<(decimal category, IEnumerable<Product> products)> Linq8(
            IEnumerable<Product> products,
            decimal cheap,
            decimal middle,
            decimal expensive
        )
        {

            return products
                .GroupBy(p =>
                {
                    if (p.UnitPrice <= cheap) return cheap;
                    if (p.UnitPrice <= middle) return middle;
                    return expensive;
                })
                .Select(group => (group.Key, group.AsEnumerable()));

            //return products
            //    .Select(p =>
            //    {
            //        var category = cheap;

            //        if (p.UnitPrice > cheap && p.UnitPrice <= middle)
            //        {
            //            category = middle;
            //        }
            //        else if (p.UnitPrice > cheap)
            //        {
            //            category = expensive;
            //        }

            //        return (category, p);
            //    })
            //    .GroupBy(x => x.Item1)
            //    .Select(itemGroup => (itemGroup.Key, itemGroup.Select(x => x.Item2)));
        }

        public static IEnumerable<(string city, int averageIncome, int averageIntensity)> Linq9(
            IEnumerable<Customer> customers
        )
        {
            return customers
                .GroupBy(c => c.City)
                .Select(cityGroup => (
                    cityGroup.Key,
                    (int)Math.Round(cityGroup.Average(c => c.Orders.Sum(o => o.Total))),
                    (int)Math.Round(cityGroup.Average(c => c.Orders.Length))
                ));
        }

        public static string Linq10(IEnumerable<Supplier> suppliers)
        {
            return suppliers
                .Select(s => s.Country)
                .Distinct()
                .OrderBy(x => x.Length)
                .ThenBy(x => x)
                .Aggregate((total, next) => total + next);
        }
    }
}