using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;


namespace orderSystem
{
    public partial class Form1 : Form
    {

        List<MenuItem> menu = new List<MenuItem>();
        BindingList<CartItem> cart = new BindingList<CartItem>();

        public Form1()
        {
            InitializeComponent();
            dataGridView1.DataSource = cart;

        }

        private void btnMain_Click(object sender, EventArgs e)
        {
            ShowPage("Main");

        }

        private void btnDrink_Click(object sender, EventArgs e)
        {
            ShowPage("Drink");
        }

        private void btnDessert_Click(object sender, EventArgs e)
        {
            ShowPage("Dessert");
        }

        private void btnCart_Click(object sender, EventArgs e)
        {
            ShowPage("Cart");
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = cart;
            ShowPage("Main");
        }



        private void ShowPage(string page)
        {
            panelMain.Visible = false;
            panelDrink.Visible = false;
            panelDessert.Visible = false;
            panelCart.Visible = false;

            switch (page)
            {
                case "Main":
                    panelMain.Visible = true;
                    break;

                case "Drink":
                    panelDrink.Visible = true;
                    break;

                case "Dessert":
                    panelDessert.Visible = true;
                    break;

                case "Cart":
                    panelCart.Visible = true;
                    break;
            }
        }


        private void AddToCart(string name, int price, int qty)
        {
            if (qty <= 0)
            {
                MessageBox.Show("請先選擇數量！");
                return;
            }

            var exist = cart.FirstOrDefault(x => x.Name == name);

            if (exist != null)
            {
                exist.Qty += qty;
            }
            else
            {
                cart.Add(new CartItem
                {
                    Name = name,
                    Price = price,
                    Qty = qty
                });
            }

            MessageBox.Show("添加成功!", "提示");
            dataGridView1.Refresh();  //新增或刪除BingingList會自動更新，但內容改變exist.Qty += qty; BindingList不管
        }


        private void btnBeefBurger_Click(object sender, EventArgs e)
        {

            AddToCart("牛肉堡", 89, (int)numBeefQty.Value);

        }

        private void btnPorkBurger_Click(object sender, EventArgs e)
        {
            AddToCart("豬肉堡", 60, (int)numPorkQty.Value);
        }

        private void btnChickenBurger_Click(object sender, EventArgs e)
        {
            AddToCart("卡啦雞堡", 90, (int)numChickenQty.Value);
        }

        private void btnJuice_Click(object sender, EventArgs e)
        {
            AddToCart("果汁", 40, (int)numJuiceQty.Value);
        }

        private void btnSoda_Click(object sender, EventArgs e)
        {
            AddToCart("汽水", 30, (int)numSodaQty.Value);
        }

        private void btnIceCream_Click(object sender, EventArgs e)
        {
            AddToCart("冰淇淋", 50, (int)numIceCreamQty.Value);
        }

        private void btnDonut_Click(object sender, EventArgs e)
        {
            AddToCart("甜甜圈", 70, (int)numDonutQty.Value);
        }
    }
}




    


