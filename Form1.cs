using System;
using System.Linq;
using System.Windows.Forms;

namespace CafeOrderApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            decimal total = 0;

            // Розрахунок вартості напоїв

            if (checkBoxTea.Checked)
            {
                if (checkBoxBlackTea.Checked)
                    total += 30;

                if (checkBoxGreenTea.Checked)
                    total += 35;
            }

            if (checkBoxCoffee.Checked)
            {
                if (checkBoxEspresso.Checked)
                    total += 50;

                if (checkBoxAmericano.Checked)
                    total += 60;
            }

            // Розрахунок піци
            if (checkBoxPizza.Checked)
            {
                total += 150;

                if (checkBoxSausage.Checked)
                    total += 20;
                if (checkBoxChicken.Checked)
                    total += 20;
                if (checkBoxVegetables.Checked)
                    total += 15;
                if (checkBoxMayo.Checked)
                    total += 10;
                if (checkBoxKetchup.Checked)
                    total += 10;
                if (checkBoxSpices.Checked)
                    total += 5;
                if (checkBoxMushrooms.Checked)
                    total += 15;
            }

            // Розрахунок бургера
            if (checkBoxBurger.Checked)
            {
                total += 120;

                if (checkBoxBeef.Checked)
                    total += 30;

                if (checkBoxPork.Checked)
                    total += 25;

                if (checkBoxCheese.Checked)
                    total += 15;

                if (checkBoxTomato.Checked)
                    total += 10;

                if (checkBoxCucumber.Checked)
                    total += 10;

                if (checkBoxOnion.Checked)
                    total += 5;
            }

            // Розрахунок салату
            if (checkBoxSalad.Checked)
            {
                if (checkBoxVegetableSalad.Checked)
                    total += 80;

                if (checkBoxCaesarSalad.Checked)
                    total += 120;

                if (checkBoxTropicanaSalad.Checked)
                    total += 110;
            }

            // Розрахунок супу
            if (checkBoxSoup.Checked)
            {
                total += 90;
            }

            // Сік
            if (checkBoxJuice.Checked)
            {
                total += 40;
            }

            // Вода
            if (checkBoxWater.Checked)
            {
                total += 25;
            }

            // Розрахунок знижки
            decimal discount = 0;

            if (checkBoxDiscount.Checked)
            {
                discount = total * 0.10m;
            }

            // Виведення результатів
            textBoxSubtotal.Text = total.ToString("0.00") + " грн";
            textBoxDiscount.Text = discount.ToString("0.00") + " грн";
            textBoxTotal.Text = (total - discount).ToString("0.00") + " грн";

        }

        private void groupBoxPizza_Enter(object sender, EventArgs e)
        {
            groupBoxPizza.Enabled = checkBoxPizza.Checked;

            if (!checkBoxPizza.Checked)
            {
                foreach (CheckBox item in groupBoxPizza.Controls.OfType<CheckBox>())
                {
                    item.Checked = false;
                }
            }
        }

        private void groupBoxBurger_Enter(object sender, EventArgs e)
        {
            groupBoxBurger.Enabled = checkBoxBurger.Checked;

            if (!checkBoxBurger.Checked)
            {
                foreach (CheckBox item in groupBoxBurger.Controls.OfType<CheckBox>())
                {
                    item.Checked = false;
                }
            }
        }

        private void groupBoxSalad_Enter(object sender, EventArgs e)
        {
            groupBoxSalad.Enabled = checkBoxSalad.Checked;

            if (!checkBoxSalad.Checked)
            {
                foreach (CheckBox item in groupBoxSalad.Controls.OfType<CheckBox>())
                {
                    item.Checked = false;
                }
            }
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            // Основні позиції
            checkBoxTea.Checked = false;
            checkBoxCoffee.Checked = false;
            checkBoxJuice.Checked = false;
            checkBoxWater.Checked = false;

            checkBoxPizza.Checked = false;
            checkBoxBurger.Checked = false;
            checkBoxSalad.Checked = false;
            checkBoxSoup.Checked = false;

            // Додаткові параметри напоїв
            checkBoxBlackTea.Checked = false;
            checkBoxGreenTea.Checked = false;

            checkBoxEspresso.Checked = false;
            checkBoxAmericano.Checked = false; ;

            // Салати
            checkBoxVegetableSalad.Checked = false;
            checkBoxCaesarSalad.Checked = false;
            checkBoxTropicanaSalad.Checked = false;

            // Знижка
            checkBoxDiscount.Checked = false;

            // Результати
            textBoxSubtotal.Clear();
            textBoxDiscount.Clear();
            textBoxTotal.Clear();
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void checkBoxCoffee_CheckedChanged(object sender, EventArgs e)
        {
            groupBoxCoffee.Enabled = checkBoxCoffee.Checked;

            if (!checkBoxCoffee.Checked)
            {
                checkBoxEspresso.Checked = false;
                checkBoxAmericano.Checked = false;
            }
            UpdateDrinkPrices();
        }

        private void checkBoxTea_CheckedChanged(object sender, EventArgs e)
        {
            groupBoxTea.Enabled = checkBoxTea.Checked;

            if (!checkBoxTea.Checked)
            {
                checkBoxBlackTea.Checked = false;
                checkBoxGreenTea.Checked = false;
            }
            UpdateDrinkPrices();
        }

        private void UpdateDrinkPrices()
        {
            decimal teaPrice = 0;
            decimal coffeePrice = 0;

            if (checkBoxTea.Checked)
            {
                if (checkBoxBlackTea.Checked)
                    teaPrice += 30;

                if (checkBoxGreenTea.Checked)
                    teaPrice += 35;
            }

            if (checkBoxCoffee.Checked)
            {
                if (checkBoxEspresso.Checked)
                    coffeePrice += 50;

                if (checkBoxAmericano.Checked)
                    coffeePrice += 60;
            }

            textBoxTeaPrice.Text = teaPrice.ToString("0.00") + " грн";
            textBoxCoffeePrice.Text = coffeePrice.ToString("0.00") + " грн";

            textBoxJuicePrice.Text = checkBoxJuice.Checked ? "40.00 грн" : "0.00 грн";
            textBoxWaterPrice.Text = checkBoxWater.Checked ? "25.00 грн" : "0.00 грн";
        }

        private void checkBoxBlackTea_CheckedChanged(object sender, EventArgs e)
        {
            UpdateDrinkPrices();
        }

        private void checkBoxGreenTea_CheckedChanged(object sender, EventArgs e)
        {
            UpdateDrinkPrices();
        }

        private void checkBoxEspresso_CheckedChanged(object sender, EventArgs e)
        {
            UpdateDrinkPrices();
        }

        private void checkBoxAmericano_CheckedChanged(object sender, EventArgs e)
        {
            UpdateDrinkPrices();
        }

        private void checkBoxJuice_CheckedChanged(object sender, EventArgs e)
        {
            UpdateDrinkPrices();
        }

        private void checkBoxWater_CheckedChanged(object sender, EventArgs e)
        {
            UpdateDrinkPrices();
        }
        private void UpdateFoodPrices()
        {
            decimal pizzaPrice = 0;
            decimal burgerPrice = 0;
            decimal saladPrice = 0;
            decimal soupPrice = 0;

            // Піца
            if (checkBoxPizza.Checked)
            {
                pizzaPrice = 150;

                if (checkBoxSausage.Checked) pizzaPrice += 20;
                if (checkBoxChicken.Checked) pizzaPrice += 20;
                if (checkBoxVegetables.Checked) pizzaPrice += 15;
                if (checkBoxMayo.Checked) pizzaPrice += 10;
                if (checkBoxKetchup.Checked) pizzaPrice += 10;
                if (checkBoxSpices.Checked) pizzaPrice += 5;
                if (checkBoxMushrooms.Checked) pizzaPrice += 15;
            }

            // Бургер
            if (checkBoxBurger.Checked)
            {
                burgerPrice = 120;

                if (checkBoxBeef.Checked) burgerPrice += 30;
                if (checkBoxPork.Checked) burgerPrice += 25;
                if (checkBoxCheese.Checked) burgerPrice += 15;
                if (checkBoxTomato.Checked) burgerPrice += 10;
                if (checkBoxCucumber.Checked) burgerPrice += 10;
                if (checkBoxOnion.Checked) burgerPrice += 5;
            }

            // Салати
            if (checkBoxSalad.Checked)
            {
                if (checkBoxVegetableSalad.Checked) saladPrice += 80;
                if (checkBoxCaesarSalad.Checked) saladPrice += 120;
                if (checkBoxTropicanaSalad.Checked) saladPrice += 110;
            }

            // Суп
            if (checkBoxSoup.Checked)
            {
                soupPrice = 90;
            }

            // Відображення цін
            textBoxPizzaPrice.Text = pizzaPrice.ToString("0.00") + " грн";
            textBoxBurgerPrice.Text = burgerPrice.ToString("0.00") + " грн";
            textBoxSaladPrice.Text = saladPrice.ToString("0.00") + " грн";
            textBoxSoupPrice.Text = soupPrice.ToString("0.00") + " грн";
        }

        private void checkBoxSausage_CheckedChanged(object sender, EventArgs e)
        {
            UpdateFoodPrices();
        }

        private void checkBoxChicken_CheckedChanged(object sender, EventArgs e)
        {
            UpdateFoodPrices();
        }

        private void checkBoxVegetables_CheckedChanged(object sender, EventArgs e)
        {
            UpdateFoodPrices();
        }

        private void checkBoxMayo_CheckedChanged(object sender, EventArgs e)
        {
            UpdateFoodPrices();
        }

        private void checkBoxKetchup_CheckedChanged(object sender, EventArgs e)
        {
            UpdateFoodPrices();
        }

        private void checkBoxSpices_CheckedChanged(object sender, EventArgs e)
        {
            UpdateFoodPrices();
        }

        private void checkBoxMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateFoodPrices();
        }

        private void checkBoxVegetableSalad_CheckedChanged(object sender, EventArgs e)
        {
            UpdateFoodPrices();
        }

        private void checkBoxCaesarSalad_CheckedChanged(object sender, EventArgs e)
        {
            UpdateFoodPrices();
        }

        private void checkBoxTropicanaSalad_CheckedChanged(object sender, EventArgs e)
        {
            UpdateFoodPrices();
        }

        private void checkBoxBeef_CheckedChanged(object sender, EventArgs e)
        {
            UpdateFoodPrices();
        }

        private void checkBoxPork_CheckedChanged(object sender, EventArgs e)
        {
            UpdateFoodPrices();
        }

        private void checkBoxCheese_CheckedChanged(object sender, EventArgs e)
        {
            UpdateFoodPrices();
        }

        private void checkBoxTomato_CheckedChanged(object sender, EventArgs e)
        {
            UpdateFoodPrices();
        }

        private void checkBoxCucumber_CheckedChanged(object sender, EventArgs e)
        {
            UpdateFoodPrices();
        }

        private void checkBoxOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateFoodPrices();
        }

        private void checkBoxSoup_CheckedChanged(object sender, EventArgs e)
        {
            UpdateFoodPrices();
        }

        private void checkBoxPizza_CheckedChanged(object sender, EventArgs e)
        {
            UpdateFoodPrices();
        }

        private void checkBoxBurger_CheckedChanged(object sender, EventArgs e)
        {
            UpdateFoodPrices();
        }

        private void checkBoxSalad_CheckedChanged(object sender, EventArgs e)
        {
            UpdateFoodPrices();
        }
    }
}
