namespace GLA_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        private void btnDonut_Click(object sender, EventArgs e)
        {
            DonutCounting Donut = new DonutCounting();
            ControlDisplay.Controls.Add(Donut);

        }

        private void btnCoffee_Click(object sender, EventArgs e)
        {
            CoffeeControls Coffee = new CoffeeControls();
            ControlDisplay.Controls.Add(Coffee);
        }

        private void tmrDisplay(object sender, EventArgs e)
        {
            UpdateDisplay();
            orderDisplay.Invalidate();
        }

        private void UpdateDisplay()
        {
            orderDisplay.Lines.Clear();

            foreach(Control control in ControlDisplay.Controls)
            {
                if(control is CoffeeControls )
                {
                    CoffeeControls c = (CoffeeControls)control;
                    orderDisplay.Lines.Add("Coffee");
                    orderDisplay.Lines.Add("  • Size : " + c.CoffeeSize.ToString());
                    orderDisplay.Lines.Add("  • Cream : " + c.Cream);
                    orderDisplay.Lines.Add("  • Sugar : " + c.Sugar);
                    if (c.Whipped)
                    {
                        orderDisplay.Lines.Add("  • Whipped Cream");
                    }
                }
                else if(control is DonutCounting)
                {
                    DonutCounting d = (DonutCounting)control;
                    orderDisplay.Lines.Add("Donuts");
                    orderDisplay.Lines.Add("  • Amount : " + d.Value);

                }
            }
            
        }
    }
}
