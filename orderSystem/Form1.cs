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
            UpdateTotal();
            dataGridView1.Refresh();  //新增或刪除BingingList會自動更新，但內容改變exist.Qty += qty; BindingList不管
        }


        private void UpdateTotal()
        {
            int total = 0;

            foreach (var item in cart)
            {
                total += item.Price * item.Qty;
            }

            lblTotal.Text = $"總金額：{total} 元";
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







        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            int index = dataGridView1.CurrentRow.Index;

            if (MessageBox.Show("確定刪除?", "警告",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                cart.RemoveAt(index);
                UpdateTotal();
            }
        }

        /*推薦寫法(現在寫法:排序/篩選/欄位重排 index 會不準)

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            var item = (CartItem)dataGridView1.CurrentRow.DataBoundItem;

            if (MessageBox.Show("確定刪除?", "警告",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                cart.Remove(item);
                UpdateTotal();
            }
        }
        */


        private void dataGridView1_CellDoubleClick_1(object sender, DataGridViewCellEventArgs e)
        {
            int index = e.RowIndex;
            if (e.RowIndex < 0) return;


            CartItem item = cart[index];
            string input = Microsoft.VisualBasic.Interaction.InputBox(
                $"請輸入 {item.Name} 新數量",
                "修改數量",
                item.Qty.ToString()
            );

            if (int.TryParse(input, out int newQty))
            {
                if (newQty <= 0)
                {
                    MessageBox.Show("數量必須大於0");
                    return;
                }

                item.Qty = newQty;
                dataGridView1.Refresh();
                UpdateTotal();
            }
        }

        private void btnAdjust_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
                return;

            int index = dataGridView1.CurrentRow.Index;
            CartItem item = cart[index];

            string input = Microsoft.VisualBasic.Interaction.InputBox(
                $"請輸入 {item.Name} 新數量",
                "修改數量",
                item.Qty.ToString()
            );

            if (int.TryParse(input, out int newQty))
            {
                if (newQty <= 0)
                {
                    MessageBox.Show("數量必須大於0");
                    return;
                }

                item.Qty = newQty;
                dataGridView1.Refresh();
                UpdateTotal();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            cart.Clear();
            UpdateTotal();
        }
    }
}







