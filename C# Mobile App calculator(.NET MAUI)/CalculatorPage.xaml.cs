using System.Data;
using System;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;

namespace C__Mobile_App_calculator_.NET_MAUI_;

public partial class CalculatorPage : ContentPage
{
	public CalculatorPage()
	{
		InitializeComponent();
	}

    private void num1_Clicked(object sender, EventArgs e)
    {
        //Replace 0 with the first number entered
        if (displayLabel.Text[0] == '0' && displayLabel.Text.Length < 2)
        {
            displayLabel.Text = string.Empty;
            
        }
        displayLabel.Text += "1";
    }

    private void num2_Clicked(object sender, EventArgs e)
    {
        //Replace 0 with the first number entered
        if (displayLabel.Text[0] == '0' && displayLabel.Text.Length < 2)
        {
            displayLabel.Text = string.Empty;
        }
        displayLabel.Text += "2";
    }

    private void num3_Clicked(object sender, EventArgs e)
    {
        //Replace 0 with the first number entered
        if (displayLabel.Text[0] == '0' && displayLabel.Text.Length < 2)
        {
            displayLabel.Text = string.Empty;
        }
        displayLabel.Text += "3";

    }

    private void num0_Clicked(object sender, EventArgs e)
    {
        //avoid repeatition of Zeros on the screen
        if (displayLabel.Text[0] == '0')
        {
            displayLabel.Text = string.Empty;
        }
        displayLabel.Text += "0";

    }

    private void dot_Clicked(object sender, EventArgs e)
    {
        //if there is no digit entered after a maths symbol, add a zero before calculating decimals
        if (displayLabel.Text.Length > 0 && displayLabel.Text[displayLabel.Text.Length - 1] == '*')
        {
            displayLabel.Text = displayLabel.Text.Remove(displayLabel.Text.Length - 1) + "*0.";
        }
        else if(displayLabel.Text.Length > 0 && displayLabel.Text[displayLabel.Text.Length - 1] == '+')
        {
            displayLabel.Text = displayLabel.Text.Remove(displayLabel.Text.Length - 1) + "+0.";
        }
        else if (displayLabel.Text.Length > 0 && displayLabel.Text[displayLabel.Text.Length - 1] == '-')
        {
            displayLabel.Text = displayLabel.Text.Remove(displayLabel.Text.Length - 1) + "-0.";
        }
        else if (displayLabel.Text.Length > 0 && displayLabel.Text[displayLabel.Text.Length - 1] == '/')
        {
            displayLabel.Text = displayLabel.Text.Remove(displayLabel.Text.Length - 1) + "/0.";
        }
        else
        {
            displayLabel.Text += ".";
        }
    }

    private void delete_Clicked(object sender, EventArgs e)
    {
            //remove the desired input(s) on the screen and if the first number is removed, replace it with zero
            displayLabel.Text = displayLabel.Text.Remove(displayLabel.Text.Length - 1);
            if (displayLabel.Text.Length == 0)
            {
                displayLabel.Text = "0";
            }
    }

    private void subtract_Clicked(object sender, EventArgs e)
    {
        //Replace the symbol with the one entered to avoid repetition
        if (displayLabel.Text.Length > 0 && displayLabel.Text[displayLabel.Text.Length - 1] == '*')
        {
            displayLabel.Text = displayLabel.Text.Remove(displayLabel.Text.Length - 1) + '-';
        }
        else if (displayLabel.Text.Length > 0 && displayLabel.Text[displayLabel.Text.Length - 1] == '+')
        {
            displayLabel.Text = displayLabel.Text.Remove(displayLabel.Text.Length - 1) + '-';
        }
        else if (displayLabel.Text.Length > 0 && displayLabel.Text[displayLabel.Text.Length - 1] == '/')
        {
            displayLabel.Text = displayLabel.Text.Remove(displayLabel.Text.Length - 1) + '-';
        }
        else if (displayLabel.Text.Length > 0 && displayLabel.Text[displayLabel.Text.Length - 1] == '-')
        {
            displayLabel.Text = displayLabel.Text.Remove(displayLabel.Text.Length - 1) + '-';
        }
        else
        {
            displayLabel.Text += "-";
        }
    }

    private void num4_Clicked(object sender, EventArgs e)
    {
        //Replace 0 with the number entered but also cater for decimals
        if (displayLabel.Text[0] == '0' && displayLabel.Text.Length < 2)
        {
            displayLabel.Text = string.Empty;
        }
        displayLabel.Text += "4";

    }

