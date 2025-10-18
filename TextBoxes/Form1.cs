using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TextBoxes
{
    public partial class Form1 : Form
    {
        int x = 20; // Start x point for textboxes.
        int y = 100; // Start y point for textboxes.
        int row, column; // number of rows and columns (Currently they are null)
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Check if the column number is even, then we start the operation.
            // In this method we are not using any Array
            
            if (Convert.ToInt32(textBox2.Text)%2 == 0)
            {
                // if the column number is even, the we are initializing the "row" and "column" variable.
                // This is because we will need to go call each Textbox in a loop
                row = Convert.ToInt32(textBox1.Text);
                column = Convert.ToInt32(textBox2.Text);
         
                for (int i = 0; i < row; i++) // Loop for rows
                {
                    for (int j = 0; j < column; j++) // Loop for columns
                    {
                        // make object from TextBox Class
                        TextBox tb = new TextBox();
                        // we name the textbox based on the variables "i" and "j". This is because later we want to know which textbox have what name.
                        // The names will be like : i=0, j=0 => "tb00"  i=0, j=1 => "tb01"  i=0, j=2 => "tb02"   etc
                        tb.Name = $"tb{i}{j}";
                        // Set the properties....
                        tb.Text = "";
                        tb.Font = new Font("Arial", 20);
                        tb.Location = new Point(x, y);
                        tb.Width = 50;
                        // Add to the form Container
                        this.Controls.Add(tb);
                        // Increase the X by 80. This is because we want 80 pixels space between each textbox in the row
                        x += 80;
                    }
                    // Here a row of textboxes is created already. Now we want a new row.
                    // Therefore, we are restarting the X value and increase the Y. Because we want to come back at the begining of the second row 
                    // And continue creating
                    y += 60;
                    x = 20;
                }
                // Creat the button that swaps the values
                Button btn = new Button();
                btn.Text = "Swap";
                btn.Font = new Font("Arial", 25);
                btn.Height = 50;
                btn.Dock = DockStyle.Bottom;
                // Add the click even to the button. We are saying the created button to what to do when it is clicked.
                btn.Click += button2_Click;
                this.Controls.Add(btn);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Swapping the values of each textbox by using "row" and "column" variable.
            // We are directy calling the textbox in Controls of the form.
            // The second loop will not increasing by 1. This is because we want to check each pair. Therefore, when the j is 0,
            // we are taking the 0 th  textbox value and 1th textbox value and then swap them. Then the j will be 2 and we will take 2th textbox value and the 3th textbox value.
            // Note that in the example above, the index is from zero.
            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < column; j+=2)
                {
                    // We are getting a value from "j"th textbox for example "tb01" when the i=0 and j=1
                    string val1 = this.Controls[$"tb{i}{j}"].Text;
                    // We are getting a value from the textbox next to the previouse one. basically we are getting the value from each pair of textboxes.
                    string val2 = this.Controls[$"tb{i}{j+1}"].Text;
                    // Swap the values.
                    this.Controls[$"tb{i}{j + 1}"].Text = val1;
                    this.Controls[$"tb{i}{j}"].Text = val2;
                }
            }
        }
    }
}

//string thenameoftb = "tb12";
//string nameTb= this.Controls[thenameoftb].Text;
//MessageBox.Show(nameTb);
