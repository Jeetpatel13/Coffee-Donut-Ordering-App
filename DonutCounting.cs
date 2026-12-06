
namespace GLA_5
{
    public class DonutCounting : NumericUpDown
    {

        public DonutCounting()
        {
            Minimum = 1;
            Maximum = 24;

            Value = 1;

            ReadOnly = true;
            
        }
        public override void UpButton()
        {
            if (Value == 1)
            {
                Value = 6;
            }
            else if (Value == 6)
            {
                Value = 12;
            }
            else if(Value == 12)
            {
                Value = 24;
            }


        }

        public override void DownButton()
        {
            if (Value == 24)
            {
                Value = 12;
            }
            else if (Value == 12)
            {
                Value = 6;
            }
            else if (Value == 6)
            {
                Value = 1;
            }

        }
    }
}
