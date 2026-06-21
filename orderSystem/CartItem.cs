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

        public enum TableType
        {
            Table1,
            Table2,
            Table3,
            Table4,
            Table5,
            TakeOut
        }


    }
}
