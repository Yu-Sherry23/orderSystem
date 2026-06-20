namespace orderSystem
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panelLeft = new Panel();
            btnCart = new Button();
            btnDessert = new Button();
            btnDrink = new Button();
            btnMain = new Button();
            lblTable = new Label();
            lblCurrentTableTitle = new Label();
            cmbTable = new ComboBox();
            lblTableTitle = new Label();
            panelRight = new Panel();
            panelDessert = new Panel();
            numDonutQty = new NumericUpDown();
            numIceCreamQty = new NumericUpDown();
            btnDonut = new Button();
            btnIceCream = new Button();
            panelDrink = new Panel();
            numSodaQty = new NumericUpDown();
            numJuiceQty = new NumericUpDown();
            btnSoda = new Button();
            btnJuice = new Button();
            panelMain = new Panel();
            numChickenQty = new NumericUpDown();
            numPorkQty = new NumericUpDown();
            numBeefQty = new NumericUpDown();
            btnChickenBurger = new Button();
            btnPorkBurger = new Button();
            btnBeefBurger = new Button();
            panelCart = new Panel();
            panel1 = new Panel();
            lblTotal = new Label();
            btnClear = new Button();
            btnDelete = new Button();
            btnCheck = new Button();
            btnAdjust = new Button();
            dataGridView1 = new DataGridView();
            nameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            priceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            qtyDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            totalDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            cartItemBindingSource = new BindingSource(components);
            panelLeft.SuspendLayout();
            panelRight.SuspendLayout();
            panelDessert.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDonutQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numIceCreamQty).BeginInit();
            panelDrink.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSodaQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numJuiceQty).BeginInit();
            panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numChickenQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPorkQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numBeefQty).BeginInit();
            panelCart.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cartItemBindingSource).BeginInit();
            SuspendLayout();
            // 
            // panelLeft
            // 
            panelLeft.Controls.Add(btnCart);
            panelLeft.Controls.Add(btnDessert);
            panelLeft.Controls.Add(btnDrink);
            panelLeft.Controls.Add(btnMain);
            panelLeft.Controls.Add(lblTable);
            panelLeft.Controls.Add(lblCurrentTableTitle);
            panelLeft.Controls.Add(cmbTable);
            panelLeft.Controls.Add(lblTableTitle);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Location = new Point(0, 0);
            panelLeft.Margin = new Padding(4);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(386, 837);
            panelLeft.TabIndex = 0;
            // 
            // btnCart
            // 
            btnCart.Location = new Point(64, 570);
            btnCart.Margin = new Padding(4);
            btnCart.Name = "btnCart";
            btnCart.Size = new Size(239, 82);
            btnCart.TabIndex = 8;
            btnCart.Text = "購物車";
            btnCart.UseVisualStyleBackColor = true;
            btnCart.Click += btnCart_Click;
            // 
            // btnDessert
            // 
            btnDessert.Location = new Point(64, 452);
            btnDessert.Margin = new Padding(4);
            btnDessert.Name = "btnDessert";
            btnDessert.Size = new Size(239, 82);
            btnDessert.TabIndex = 7;
            btnDessert.Text = "甜點";
            btnDessert.UseVisualStyleBackColor = true;
            btnDessert.Click += btnDessert_Click;
            // 
            // btnDrink
            // 
            btnDrink.Location = new Point(64, 339);
            btnDrink.Margin = new Padding(4);
            btnDrink.Name = "btnDrink";
            btnDrink.Size = new Size(239, 82);
            btnDrink.TabIndex = 6;
            btnDrink.Text = "飲料";
            btnDrink.UseVisualStyleBackColor = true;
            btnDrink.Click += btnDrink_Click;
            // 
            // btnMain
            // 
            btnMain.Location = new Point(64, 210);
            btnMain.Margin = new Padding(4);
            btnMain.Name = "btnMain";
            btnMain.Size = new Size(239, 82);
            btnMain.TabIndex = 5;
            btnMain.Text = "主餐";
            btnMain.UseVisualStyleBackColor = true;
            btnMain.Click += btnMain_Click;
            // 
            // lblTable
            // 
            lblTable.AutoSize = true;
            lblTable.Location = new Point(37, 156);
            lblTable.Margin = new Padding(4, 0, 4, 0);
            lblTable.Name = "lblTable";
            lblTable.Size = new Size(69, 19);
            lblTable.TabIndex = 3;
            lblTable.Text = "尚未選擇";
            // 
            // lblCurrentTableTitle
            // 
            lblCurrentTableTitle.AutoSize = true;
            lblCurrentTableTitle.Location = new Point(35, 119);
            lblCurrentTableTitle.Margin = new Padding(4, 0, 4, 0);
            lblCurrentTableTitle.Name = "lblCurrentTableTitle";
            lblCurrentTableTitle.Size = new Size(69, 19);
            lblCurrentTableTitle.TabIndex = 2;
            lblCurrentTableTitle.Text = "目前桌號";
            // 
            // cmbTable
            // 
            cmbTable.FormattingEnabled = true;
            cmbTable.Location = new Point(37, 66);
            cmbTable.Margin = new Padding(4);
            cmbTable.Name = "cmbTable";
            cmbTable.Size = new Size(154, 27);
            cmbTable.TabIndex = 1;
            // 
            // lblTableTitle
            // 
            lblTableTitle.AutoSize = true;
            lblTableTitle.Location = new Point(37, 27);
            lblTableTitle.Margin = new Padding(4, 0, 4, 0);
            lblTableTitle.Name = "lblTableTitle";
            lblTableTitle.Size = new Size(39, 19);
            lblTableTitle.TabIndex = 0;
            lblTableTitle.Text = "桌號";
            // 
            // panelRight
            // 
            panelRight.Controls.Add(panelDessert);
            panelRight.Controls.Add(panelDrink);
            panelRight.Controls.Add(panelMain);
            panelRight.Controls.Add(panelCart);
            panelRight.Dock = DockStyle.Fill;
            panelRight.Location = new Point(386, 0);
            panelRight.Margin = new Padding(4);
            panelRight.Name = "panelRight";
            panelRight.Size = new Size(879, 837);
            panelRight.TabIndex = 1;
            // 
            // panelDessert
            // 
            panelDessert.Controls.Add(numDonutQty);
            panelDessert.Controls.Add(numIceCreamQty);
            panelDessert.Controls.Add(btnDonut);
            panelDessert.Controls.Add(btnIceCream);
            panelDessert.Location = new Point(21, 429);
            panelDessert.Margin = new Padding(4);
            panelDessert.Name = "panelDessert";
            panelDessert.Size = new Size(318, 299);
            panelDessert.TabIndex = 2;
            // 
            // numDonutQty
            // 
            numDonutQty.Location = new Point(183, 153);
            numDonutQty.Name = "numDonutQty";
            numDonutQty.Size = new Size(102, 27);
            numDonutQty.TabIndex = 10;
            // 
            // numIceCreamQty
            // 
            numIceCreamQty.Location = new Point(183, 53);
            numIceCreamQty.Name = "numIceCreamQty";
            numIceCreamQty.Size = new Size(102, 27);
            numIceCreamQty.TabIndex = 9;
            // 
            // btnDonut
            // 
            btnDonut.Location = new Point(183, 187);
            btnDonut.Margin = new Padding(4);
            btnDonut.Name = "btnDonut";
            btnDonut.Size = new Size(105, 41);
            btnDonut.TabIndex = 4;
            btnDonut.Text = "加入甜甜圈";
            btnDonut.UseVisualStyleBackColor = true;
            btnDonut.Click += btnDonut_Click;
            // 
            // btnIceCream
            // 
            btnIceCream.Location = new Point(183, 87);
            btnIceCream.Margin = new Padding(4);
            btnIceCream.Name = "btnIceCream";
            btnIceCream.Size = new Size(105, 41);
            btnIceCream.TabIndex = 3;
            btnIceCream.Text = "加入冰淇淋";
            btnIceCream.UseVisualStyleBackColor = true;
            btnIceCream.Click += btnIceCream_Click;
            // 
            // panelDrink
            // 
            panelDrink.Controls.Add(numSodaQty);
            panelDrink.Controls.Add(numJuiceQty);
            panelDrink.Controls.Add(btnSoda);
            panelDrink.Controls.Add(btnJuice);
            panelDrink.Location = new Point(408, 66);
            panelDrink.Margin = new Padding(4);
            panelDrink.Name = "panelDrink";
            panelDrink.Size = new Size(384, 210);
            panelDrink.TabIndex = 1;
            // 
            // numSodaQty
            // 
            numSodaQty.Location = new Point(247, 110);
            numSodaQty.Name = "numSodaQty";
            numSodaQty.Size = new Size(102, 27);
            numSodaQty.TabIndex = 8;
            // 
            // numJuiceQty
            // 
            numJuiceQty.Location = new Point(247, 19);
            numJuiceQty.Name = "numJuiceQty";
            numJuiceQty.Size = new Size(102, 27);
            numJuiceQty.TabIndex = 7;
            // 
            // btnSoda
            // 
            btnSoda.Location = new Point(247, 144);
            btnSoda.Margin = new Padding(4);
            btnSoda.Name = "btnSoda";
            btnSoda.Size = new Size(105, 41);
            btnSoda.TabIndex = 2;
            btnSoda.Text = "加入汽水";
            btnSoda.UseVisualStyleBackColor = true;
            btnSoda.Click += btnSoda_Click;
            // 
            // btnJuice
            // 
            btnJuice.Location = new Point(247, 53);
            btnJuice.Margin = new Padding(4);
            btnJuice.Name = "btnJuice";
            btnJuice.Size = new Size(105, 41);
            btnJuice.TabIndex = 1;
            btnJuice.Text = "加入果汁";
            btnJuice.UseVisualStyleBackColor = true;
            btnJuice.Click += btnJuice_Click;
            // 
            // panelMain
            // 
            panelMain.Controls.Add(numChickenQty);
            panelMain.Controls.Add(numPorkQty);
            panelMain.Controls.Add(numBeefQty);
            panelMain.Controls.Add(btnChickenBurger);
            panelMain.Controls.Add(btnPorkBurger);
            panelMain.Controls.Add(btnBeefBurger);
            panelMain.Location = new Point(51, 49);
            panelMain.Margin = new Padding(4);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(323, 309);
            panelMain.TabIndex = 0;
            // 
            // numChickenQty
            // 
            numChickenQty.Location = new Point(191, 191);
            numChickenQty.Name = "numChickenQty";
            numChickenQty.Size = new Size(102, 27);
            numChickenQty.TabIndex = 6;
            // 
            // numPorkQty
            // 
            numPorkQty.Location = new Point(191, 104);
            numPorkQty.Name = "numPorkQty";
            numPorkQty.Size = new Size(102, 27);
            numPorkQty.TabIndex = 5;
            // 
            // numBeefQty
            // 
            numBeefQty.Location = new Point(188, 16);
            numBeefQty.Margin = new Padding(4);
            numBeefQty.Name = "numBeefQty";
            numBeefQty.Size = new Size(103, 27);
            numBeefQty.TabIndex = 4;
            numBeefQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnChickenBurger
            // 
            btnChickenBurger.Location = new Point(188, 222);
            btnChickenBurger.Margin = new Padding(4);
            btnChickenBurger.Name = "btnChickenBurger";
            btnChickenBurger.Size = new Size(121, 41);
            btnChickenBurger.TabIndex = 3;
            btnChickenBurger.Text = "加入卡啦雞堡";
            btnChickenBurger.UseVisualStyleBackColor = true;
            btnChickenBurger.Click += btnChickenBurger_Click;
            // 
            // btnPorkBurger
            // 
            btnPorkBurger.Location = new Point(188, 137);
            btnPorkBurger.Margin = new Padding(4);
            btnPorkBurger.Name = "btnPorkBurger";
            btnPorkBurger.Size = new Size(105, 41);
            btnPorkBurger.TabIndex = 2;
            btnPorkBurger.Text = "加入豬肉堡";
            btnPorkBurger.UseVisualStyleBackColor = true;
            btnPorkBurger.Click += btnPorkBurger_Click;
            // 
            // btnBeefBurger
            // 
            btnBeefBurger.Location = new Point(188, 48);
            btnBeefBurger.Margin = new Padding(4);
            btnBeefBurger.Name = "btnBeefBurger";
            btnBeefBurger.Size = new Size(105, 41);
            btnBeefBurger.TabIndex = 0;
            btnBeefBurger.Text = "加入牛肉堡";
            btnBeefBurger.UseVisualStyleBackColor = true;
            btnBeefBurger.Click += btnBeefBurger_Click;
            // 
            // panelCart
            // 
            panelCart.Controls.Add(panel1);
            panelCart.Controls.Add(dataGridView1);
            panelCart.Location = new Point(346, 399);
            panelCart.Margin = new Padding(4);
            panelCart.Name = "panelCart";
            panelCart.Size = new Size(518, 434);
            panelCart.TabIndex = 3;
            // 
            // panel1
            // 
            panel1.Controls.Add(lblTotal);
            panel1.Controls.Add(btnClear);
            panel1.Controls.Add(btnDelete);
            panel1.Controls.Add(btnCheck);
            panel1.Controls.Add(btnAdjust);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 359);
            panel1.Margin = new Padding(4);
            panel1.Name = "panel1";
            panel1.Size = new Size(518, 75);
            panel1.TabIndex = 1;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.BackColor = Color.FromArgb(255, 192, 192);
            lblTotal.Font = new Font("微軟正黑體", 12F, FontStyle.Bold, GraphicsUnit.Point, 136);
            lblTotal.Location = new Point(247, 32);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(99, 25);
            lblTotal.TabIndex = 4;
            lblTotal.Text = "總金額 : 0";
            // 
            // btnClear
            // 
            btnClear.Location = new Point(172, 29);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(65, 33);
            btnClear.TabIndex = 3;
            btnClear.Text = "清空";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(101, 28);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(65, 33);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "刪除";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnCheck
            // 
            btnCheck.Location = new Point(427, 25);
            btnCheck.Margin = new Padding(4);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(73, 37);
            btnCheck.TabIndex = 1;
            btnCheck.Text = "結帳";
            btnCheck.UseVisualStyleBackColor = true;
            // 
            // btnAdjust
            // 
            btnAdjust.Location = new Point(23, 28);
            btnAdjust.Margin = new Padding(4);
            btnAdjust.Name = "btnAdjust";
            btnAdjust.Size = new Size(71, 34);
            btnAdjust.TabIndex = 0;
            btnAdjust.Text = "修改";
            btnAdjust.UseVisualStyleBackColor = true;
            btnAdjust.Click += btnAdjust_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { nameDataGridViewTextBoxColumn, priceDataGridViewTextBoxColumn, qtyDataGridViewTextBoxColumn, totalDataGridViewTextBoxColumn });
            dataGridView1.DataSource = cartItemBindingSource;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Margin = new Padding(4);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(518, 434);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellDoubleClick += dataGridView1_CellDoubleClick_1;
            // 
            // nameDataGridViewTextBoxColumn
            // 
            nameDataGridViewTextBoxColumn.DataPropertyName = "Name";
            nameDataGridViewTextBoxColumn.HeaderText = "Name";
            nameDataGridViewTextBoxColumn.MinimumWidth = 6;
            nameDataGridViewTextBoxColumn.Name = "nameDataGridViewTextBoxColumn";
            nameDataGridViewTextBoxColumn.ReadOnly = true;
            nameDataGridViewTextBoxColumn.Width = 125;
            // 
            // priceDataGridViewTextBoxColumn
            // 
            priceDataGridViewTextBoxColumn.DataPropertyName = "Price";
            priceDataGridViewTextBoxColumn.HeaderText = "Price";
            priceDataGridViewTextBoxColumn.MinimumWidth = 6;
            priceDataGridViewTextBoxColumn.Name = "priceDataGridViewTextBoxColumn";
            priceDataGridViewTextBoxColumn.ReadOnly = true;
            priceDataGridViewTextBoxColumn.Width = 125;
            // 
            // qtyDataGridViewTextBoxColumn
            // 
            qtyDataGridViewTextBoxColumn.DataPropertyName = "Qty";
            qtyDataGridViewTextBoxColumn.HeaderText = "Qty";
            qtyDataGridViewTextBoxColumn.MinimumWidth = 6;
            qtyDataGridViewTextBoxColumn.Name = "qtyDataGridViewTextBoxColumn";
            qtyDataGridViewTextBoxColumn.ReadOnly = true;
            qtyDataGridViewTextBoxColumn.Width = 125;
            // 
            // totalDataGridViewTextBoxColumn
            // 
            totalDataGridViewTextBoxColumn.DataPropertyName = "Total";
            totalDataGridViewTextBoxColumn.HeaderText = "Total";
            totalDataGridViewTextBoxColumn.MinimumWidth = 6;
            totalDataGridViewTextBoxColumn.Name = "totalDataGridViewTextBoxColumn";
            totalDataGridViewTextBoxColumn.ReadOnly = true;
            totalDataGridViewTextBoxColumn.Width = 125;
            // 
            // cartItemBindingSource
            // 
            cartItemBindingSource.DataSource = typeof(CartItem);
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1265, 837);
            Controls.Add(panelRight);
            Controls.Add(panelLeft);
            Margin = new Padding(4);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Pos點餐系統";
            panelLeft.ResumeLayout(false);
            panelLeft.PerformLayout();
            panelRight.ResumeLayout(false);
            panelDessert.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numDonutQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)numIceCreamQty).EndInit();
            panelDrink.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numSodaQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)numJuiceQty).EndInit();
            panelMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numChickenQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPorkQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)numBeefQty).EndInit();
            panelCart.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)cartItemBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelLeft;
        private ComboBox cmbTable;
        private Label lblTableTitle;
        private Panel panelRight;
        private Label lblTable;
        private Label lblCurrentTableTitle;
        private Button btnCart;
        private Button btnDessert;
        private Button btnDrink;
        private Button btnMain;
        private Panel panelCart;
        private Panel panelDessert;
        private Panel panelDrink;
        private Panel panelMain;
        private Button btnBeefBurger;
        private Button btnChickenBurger;
        private Button btnPorkBurger;
        private Button btnDonut;
        private Button btnIceCream;
        private Button btnSoda;
        private Button btnJuice;
        private Panel panel1;
        private Button btnCheck;
        private Button btnAdjust;
        private DataGridView dataGridView1;
        private NumericUpDown numBeefQty;
        private DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn priceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn qtyDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn totalDataGridViewTextBoxColumn;
        private BindingSource cartItemBindingSource;
        private NumericUpDown numDonutQty;
        private NumericUpDown numIceCreamQty;
        private NumericUpDown numSodaQty;
        private NumericUpDown numJuiceQty;
        private NumericUpDown numChickenQty;
        private NumericUpDown numPorkQty;
        private Button btnClear;
        private Button btnDelete;
        private Label lblTotal;
    }
}
