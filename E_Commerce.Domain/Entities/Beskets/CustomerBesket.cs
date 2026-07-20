using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Domain.Entities.Beskets
{
    public class CustomerBesket
    {
        public string Id { get; set; }
        public ICollection<BasketItem> Items { get; set; } = [];

    }
}