    private void num5_Clicked(object sender, EventArgs e)
    {
        //Replace 0 with the number entered but also cater for decimals
        if (displayLabel.Text[0] == '0' && displayLabel.Text.Length < 2)
        {
            displayLabel.Text = string.Empty;
        }
        displayLabel.Text += "5";

    }

    private void num6_Clicked(object sender, EventArgs e)
    {
        //Replace 0 with the number entered but also cater for decimals
        if (displayLabel.Text[0] == '0' && displayLabel.Text.Length < 2)
        {
            displayLabel.Text = string.Empty;
        }   
        displayLabel.Text += "6";

    }

    private void multiply_Clicked(object sender, EventArgs e)
    {
        //Replace the symbol with the one entered to avoid repetition
        if (displayLabel.Text.Length > 0 && displayLabel.Text[displayLabel.Text.Length - 1] == '*')
        {
            displayLabel.Text = displayLabel.Text.Remove(displayLabel.Text.Length - 1) + '*';
        }
        else if (displayLabel.Text.Length > 0 && displayLabel.Text[displayLabel.Text.Length - 1] == '+')
        {
            displayLabel.Text = displayLabel.Text.Remove(displayLabel.Text.Length - 1) + '*';
        }
        else if (displayLabel.Text.Length > 0 && displayLabel.Text[displayLabel.Text.Length - 1] == '/')
        {
            displayLabel.Text = displayLabel.Text.Remove(displayLabel.Text.Length - 1) + '*';
        }
        else if (displayLabel.Text.Length > 0 && displayLabel.Text[displayLabel.Text.Length - 1] == '-')
        {
            displayLabel.Text = displayLabel.Text.Remove(displayLabel.Text.Length - 1) + '*';
        }
        else
        {
            displayLabel.Text += "*";
        }
    }

    private void num7_Clicked(object sender, EventArgs e)
    {
        //Replace 0 with the number entered but also cater for decimals
        if (displayLabel.Text[0] == '0' && displayLabel.Text.Length < 2)
        {
            displayLabel.Text = string.Empty;
        }
        displayLabel.Text += "7";

    }

    private void num8_Clicked(object sender, EventArgs e)
    {
        //Replace 0 with the number entered but also cater for decimals
        if (displayLabel.Text[0] == '0' && displayLabel.Text.Length < 2)
        {
            displayLabel.Text = string.Empty;
        }
        displayLabel.Text += "8";
    }

    private void num9_Clicked(object sender, EventArgs e)
    {
        //Replace 0 with the number entered but also cater for decimals
        if (displayLabel.Text[0] == '0' && displayLabel.Text.Length < 2)
        {
            displayLabel.Text = string.Empty;
        }
        displayLabel.Text += "9";

    }

    private void division_Clicked(object sender, EventArgs e)
    {
        //Replace the symbol with the one entered to avoid repetition
        if (displayLabel.Text.Length > 0 && displayLabel.Text[displayLabel.Text.Length - 1] == '*')
        {
            displayLabel.Text = displayLabel.Text.Remove(displayLabel.Text.Length - 1) + '/';
        }
        else if (displayLabel.Text.Length > 0 && displayLabel.Text[displayLabel.Text.Length - 1] == '+')
        {
            displayLabel.Text = displayLabel.Text.Remove(displayLabel.Text.Length - 1) + '/';
        }
        else if (displayLabel.Text.Length > 0 && displayLabel.Text[displayLabel.Text.Length - 1] == '/')
        {
            displayLabel.Text = displayLabel.Text.Remove(displayLabel.Text.Length - 1) + '/';
        }
        else if (displayLabel.Text.Length > 0 && displayLabel.Text[displayLabel.Text.Length - 1] == '-')
        {
            displayLabel.Text = displayLabel.Text.Remove(displayLabel.Text.Length - 1) + '/';
        }
        else
        {
            displayLabel.Text += "/";
        }
    }

