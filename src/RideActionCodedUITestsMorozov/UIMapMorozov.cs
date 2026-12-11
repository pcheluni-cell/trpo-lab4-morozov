using Microsoft.VisualStudio.TestTools.UITesting;
using Microsoft.VisualStudio.TestTools.UITesting.WinControls;

namespace RideActionCodedUITestsMorozov
{
    public class UIMapMorozov
    {
        public WinWindow MainWindowMorozov
        {
            get
            {
                var window = new WinWindow();
                window.SearchProperties[WinWindow.PropertyNames.Name] =
                    "RIDE ACTION - расчет ремонта - Morozov";
                return window;
            }
        }

        private WinEdit FindEditMorozov(string controlName)
        {
            var edit = new WinEdit(MainWindowMorozov);
            edit.SearchProperties[UITestControl.PropertyNames.Name] = controlName;
            return edit;
        }

        public WinEdit ServiceCostMorozov => FindEditMorozov("txtServiceCostMorozov");
        public WinEdit PartPriceMorozov => FindEditMorozov("txtPartPriceMorozov");
        public WinEdit QuantityMorozov => FindEditMorozov("txtQuantityMorozov");
        public WinEdit TotalMorozov => FindEditMorozov("txtTotalMorozov");

        public WinButton CalculateButtonMorozov
        {
            get
            {
                var button = new WinButton(MainWindowMorozov);
                button.SearchProperties[UITestControl.PropertyNames.Name] =
                    "btnCalculateMorozov";
                return button;
            }
        }

        public void EnterOrderMorozov(string service, string part, string quantity)
        {
            EnterTextMorozov(ServiceCostMorozov, service);
            EnterTextMorozov(PartPriceMorozov, part);
            EnterTextMorozov(QuantityMorozov, quantity);
        }

        private static void EnterTextMorozov(WinEdit edit, string text)
        {
            edit.WaitForControlReady();
            Keyboard.SendKeys(edit, "^a");
            Keyboard.SendKeys(edit, text);
            if (edit.Text != text)
                throw new System.InvalidOperationException("Input readback: " + edit.Text + " != " + text);
        }

        public void ClickCalculateMorozov()
        {
            Keyboard.SendKeys(CalculateButtonMorozov, "{SPACE}");
            TotalMorozov.WaitForControlPropertyNotEqual(WinEdit.PropertyNames.Text, "", 2500);
        }
    }
}


