namespace CafeOrderApp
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
            groupBoxDrinks = new GroupBox();
            textBoxWaterPrice = new TextBox();
            textBoxJuicePrice = new TextBox();
            textBoxCoffeePrice = new TextBox();
            textBoxTeaPrice = new TextBox();
            checkBoxWater = new CheckBox();
            checkBoxJuice = new CheckBox();
            checkBoxCoffee = new CheckBox();
            checkBoxTea = new CheckBox();
            groupBoxFood = new GroupBox();
            textBoxSoupPrice = new TextBox();
            textBoxSaladPrice = new TextBox();
            textBoxBurgerPrice = new TextBox();
            textBoxPizzaPrice = new TextBox();
            checkBoxSoup = new CheckBox();
            checkBoxSalad = new CheckBox();
            checkBoxBurger = new CheckBox();
            checkBoxPizza = new CheckBox();
            groupBoxPizza = new GroupBox();
            checkBoxMushrooms = new CheckBox();
            checkBoxSpices = new CheckBox();
            checkBoxKetchup = new CheckBox();
            checkBoxMayo = new CheckBox();
            checkBoxVegetables = new CheckBox();
            checkBoxChicken = new CheckBox();
            checkBoxSausage = new CheckBox();
            groupBoxBurger = new GroupBox();
            checkBoxOnion = new CheckBox();
            checkBoxCucumber = new CheckBox();
            checkBoxTomato = new CheckBox();
            checkBoxCheese = new CheckBox();
            checkBoxPork = new CheckBox();
            checkBoxBeef = new CheckBox();
            groupBoxSalad = new GroupBox();
            checkBoxTropicanaSalad = new CheckBox();
            checkBoxCaesarSalad = new CheckBox();
            checkBoxVegetableSalad = new CheckBox();
            groupBoxTea = new GroupBox();
            checkBoxGreenTea = new CheckBox();
            checkBoxBlackTea = new CheckBox();
            groupBoxCoffee = new GroupBox();
            checkBoxAmericano = new CheckBox();
            checkBoxEspresso = new CheckBox();
            groupBoxOrder = new GroupBox();
            textBoxTotal = new TextBox();
            textBoxDiscount = new TextBox();
            textBoxSubtotal = new TextBox();
            labelTotal = new Label();
            labelDiscount = new Label();
            labelSubtotal = new Label();
            checkBoxDiscount = new CheckBox();
            buttonCalculate = new Button();
            buttonClear = new Button();
            buttonExit = new Button();
            groupBoxDrinks.SuspendLayout();
            groupBoxFood.SuspendLayout();
            groupBoxPizza.SuspendLayout();
            groupBoxBurger.SuspendLayout();
            groupBoxSalad.SuspendLayout();
            groupBoxTea.SuspendLayout();
            groupBoxCoffee.SuspendLayout();
            groupBoxOrder.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxDrinks
            // 
            groupBoxDrinks.Controls.Add(textBoxWaterPrice);
            groupBoxDrinks.Controls.Add(textBoxJuicePrice);
            groupBoxDrinks.Controls.Add(textBoxCoffeePrice);
            groupBoxDrinks.Controls.Add(textBoxTeaPrice);
            groupBoxDrinks.Controls.Add(checkBoxWater);
            groupBoxDrinks.Controls.Add(checkBoxJuice);
            groupBoxDrinks.Controls.Add(checkBoxCoffee);
            groupBoxDrinks.Controls.Add(checkBoxTea);
            groupBoxDrinks.Location = new Point(209, 8);
            groupBoxDrinks.Name = "groupBoxDrinks";
            groupBoxDrinks.Size = new Size(180, 240);
            groupBoxDrinks.TabIndex = 0;
            groupBoxDrinks.TabStop = false;
            groupBoxDrinks.Text = "Напої";
            // 
            // textBoxWaterPrice
            // 
            textBoxWaterPrice.Location = new Point(98, 170);
            textBoxWaterPrice.Name = "textBoxWaterPrice";
            textBoxWaterPrice.ReadOnly = true;
            textBoxWaterPrice.Size = new Size(75, 27);
            textBoxWaterPrice.TabIndex = 7;
            textBoxWaterPrice.Text = "0.00 грн";
            textBoxWaterPrice.TextAlign = HorizontalAlignment.Right;
            // 
            // textBoxJuicePrice
            // 
            textBoxJuicePrice.Location = new Point(6, 170);
            textBoxJuicePrice.Name = "textBoxJuicePrice";
            textBoxJuicePrice.ReadOnly = true;
            textBoxJuicePrice.Size = new Size(75, 27);
            textBoxJuicePrice.TabIndex = 6;
            textBoxJuicePrice.Text = "0.00 грн";
            textBoxJuicePrice.TextAlign = HorizontalAlignment.Right;
            // 
            // textBoxCoffeePrice
            // 
            textBoxCoffeePrice.Location = new Point(98, 60);
            textBoxCoffeePrice.Name = "textBoxCoffeePrice";
            textBoxCoffeePrice.ReadOnly = true;
            textBoxCoffeePrice.Size = new Size(75, 27);
            textBoxCoffeePrice.TabIndex = 5;
            textBoxCoffeePrice.Text = "0.00 грн";
            textBoxCoffeePrice.TextAlign = HorizontalAlignment.Right;
            // 
            // textBoxTeaPrice
            // 
            textBoxTeaPrice.Location = new Point(6, 58);
            textBoxTeaPrice.Name = "textBoxTeaPrice";
            textBoxTeaPrice.ReadOnly = true;
            textBoxTeaPrice.Size = new Size(75, 27);
            textBoxTeaPrice.TabIndex = 4;
            textBoxTeaPrice.Text = "0.00 грн";
            textBoxTeaPrice.TextAlign = HorizontalAlignment.Right;
            // 
            // checkBoxWater
            // 
            checkBoxWater.AutoSize = true;
            checkBoxWater.Location = new Point(112, 140);
            checkBoxWater.Name = "checkBoxWater";
            checkBoxWater.Size = new Size(65, 24);
            checkBoxWater.TabIndex = 3;
            checkBoxWater.Text = "Вода";
            checkBoxWater.UseVisualStyleBackColor = true;
            checkBoxWater.CheckedChanged += checkBoxWater_CheckedChanged;
            // 
            // checkBoxJuice
            // 
            checkBoxJuice.AutoSize = true;
            checkBoxJuice.Location = new Point(4, 140);
            checkBoxJuice.Name = "checkBoxJuice";
            checkBoxJuice.Size = new Size(51, 24);
            checkBoxJuice.TabIndex = 2;
            checkBoxJuice.Text = "Сік";
            checkBoxJuice.UseVisualStyleBackColor = true;
            checkBoxJuice.CheckedChanged += checkBoxJuice_CheckedChanged;
            // 
            // checkBoxCoffee
            // 
            checkBoxCoffee.AutoSize = true;
            checkBoxCoffee.Location = new Point(114, 26);
            checkBoxCoffee.Name = "checkBoxCoffee";
            checkBoxCoffee.Size = new Size(64, 24);
            checkBoxCoffee.TabIndex = 1;
            checkBoxCoffee.Text = "Кава";
            checkBoxCoffee.UseVisualStyleBackColor = true;
            checkBoxCoffee.CheckedChanged += checkBoxCoffee_CheckedChanged;
            // 
            // checkBoxTea
            // 
            checkBoxTea.AutoSize = true;
            checkBoxTea.Location = new Point(4, 26);
            checkBoxTea.Name = "checkBoxTea";
            checkBoxTea.Size = new Size(58, 24);
            checkBoxTea.TabIndex = 0;
            checkBoxTea.Text = "Чай";
            checkBoxTea.UseVisualStyleBackColor = true;
            checkBoxTea.CheckedChanged += checkBoxTea_CheckedChanged;
            // 
            // groupBoxFood
            // 
            groupBoxFood.Controls.Add(textBoxSoupPrice);
            groupBoxFood.Controls.Add(textBoxSaladPrice);
            groupBoxFood.Controls.Add(textBoxBurgerPrice);
            groupBoxFood.Controls.Add(textBoxPizzaPrice);
            groupBoxFood.Controls.Add(checkBoxSoup);
            groupBoxFood.Controls.Add(checkBoxSalad);
            groupBoxFood.Controls.Add(checkBoxBurger);
            groupBoxFood.Controls.Add(checkBoxPizza);
            groupBoxFood.Location = new Point(209, 246);
            groupBoxFood.Name = "groupBoxFood";
            groupBoxFood.Size = new Size(179, 445);
            groupBoxFood.TabIndex = 2;
            groupBoxFood.TabStop = false;
            groupBoxFood.Text = "Їжа";
            // 
            // textBoxSoupPrice
            // 
            textBoxSoupPrice.Location = new Point(102, 395);
            textBoxSoupPrice.Name = "textBoxSoupPrice";
            textBoxSoupPrice.ReadOnly = true;
            textBoxSoupPrice.Size = new Size(75, 27);
            textBoxSoupPrice.TabIndex = 11;
            textBoxSoupPrice.Text = "0.00 грн";
            textBoxSoupPrice.TextAlign = HorizontalAlignment.Right;
            // 
            // textBoxSaladPrice
            // 
            textBoxSaladPrice.Location = new Point(4, 319);
            textBoxSaladPrice.Name = "textBoxSaladPrice";
            textBoxSaladPrice.ReadOnly = true;
            textBoxSaladPrice.Size = new Size(75, 27);
            textBoxSaladPrice.TabIndex = 10;
            textBoxSaladPrice.Text = "0.00 грн";
            textBoxSaladPrice.TextAlign = HorizontalAlignment.Right;
            // 
            // textBoxBurgerPrice
            // 
            textBoxBurgerPrice.Location = new Point(98, 109);
            textBoxBurgerPrice.Name = "textBoxBurgerPrice";
            textBoxBurgerPrice.ReadOnly = true;
            textBoxBurgerPrice.Size = new Size(75, 27);
            textBoxBurgerPrice.TabIndex = 9;
            textBoxBurgerPrice.Text = "0.00 грн";
            textBoxBurgerPrice.TextAlign = HorizontalAlignment.Right;
            // 
            // textBoxPizzaPrice
            // 
            textBoxPizzaPrice.Location = new Point(1, 112);
            textBoxPizzaPrice.Name = "textBoxPizzaPrice";
            textBoxPizzaPrice.ReadOnly = true;
            textBoxPizzaPrice.Size = new Size(75, 27);
            textBoxPizzaPrice.TabIndex = 8;
            textBoxPizzaPrice.Text = "0.00 грн";
            textBoxPizzaPrice.TextAlign = HorizontalAlignment.Right;
            // 
            // checkBoxSoup
            // 
            checkBoxSoup.AutoSize = true;
            checkBoxSoup.Location = new Point(117, 365);
            checkBoxSoup.Name = "checkBoxSoup";
            checkBoxSoup.Size = new Size(56, 24);
            checkBoxSoup.TabIndex = 3;
            checkBoxSoup.Text = "Суп";
            checkBoxSoup.UseVisualStyleBackColor = true;
            checkBoxSoup.CheckedChanged += checkBoxSoup_CheckedChanged;
            // 
            // checkBoxSalad
            // 
            checkBoxSalad.AutoSize = true;
            checkBoxSalad.Location = new Point(6, 294);
            checkBoxSalad.Name = "checkBoxSalad";
            checkBoxSalad.Size = new Size(70, 24);
            checkBoxSalad.TabIndex = 2;
            checkBoxSalad.Text = "Салат";
            checkBoxSalad.UseVisualStyleBackColor = true;
            checkBoxSalad.CheckedChanged += checkBoxSalad_CheckedChanged;
            checkBoxSalad.CheckStateChanged += groupBoxSalad_Enter;
            // 
            // checkBoxBurger
            // 
            checkBoxBurger.AutoSize = true;
            checkBoxBurger.Location = new Point(98, 79);
            checkBoxBurger.Name = "checkBoxBurger";
            checkBoxBurger.Size = new Size(79, 24);
            checkBoxBurger.TabIndex = 1;
            checkBoxBurger.Text = "Бургер";
            checkBoxBurger.UseVisualStyleBackColor = true;
            checkBoxBurger.CheckedChanged += checkBoxBurger_CheckedChanged;
            checkBoxBurger.CheckStateChanged += groupBoxBurger_Enter;
            // 
            // checkBoxPizza
            // 
            checkBoxPizza.AutoSize = true;
            checkBoxPizza.Location = new Point(4, 82);
            checkBoxPizza.Name = "checkBoxPizza";
            checkBoxPizza.Size = new Size(63, 24);
            checkBoxPizza.TabIndex = 0;
            checkBoxPizza.Text = "Піца";
            checkBoxPizza.UseVisualStyleBackColor = true;
            checkBoxPizza.CheckedChanged += checkBoxPizza_CheckedChanged;
            checkBoxPizza.CheckStateChanged += groupBoxPizza_Enter;
            // 
            // groupBoxPizza
            // 
            groupBoxPizza.Controls.Add(checkBoxMushrooms);
            groupBoxPizza.Controls.Add(checkBoxSpices);
            groupBoxPizza.Controls.Add(checkBoxKetchup);
            groupBoxPizza.Controls.Add(checkBoxMayo);
            groupBoxPizza.Controls.Add(checkBoxVegetables);
            groupBoxPizza.Controls.Add(checkBoxChicken);
            groupBoxPizza.Controls.Add(checkBoxSausage);
            groupBoxPizza.Enabled = false;
            groupBoxPizza.Location = new Point(7, 246);
            groupBoxPizza.Name = "groupBoxPizza";
            groupBoxPizza.Size = new Size(200, 230);
            groupBoxPizza.TabIndex = 3;
            groupBoxPizza.TabStop = false;
            groupBoxPizza.Text = "Склад піци";
            groupBoxPizza.Enter += groupBoxPizza_Enter;
            // 
            // checkBoxMushrooms
            // 
            checkBoxMushrooms.AutoSize = true;
            checkBoxMushrooms.Location = new Point(6, 206);
            checkBoxMushrooms.Name = "checkBoxMushrooms";
            checkBoxMushrooms.Size = new Size(103, 24);
            checkBoxMushrooms.TabIndex = 6;
            checkBoxMushrooms.Text = "з грибами";
            checkBoxMushrooms.UseVisualStyleBackColor = true;
            checkBoxMushrooms.CheckedChanged += checkBoxMushrooms_CheckedChanged;
            // 
            // checkBoxSpices
            // 
            checkBoxSpices.AutoSize = true;
            checkBoxSpices.Location = new Point(6, 176);
            checkBoxSpices.Name = "checkBoxSpices";
            checkBoxSpices.Size = new Size(126, 24);
            checkBoxSpices.TabIndex = 5;
            checkBoxSpices.Text = "з прянощами";
            checkBoxSpices.UseVisualStyleBackColor = true;
            checkBoxSpices.CheckedChanged += checkBoxSpices_CheckedChanged;
            // 
            // checkBoxKetchup
            // 
            checkBoxKetchup.AutoSize = true;
            checkBoxKetchup.Location = new Point(6, 146);
            checkBoxKetchup.Name = "checkBoxKetchup";
            checkBoxKetchup.Size = new Size(76, 24);
            checkBoxKetchup.TabIndex = 4;
            checkBoxKetchup.Text = "кетчуп";
            checkBoxKetchup.UseVisualStyleBackColor = true;
            checkBoxKetchup.CheckedChanged += checkBoxKetchup_CheckedChanged;
            // 
            // checkBoxMayo
            // 
            checkBoxMayo.AutoSize = true;
            checkBoxMayo.Location = new Point(6, 116);
            checkBoxMayo.Name = "checkBoxMayo";
            checkBoxMayo.Size = new Size(92, 24);
            checkBoxMayo.TabIndex = 3;
            checkBoxMayo.Text = "майонез";
            checkBoxMayo.UseVisualStyleBackColor = true;
            checkBoxMayo.CheckedChanged += checkBoxMayo_CheckedChanged;
            // 
            // checkBoxVegetables
            // 
            checkBoxVegetables.AutoSize = true;
            checkBoxVegetables.Location = new Point(6, 86);
            checkBoxVegetables.Name = "checkBoxVegetables";
            checkBoxVegetables.Size = new Size(104, 24);
            checkBoxVegetables.TabIndex = 2;
            checkBoxVegetables.Text = "з овочами";
            checkBoxVegetables.UseVisualStyleBackColor = true;
            checkBoxVegetables.CheckedChanged += checkBoxVegetables_CheckedChanged;
            // 
            // checkBoxChicken
            // 
            checkBoxChicken.AutoSize = true;
            checkBoxChicken.Location = new Point(6, 56);
            checkBoxChicken.Name = "checkBoxChicken";
            checkBoxChicken.Size = new Size(118, 24);
            checkBoxChicken.TabIndex = 1;
            checkBoxChicken.Text = "з курятиною";
            checkBoxChicken.UseVisualStyleBackColor = true;
            checkBoxChicken.CheckedChanged += checkBoxChicken_CheckedChanged;
            // 
            // checkBoxSausage
            // 
            checkBoxSausage.AutoSize = true;
            checkBoxSausage.Location = new Point(6, 26);
            checkBoxSausage.Name = "checkBoxSausage";
            checkBoxSausage.Size = new Size(111, 24);
            checkBoxSausage.TabIndex = 0;
            checkBoxSausage.Text = "з ковбасою";
            checkBoxSausage.UseVisualStyleBackColor = true;
            checkBoxSausage.CheckedChanged += checkBoxSausage_CheckedChanged;
            // 
            // groupBoxBurger
            // 
            groupBoxBurger.Controls.Add(checkBoxOnion);
            groupBoxBurger.Controls.Add(checkBoxCucumber);
            groupBoxBurger.Controls.Add(checkBoxTomato);
            groupBoxBurger.Controls.Add(checkBoxCheese);
            groupBoxBurger.Controls.Add(checkBoxPork);
            groupBoxBurger.Controls.Add(checkBoxBeef);
            groupBoxBurger.Enabled = false;
            groupBoxBurger.Location = new Point(392, 246);
            groupBoxBurger.Name = "groupBoxBurger";
            groupBoxBurger.Size = new Size(200, 200);
            groupBoxBurger.TabIndex = 4;
            groupBoxBurger.TabStop = false;
            groupBoxBurger.Text = "Склад бургера";
            groupBoxBurger.Enter += groupBoxBurger_Enter;
            // 
            // checkBoxOnion
            // 
            checkBoxOnion.AutoSize = true;
            checkBoxOnion.Location = new Point(6, 176);
            checkBoxOnion.Name = "checkBoxOnion";
            checkBoxOnion.Size = new Size(104, 24);
            checkBoxOnion.TabIndex = 5;
            checkBoxOnion.Text = "з цибулею";
            checkBoxOnion.UseVisualStyleBackColor = true;
            checkBoxOnion.CheckedChanged += checkBoxOnion_CheckedChanged;
            // 
            // checkBoxCucumber
            // 
            checkBoxCucumber.AutoSize = true;
            checkBoxCucumber.Location = new Point(6, 146);
            checkBoxCucumber.Name = "checkBoxCucumber";
            checkBoxCucumber.Size = new Size(105, 24);
            checkBoxCucumber.TabIndex = 4;
            checkBoxCucumber.Text = "з огірками";
            checkBoxCucumber.UseVisualStyleBackColor = true;
            checkBoxCucumber.CheckedChanged += checkBoxCucumber_CheckedChanged;
            // 
            // checkBoxTomato
            // 
            checkBoxTomato.AutoSize = true;
            checkBoxTomato.Location = new Point(6, 116);
            checkBoxTomato.Name = "checkBoxTomato";
            checkBoxTomato.Size = new Size(129, 24);
            checkBoxTomato.TabIndex = 3;
            checkBoxTomato.Text = "з помідорами";
            checkBoxTomato.UseVisualStyleBackColor = true;
            checkBoxTomato.CheckedChanged += checkBoxTomato_CheckedChanged;
            // 
            // checkBoxCheese
            // 
            checkBoxCheese.AutoSize = true;
            checkBoxCheese.Location = new Point(6, 86);
            checkBoxCheese.Name = "checkBoxCheese";
            checkBoxCheese.Size = new Size(87, 24);
            checkBoxCheese.TabIndex = 2;
            checkBoxCheese.Text = "з сиром";
            checkBoxCheese.UseVisualStyleBackColor = true;
            checkBoxCheese.CheckedChanged += checkBoxCheese_CheckedChanged;
            // 
            // checkBoxPork
            // 
            checkBoxPork.AutoSize = true;
            checkBoxPork.Location = new Point(6, 56);
            checkBoxPork.Name = "checkBoxPork";
            checkBoxPork.Size = new Size(118, 24);
            checkBoxPork.TabIndex = 1;
            checkBoxPork.Text = "зі свининою";
            checkBoxPork.UseVisualStyleBackColor = true;
            checkBoxPork.CheckedChanged += checkBoxPork_CheckedChanged;
            // 
            // checkBoxBeef
            // 
            checkBoxBeef.AutoSize = true;
            checkBoxBeef.Location = new Point(6, 26);
            checkBoxBeef.Name = "checkBoxBeef";
            checkBoxBeef.Size = new Size(131, 24);
            checkBoxBeef.TabIndex = 0;
            checkBoxBeef.Text = "з яловичиною";
            checkBoxBeef.UseVisualStyleBackColor = true;
            checkBoxBeef.CheckedChanged += checkBoxBeef_CheckedChanged;
            // 
            // groupBoxSalad
            // 
            groupBoxSalad.Controls.Add(checkBoxTropicanaSalad);
            groupBoxSalad.Controls.Add(checkBoxCaesarSalad);
            groupBoxSalad.Controls.Add(checkBoxVegetableSalad);
            groupBoxSalad.Enabled = false;
            groupBoxSalad.Location = new Point(57, 474);
            groupBoxSalad.Name = "groupBoxSalad";
            groupBoxSalad.Size = new Size(150, 150);
            groupBoxSalad.TabIndex = 5;
            groupBoxSalad.TabStop = false;
            groupBoxSalad.Text = "Види салатів";
            groupBoxSalad.Enter += groupBoxSalad_Enter;
            // 
            // checkBoxTropicanaSalad
            // 
            checkBoxTropicanaSalad.AutoSize = true;
            checkBoxTropicanaSalad.Location = new Point(6, 83);
            checkBoxTropicanaSalad.Name = "checkBoxTropicanaSalad";
            checkBoxTropicanaSalad.Size = new Size(107, 24);
            checkBoxTropicanaSalad.TabIndex = 2;
            checkBoxTropicanaSalad.Text = "тропіканка";
            checkBoxTropicanaSalad.UseVisualStyleBackColor = true;
            checkBoxTropicanaSalad.CheckedChanged += checkBoxTropicanaSalad_CheckedChanged;
            // 
            // checkBoxCaesarSalad
            // 
            checkBoxCaesarSalad.AutoSize = true;
            checkBoxCaesarSalad.Location = new Point(6, 53);
            checkBoxCaesarSalad.Name = "checkBoxCaesarSalad";
            checkBoxCaesarSalad.Size = new Size(72, 24);
            checkBoxCaesarSalad.TabIndex = 1;
            checkBoxCaesarSalad.Text = "цезар";
            checkBoxCaesarSalad.UseVisualStyleBackColor = true;
            checkBoxCaesarSalad.CheckedChanged += checkBoxCaesarSalad_CheckedChanged;
            // 
            // checkBoxVegetableSalad
            // 
            checkBoxVegetableSalad.AutoSize = true;
            checkBoxVegetableSalad.Location = new Point(6, 23);
            checkBoxVegetableSalad.Name = "checkBoxVegetableSalad";
            checkBoxVegetableSalad.Size = new Size(99, 24);
            checkBoxVegetableSalad.TabIndex = 0;
            checkBoxVegetableSalad.Text = "овочевий";
            checkBoxVegetableSalad.UseVisualStyleBackColor = true;
            checkBoxVegetableSalad.CheckedChanged += checkBoxVegetableSalad_CheckedChanged;
            // 
            // groupBoxTea
            // 
            groupBoxTea.Controls.Add(checkBoxGreenTea);
            groupBoxTea.Controls.Add(checkBoxBlackTea);
            groupBoxTea.Enabled = false;
            groupBoxTea.Location = new Point(7, 8);
            groupBoxTea.Name = "groupBoxTea";
            groupBoxTea.Size = new Size(200, 100);
            groupBoxTea.TabIndex = 6;
            groupBoxTea.TabStop = false;
            groupBoxTea.Text = "Вибиріть чай";
            // 
            // checkBoxGreenTea
            // 
            checkBoxGreenTea.AutoSize = true;
            checkBoxGreenTea.Location = new Point(6, 60);
            checkBoxGreenTea.Name = "checkBoxGreenTea";
            checkBoxGreenTea.Size = new Size(89, 24);
            checkBoxGreenTea.TabIndex = 1;
            checkBoxGreenTea.Text = "зелений";
            checkBoxGreenTea.UseVisualStyleBackColor = true;
            checkBoxGreenTea.CheckedChanged += checkBoxGreenTea_CheckedChanged;
            // 
            // checkBoxBlackTea
            // 
            checkBoxBlackTea.AutoSize = true;
            checkBoxBlackTea.Location = new Point(6, 30);
            checkBoxBlackTea.Name = "checkBoxBlackTea";
            checkBoxBlackTea.Size = new Size(84, 24);
            checkBoxBlackTea.TabIndex = 0;
            checkBoxBlackTea.Text = "чорний";
            checkBoxBlackTea.UseVisualStyleBackColor = true;
            checkBoxBlackTea.CheckedChanged += checkBoxBlackTea_CheckedChanged;
            // 
            // groupBoxCoffee
            // 
            groupBoxCoffee.Controls.Add(checkBoxAmericano);
            groupBoxCoffee.Controls.Add(checkBoxEspresso);
            groupBoxCoffee.Enabled = false;
            groupBoxCoffee.Location = new Point(395, 8);
            groupBoxCoffee.Name = "groupBoxCoffee";
            groupBoxCoffee.Size = new Size(200, 100);
            groupBoxCoffee.TabIndex = 7;
            groupBoxCoffee.TabStop = false;
            groupBoxCoffee.Text = "Вибиріть каву";
            // 
            // checkBoxAmericano
            // 
            checkBoxAmericano.AutoSize = true;
            checkBoxAmericano.Location = new Point(9, 60);
            checkBoxAmericano.Name = "checkBoxAmericano";
            checkBoxAmericano.Size = new Size(104, 24);
            checkBoxAmericano.TabIndex = 1;
            checkBoxAmericano.Text = "амерікано";
            checkBoxAmericano.UseVisualStyleBackColor = true;
            checkBoxAmericano.CheckedChanged += checkBoxAmericano_CheckedChanged;
            // 
            // checkBoxEspresso
            // 
            checkBoxEspresso.AutoSize = true;
            checkBoxEspresso.Location = new Point(9, 26);
            checkBoxEspresso.Name = "checkBoxEspresso";
            checkBoxEspresso.Size = new Size(88, 24);
            checkBoxEspresso.TabIndex = 0;
            checkBoxEspresso.Text = "еспресо";
            checkBoxEspresso.UseVisualStyleBackColor = true;
            checkBoxEspresso.CheckedChanged += checkBoxEspresso_CheckedChanged;
            // 
            // groupBoxOrder
            // 
            groupBoxOrder.Controls.Add(textBoxTotal);
            groupBoxOrder.Controls.Add(textBoxDiscount);
            groupBoxOrder.Controls.Add(textBoxSubtotal);
            groupBoxOrder.Controls.Add(labelTotal);
            groupBoxOrder.Controls.Add(labelDiscount);
            groupBoxOrder.Controls.Add(labelSubtotal);
            groupBoxOrder.Location = new Point(598, 519);
            groupBoxOrder.Name = "groupBoxOrder";
            groupBoxOrder.Size = new Size(266, 158);
            groupBoxOrder.TabIndex = 8;
            groupBoxOrder.TabStop = false;
            groupBoxOrder.Text = "Оформлення замовлення";
            // 
            // textBoxTotal
            // 
            textBoxTotal.Location = new Point(142, 82);
            textBoxTotal.Name = "textBoxTotal";
            textBoxTotal.ReadOnly = true;
            textBoxTotal.Size = new Size(125, 27);
            textBoxTotal.TabIndex = 5;
            textBoxTotal.TextAlign = HorizontalAlignment.Right;
            // 
            // textBoxDiscount
            // 
            textBoxDiscount.Location = new Point(141, 50);
            textBoxDiscount.Name = "textBoxDiscount";
            textBoxDiscount.ReadOnly = true;
            textBoxDiscount.Size = new Size(125, 27);
            textBoxDiscount.TabIndex = 4;
            textBoxDiscount.TextAlign = HorizontalAlignment.Right;
            // 
            // textBoxSubtotal
            // 
            textBoxSubtotal.Location = new Point(141, 20);
            textBoxSubtotal.Name = "textBoxSubtotal";
            textBoxSubtotal.ReadOnly = true;
            textBoxSubtotal.Size = new Size(125, 27);
            textBoxSubtotal.TabIndex = 3;
            textBoxSubtotal.TextAlign = HorizontalAlignment.Right;
            // 
            // labelTotal
            // 
            labelTotal.AutoSize = true;
            labelTotal.Location = new Point(6, 85);
            labelTotal.Name = "labelTotal";
            labelTotal.Size = new Size(82, 20);
            labelTotal.TabIndex = 2;
            labelTotal.Text = "До сплати:";
            // 
            // labelDiscount
            // 
            labelDiscount.AutoSize = true;
            labelDiscount.Location = new Point(6, 53);
            labelDiscount.Name = "labelDiscount";
            labelDiscount.Size = new Size(106, 20);
            labelDiscount.TabIndex = 1;
            labelDiscount.Text = "Знижка (10%):";
            // 
            // labelSubtotal
            // 
            labelSubtotal.AutoSize = true;
            labelSubtotal.Location = new Point(6, 23);
            labelSubtotal.Name = "labelSubtotal";
            labelSubtotal.Size = new Size(136, 20);
            labelSubtotal.TabIndex = 0;
            labelSubtotal.Text = "Сума замовлення:";
            // 
            // checkBoxDiscount
            // 
            checkBoxDiscount.AutoSize = true;
            checkBoxDiscount.Location = new Point(870, 519);
            checkBoxDiscount.Name = "checkBoxDiscount";
            checkBoxDiscount.Size = new Size(200, 24);
            checkBoxDiscount.TabIndex = 9;
            checkBoxDiscount.Text = "Застосувати знижку 10%";
            checkBoxDiscount.UseVisualStyleBackColor = true;
            // 
            // buttonCalculate
            // 
            buttonCalculate.Location = new Point(976, 555);
            buttonCalculate.Name = "buttonCalculate";
            buttonCalculate.Size = new Size(94, 29);
            buttonCalculate.TabIndex = 10;
            buttonCalculate.Text = "Розрахувати";
            buttonCalculate.UseVisualStyleBackColor = true;
            buttonCalculate.Click += buttonCalculate_Click;
            // 
            // buttonClear
            // 
            buttonClear.Location = new Point(976, 610);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(94, 29);
            buttonClear.TabIndex = 11;
            buttonClear.Text = "Очистити";
            buttonClear.UseVisualStyleBackColor = true;
            buttonClear.Click += buttonClear_Click;
            // 
            // buttonExit
            // 
            buttonExit.Location = new Point(976, 662);
            buttonExit.Name = "buttonExit";
            buttonExit.Size = new Size(94, 29);
            buttonExit.TabIndex = 12;
            buttonExit.Text = "Вихід";
            buttonExit.UseVisualStyleBackColor = true;
            buttonExit.Click += buttonExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1082, 703);
            Controls.Add(buttonExit);
            Controls.Add(buttonClear);
            Controls.Add(buttonCalculate);
            Controls.Add(checkBoxDiscount);
            Controls.Add(groupBoxOrder);
            Controls.Add(groupBoxCoffee);
            Controls.Add(groupBoxTea);
            Controls.Add(groupBoxSalad);
            Controls.Add(groupBoxBurger);
            Controls.Add(groupBoxPizza);
            Controls.Add(groupBoxFood);
            Controls.Add(groupBoxDrinks);
            MinimumSize = new Size(1000, 700);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Кафе — оформлення замовлення";
            groupBoxDrinks.ResumeLayout(false);
            groupBoxDrinks.PerformLayout();
            groupBoxFood.ResumeLayout(false);
            groupBoxFood.PerformLayout();
            groupBoxPizza.ResumeLayout(false);
            groupBoxPizza.PerformLayout();
            groupBoxBurger.ResumeLayout(false);
            groupBoxBurger.PerformLayout();
            groupBoxSalad.ResumeLayout(false);
            groupBoxSalad.PerformLayout();
            groupBoxTea.ResumeLayout(false);
            groupBoxTea.PerformLayout();
            groupBoxCoffee.ResumeLayout(false);
            groupBoxCoffee.PerformLayout();
            groupBoxOrder.ResumeLayout(false);
            groupBoxOrder.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBoxDrinks;
        private CheckBox checkBoxTea;
        private CheckBox checkBoxWater;
        private CheckBox checkBoxJuice;
        private CheckBox checkBoxCoffee;
        private GroupBox groupBoxFood;
        private CheckBox checkBoxSoup;
        private CheckBox checkBoxSalad;
        private CheckBox checkBoxBurger;
        private CheckBox checkBoxPizza;
        private GroupBox groupBoxPizza;
        private CheckBox checkBoxMushrooms;
        private CheckBox checkBoxSpices;
        private CheckBox checkBoxKetchup;
        private CheckBox checkBoxMayo;
        private CheckBox checkBoxVegetables;
        private CheckBox checkBoxChicken;
        private CheckBox checkBoxSausage;
        private GroupBox groupBoxBurger;
        private CheckBox checkBoxOnion;
        private CheckBox checkBoxCucumber;
        private CheckBox checkBoxTomato;
        private CheckBox checkBoxCheese;
        private CheckBox checkBoxPork;
        private CheckBox checkBoxBeef;
        private GroupBox groupBoxSalad;
        private GroupBox groupBoxTea;
        private GroupBox groupBoxCoffee;
        private GroupBox groupBoxOrder;
        private Label labelTotal;
        private Label labelDiscount;
        private Label labelSubtotal;
        private TextBox textBoxTotal;
        private TextBox textBoxDiscount;
        private TextBox textBoxSubtotal;
        private CheckBox checkBoxDiscount;
        private Button buttonCalculate;
        private Button buttonClear;
        private Button buttonExit;
        private CheckBox checkBoxTropicanaSalad;
        private CheckBox checkBoxCaesarSalad;
        private CheckBox checkBoxVegetableSalad;
        private CheckBox checkBoxGreenTea;
        private CheckBox checkBoxBlackTea;
        private CheckBox checkBoxAmericano;
        private CheckBox checkBoxEspresso;
        private TextBox textBoxTeaPrice;
        private TextBox textBoxWaterPrice;
        private TextBox textBoxJuicePrice;
        private TextBox textBoxCoffeePrice;
        private TextBox textBoxSoupPrice;
        private TextBox textBoxSaladPrice;
        private TextBox textBoxBurgerPrice;
        private TextBox textBoxPizzaPrice;
    }
}