    private void Xsquared_Clicked(object sender, EventArgs e)
    {
        try 
        {
            //variables used
            string result;
            double convertedResult;
            double squared;

            //get inputs results
            string text = displayLabel.Text;

            //use the maths signs to get the number that was entered after them
            char[] delimiters = { '+', '*', '-', '/' };
            string[] parts = text.Split(delimiters);

            if (parts.Length > 1)
            {
                //Get the value entered after the maths symbols and multiply itself
                result = parts[1].Trim();
                convertedResult = Convert.ToDouble(result);
                squared = convertedResult * convertedResult;
                displayLabel.Text = text.Replace(convertedResult.ToString(), "") + squared.ToString();
            }
            else
            {
                //multiply the value entered by itself
                double lastC = Convert.ToDouble(text);
                squared = lastC * lastC;
                displayLabel.Text = squared.ToString();
            }
        }
        catch (Exception ex)
        {
            //Throw an exception error in case there is any test case scenario I missed which might break the calculator :)
            displayLabel.Text = "Syntax Error";
        }
    }

    private void pi_Clicked(object sender, EventArgs e)
    {
        try
        {
            string result;
            double piResult;
            double convertedResult;

            //get the input expression
            string input = displayLabel.Text;

            //use the maths signs to get the number that was entered after them
            char[] delimiters = { '+', '*', '-', '/' };
            string[] parts = input.Split(delimiters);

            //populate the pi value if there are no delimiters
            if (displayLabel.Text[0] == '0')
            {
                displayLabel.Text = "3.14";
            }
            else if (parts.Length > 1)
            {
                //Get the value entered after the maths symbols and multiply it by pi
                result = parts[1].Trim();
                convertedResult = Convert.ToDouble(result);
                piResult = convertedResult * 3.14;
                displayLabel.Text = input.Replace(convertedResult.ToString(), "") + piResult.ToString();
            }
            else if (displayLabel.Text[0] != '0')
            {
                //multiply pi with the given value if there are no signs between
                double piMultiply = Convert.ToDouble(input);
                piResult = piMultiply * 3.14;
                displayLabel.Text = piResult.ToString("F2");
            }
        }
        catch (Exception ex)
        {
            //Throw an exception error in case there is any test case scenario I missed which might break the calculator :)
            displayLabel.Text = "Syntax Error";
        }
    }

    private void clear_Clicked(object sender, EventArgs e)
    {
        //clear the screen
        displayLabel.Text = string.Empty;
        displayLabel.Text = "0";
    }

    private void add_Clicked(object sender, EventArgs e)
    {
        //Replace the symbol with the one entered to avoid repetition
        if (displayLabel.Text.Length > 0 && displayLabel.Text[displayLabel.Text.Length - 1] == '*')
        {
            displayLabel.Text = displayLabel.Text.Remove(displayLabel.Text.Length - 1) + '+';
        }
        else if (displayLabel.Text.Length > 0 && displayLabel.Text[displayLabel.Text.Length - 1] == '+')
        {
            displayLabel.Text = displayLabel.Text.Remove(displayLabel.Text.Length - 1) + '+';
        }
        else if (displayLabel.Text.Length > 0 && displayLabel.Text[displayLabel.Text.Length - 1] == '/')
        {
            displayLabel.Text = displayLabel.Text.Remove(displayLabel.Text.Length - 1) + '+';
        }
        else if (displayLabel.Text.Length > 0 && displayLabel.Text[displayLabel.Text.Length - 1] == '-')
        {
            displayLabel.Text = displayLabel.Text.Remove(displayLabel.Text.Length - 1) + '+';
        }
        else
        {
            displayLabel.Text += "+";
        }
    }

    private void equal_Clicked(object sender, EventArgs e)
    {
        try
        {
            //get inputs results
            string results = displayLabel.Text;
            //to make sure the expression does not end give an error if it ends with a maths symbol. it gets ignored
            if (results.Length > 0 && results[results.Length - 1] == '*')
            {
                results = results.Remove(results.Length - 1);
            }
            else if (results.Length > 0 && results[results.Length - 1] == '+')
            {
                results = results.Remove(results.Length - 1);
            }
            else if (results.Length > 0 && results[results.Length - 1] == '/')
            {
                results = results.Remove(results.Length - 1);
            }
            else if (results.Length > 0 && results[results.Length - 1] == '-')
            {
                results = results.Remove(results.Length - 1);
            }

            //using the datatable to calculate the entered expression
            DataTable datatable = new DataTable();

            //allocate the results
            var textboxResults = datatable.Compute(results, string.Empty);

            //Display the final answer on the newline of the screen
            displayLabel.Text += Environment.NewLine + textboxResults.ToString();
        }
        catch (Exception ex)
        {
            //Throw an exception error in case there is any test case scenario I missed which might break the calculator :)
            displayLabel.Text = "Syntax Error";
        }
    }
}