using System;
using System.Collections.Generic;
using System.Text;

namespace orderSystem
{
    public class CartItem
    {
        public string Name { get; set; }   // 商品名稱
        public int Price { get; set; }     // 單價
        public int Qty { get; set; }       // 數量

        public int Total
        {
            get { return Price * Qty; }
        }
    }
}
