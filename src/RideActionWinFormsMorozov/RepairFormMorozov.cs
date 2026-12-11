using System;
using System.Drawing;
using System.Windows.Forms;
using RideActionCoreMorozov;

namespace RideActionWinFormsMorozov
{
    public class RepairFormMorozov : Form
    {
        private readonly TextBox txtServiceCostMorozov = new TextBox();
        private readonly TextBox txtPartPriceMorozov = new TextBox();
        private readonly TextBox txtQuantityMorozov = new TextBox();
        private readonly Button btnCalculateMorozov = new Button();
        private readonly TextBox txtTotalMorozov = new TextBox();
        private readonly Label lblStatusMorozov = new Label();

        public RepairFormMorozov()
        {
            Text = "RIDE ACTION - расчет ремонта - Morozov";
            Name = "RepairFormMorozov";
            Width = 520;
            Height = 350;
            StartPosition = FormStartPosition.CenterScreen;

            AddLabel("Стоимость услуги, руб.", 30, 35);
            ConfigureEdit(txtServiceCostMorozov, "txtServiceCostMorozov", 250, 32);

            AddLabel("Цена детали, руб.", 30, 85);
            ConfigureEdit(txtPartPriceMorozov, "txtPartPriceMorozov", 250, 82);

            AddLabel("Количество деталей", 30, 135);
            ConfigureEdit(txtQuantityMorozov, "txtQuantityMorozov", 250, 132);

            btnCalculateMorozov.Name = "btnCalculateMorozov";
            btnCalculateMorozov.AccessibleName = "btnCalculateMorozov";
            btnCalculateMorozov.Text = "Рассчитать";
            btnCalculateMorozov.SetBounds(250, 180, 140, 34);
            btnCalculateMorozov.Click += CalculateMorozov;
            Controls.Add(btnCalculateMorozov);

            AddLabel("Итого, руб.", 30, 235);
            ConfigureEdit(txtTotalMorozov, "txtTotalMorozov", 250, 232);
            txtTotalMorozov.ReadOnly = true;

            lblStatusMorozov.Name = "lblStatusMorozov";
            lblStatusMorozov.AccessibleName = "lblStatusMorozov";
            lblStatusMorozov.AutoSize = true;
            lblStatusMorozov.SetBounds(30, 280, 440, 25);
            Controls.Add(lblStatusMorozov);
        }

        private void AddLabel(string text, int x, int y)
        {
            var label = new Label { Text = text, AutoSize = true };
            label.SetBounds(x, y, 200, 25);
            Controls.Add(label);
        }

        private void ConfigureEdit(TextBox box, string controlName, int x, int y)
        {
            box.Name = controlName;
            box.AccessibleName = controlName;
            box.SetBounds(x, y, 180, 27);
            Controls.Add(box);
        }

        private void CalculateMorozov(object sender, EventArgs e)
        {
            try
            {
                decimal serviceCost = decimal.Parse(txtServiceCostMorozov.Text);
                decimal partPrice = decimal.Parse(txtPartPriceMorozov.Text);
                int quantity = int.Parse(txtQuantityMorozov.Text);

                decimal total = RepairCalculatorMorozov.CalculateTotal(
                    serviceCost, partPrice, quantity);

                txtTotalMorozov.Text = total.ToString("0.##");
                lblStatusMorozov.Text = "Расчет выполнен";
            }
            catch (Exception ex)
            {
                txtTotalMorozov.Clear();
                lblStatusMorozov.Text = "Ошибка: " + ex.Message;
            }
        }
    }
}
