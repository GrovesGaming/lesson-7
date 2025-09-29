namespace lesson_7
{
    public partial class Form1 : Form
    { //global variables
        //intitalize the totalCost to 0 but it will be abdded to in program
        double totalCost = 0;
        //cost of entry for various age groups
        double senior = 10;
        double child = 8;
        double teen = 12;
        double adult = 15;
        public Form1()
        {
            InitializeComponent();
        }

        private void enterIfButton_Click(object sender, EventArgs e)
        {
            try
            {
                totalOutputLabel.Text = "";
                totalOutputLabel.Visible = true;
                //char is a single character input
                // we use the [0] so it reads only the first letter in 
                //case more chaeacters are entered
                char ageCode = codeTextBox.Text[0];
                int number = Convert.ToInt16(numberTextBox.Text);
                if (ageCode == 'c')
                    totalCost += child * number;
                //+= is how we add total cost
                else if (ageCode == 't')
                    totalCost += teen * number;
                else if (ageCode == 'a')
                    // if there are more then one line of code under an 
                    //if or else if, must add{}
                    totalCost += adult * number;
                else if (ageCode == 's')
                    totalCost += senior * number;
                else // this is for any other input
                    totalOutputLabel.Text = "invalid Entry";
                //clear the text boxes
                codeTextBox.Text = "";
                numberTextBox.Text = "";
            }//end of the try bracket

            catch
            {
                totalOutputLabel.Text = "Enter the number of people";
            }

        }

        private void enterSwitchButton_Click(object sender, EventArgs e)
        {
          try
            {
                totalOutputLabel.Text = "";
                totalOutputLabel.Visible = true;
                char ageCode = codeTextBox.Text[0];
                int number = Convert.ToInt16(numberTextBox.Text);
                //switch is another way to analzye decisions
                switch(ageCode)
                {
                    case 'c': // notice it is a full colon
                        totalCost += child * number;
                        break; // always end on a break
                        case 't':
                        totalCost += teen * number;
                        break;
                        case 'a': 
                        totalCost += adult * number;
                        break;
                        case 's':
                        totalCost += senior * number;
                        break;
                    default://like the final else
                        totalOutputLabel.Text = "invalid Entry";
                        break;
 
                }
                //clear the text boxes
                codeTextBox.Text = "";
                numberTextBox.Text = "";


            }//end of try
            catch
            {
                totalOutputLabel.Text = "Enter the number of people";
            }
            
        }

        private void completeOrderButton_Click(object sender, EventArgs e)
        {
            double totalWithTax = 1.13 * totalCost;
            totalOutputLabel.Text = "total Cost = $" + totalWithTax.ToString("F2");
            totalCost = 0;
        }
    }
}
