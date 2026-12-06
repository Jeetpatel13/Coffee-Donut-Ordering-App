namespace GLA_5
{
    public class DisplayOrder : Control
    {
        public List<string> Lines = new List<string>();

        public DisplayOrder()
        {
            DoubleBuffered = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            

            g.DrawString("Coffee and Donuts", new Font("Arial", 14, FontStyle.Bold), Brushes.Orange, 10, 10);

       
            g.DrawLine(Pens.Black, 10, 60, Width - 10, 60);

            
            int y = 70;
            foreach (string line in Lines)
            {
                g.DrawString(line, Font, Brushes.Black, 10, y);
                y += 40;
            }
        }
    }
}
