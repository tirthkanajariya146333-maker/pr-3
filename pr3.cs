
using System;
using System.Collections.Generic;

namespace Practical_3
{
internal class Program
{
static void Main(string[] args)
{	int ch;
List<Expense> expenses = new List<Expense>();

do
{
Console.WriteLine("\n===== Expense Tracker ====="); Console.WriteLine("1. Add Expense");
Console.WriteLine("2. View All Expenses"); Console.WriteLine("3. View Total Expenses"); Console.WriteLine("4. Exit");
Console.Write("Enter your choice: ");

try	{
ch = Convert.ToInt32(Console.ReadLine());
}	catch
{
Console.WriteLine("Invalid input! Please enter a number.");	ch = 0;
}



try
switch (ch)
{	case 1:

{
Expense exp = new Expense();	exp.accDetails();
expenses.Add(exp);
Console.WriteLine("Expense added successfully!");
}
catch (Exception ex)
{
Console.WriteLine("Error: " + ex.Message);	} break;
case 2:
Console.WriteLine("\nAll Expenses:");

if (expenses.Count == 0)
{
Console.WriteLine("No expenses found.");
}	else
{
foreach (Expense e in expenses)
{


break;
e.displaydet();
}	}
case 3:	double total = 0; foreach (Expense e in expenses)
{
total += e.amt;
}

Console.WriteLine("Total Expenses: " + total);	break; case 4:
Console.WriteLine("Exiting... THANK YOU");	break; default:
Console.WriteLine("Invalid choice. Please try again.");	break;
}

} while (ch != 4);
}
}
class Expense
{
public int expId;	public string category; public double amt;		public string paymentmode;  public DateTime expDate;

// Method 1
public void accDetails()
{
Console.Write("Enter Expense Id: ");	expId =
Convert.ToInt32(Console.ReadLine());	Console.Write("Enter Expense Category: ");	category = Console.ReadLine();

Console.Write("Enter Expense Amount: ");	amt = Convert.ToDouble(Console.ReadLine());

// Throw exception for invalid amount	if (amt <= 0)
{
throw new Exception("Amount must be greater than zero.");
}

Console.Write("Enter Payment Mode (Cash/UPI/Card): ");	paymentmode = Console.ReadLine();

expDate = DateTime.Now;
}

// Method 2
public void displaydet()
{
Console.WriteLine("	");
Console.WriteLine("Expense Id		: " + expId); Console.WriteLine("Category	: " + category); Console.WriteLine("Amount	 : " + amt);
Console.WriteLine("Payment Mode : " + paymentmode); Console.WriteLine("Expense Date : " + expDate);
Console.WriteLine("	");

}

}

}