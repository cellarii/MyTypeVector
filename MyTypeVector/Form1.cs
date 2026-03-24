using System.Linq.Expressions;
using System.Windows.Forms.VisualStyles;

namespace MyTypeVector
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Calculate()
        {
            try
            {
                var x1 = int.Parse(txtX1.Text);
                var y1 = int.Parse(txtY1.Text);
                var z1 = int.Parse(txtZ1.Text);

                var x2 = int.Parse(txtX2.Text);
                var y2 = int.Parse(txtY2.Text);
                var z2 = int.Parse(txtZ2.Text);

                var firstVector = new Vector(x1, y1, z1);
                var secondVector = new Vector(x2, y2, z2);

                string result = "";

                switch (operations.Text)
                {
                    case "+":
                        result = (firstVector + secondVector).ToString();
                        break;
                    case "-":
                        result = (firstVector - secondVector).ToString();
                        break;
                    case "vector*":
                        result = Vector.vectorProduct(firstVector, secondVector).ToString();
                        break;
                    case "scalar*":
                        result = (firstVector * secondVector).ToString();
                        break;
                    case "length":
                        result = $"{firstVector.lengthVector()}, {secondVector.lengthVector()}";
                        break;
                    default:
                        txtResult.Text = "0";
                        break;
                }
                txtResult.Text = result;
            }
            catch (FormatException)
            {
            }
        }

        private void txtX1_TextChanged(object sender, EventArgs e)
        {
            Calculate();
        }

        private void txtY1_TextChanged(object sender, EventArgs e)
        {
            Calculate();
        }

        private void txtZ1_TextChanged(object sender, EventArgs e)
        {
            Calculate();
        }

        private void txtX2_TextChanged(object sender, EventArgs e)
        {
            Calculate();
        }

        private void txtY2_TextChanged(object sender, EventArgs e)
        {
            Calculate();
        }

        private void txtZ2_TextChanged(object sender, EventArgs e)
        {
            Calculate();
        }

        private void operations_SelectedIndexChanged(object sender, EventArgs e)
        {
            Calculate();
        }
    }
}
