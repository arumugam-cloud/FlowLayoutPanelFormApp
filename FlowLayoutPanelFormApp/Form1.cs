namespace FlowLayoutPanelFormApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int change = flowLayoutPanel1.VerticalScroll.Value + flowLayoutPanel1.VerticalScroll.SmallChange;
            flowLayoutPanel1.AutoScrollPosition = new Point(0, change);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int change = flowLayoutPanel1.VerticalScroll.Value - flowLayoutPanel1.VerticalScroll.SmallChange;
            flowLayoutPanel1.AutoScrollPosition = new Point(0, change);
        }
    }
}
