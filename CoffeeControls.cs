
using System.ComponentModel;

namespace GLA_5
{
    public partial class CoffeeControls : UserControl
    {

        public CoffeeControls()
        {
            InitializeComponent();

            cboSize.Items.Add("Small");
            cboSize.Items.Add("Medium");
            cboSize.Items.Add("Large");
            cboSize.SelectedIndex = 0;

        }

        [Category("Coffee")]
        [Description("Size of the coffee: Small, Medium, or Large.")]
        [DefaultValue("Small")]
        public string CoffeeSize
        {
            get { return cboSize.Text; }
            set
            {
                cboSize.Text = value;
            }
        }

        [Category("Coffee")]
        [Description("Number of Cream packs")]
        [DefaultValue(0)]
        public int Cream
        {
            get { return (int)numCream.Value; }   
            set 
            {
                numCream.Value = value;
            }       
        }



        [Category("Coffee")]
        [Description("Number of Sugar packs")]
        [DefaultValue(0)]
        public int Sugar
        {
            get { return (int)numSugar.Value; }   
            set 
            {
                numSugar.Value = value; 
            }      
        }



        [Category("Coffee")]
        [Description("Need Whipped or Not")]
        [DefaultValue(0)]
        public bool Whipped
        {
            get { return WhippedCream.Checked; }
            set
            {
                WhippedCream.Checked = value;
            }
        }



    }
}
