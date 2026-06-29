//DEclare Enum for EmployeeType
enum EmployeeType
{
    Manager,
    Developer,
    Designer
}
//Struct for Employee
struct Employee
{
    public int id; //Field
    public string name;

}

//Interface
interface Ipayment
{
    public void pay();

}

//abstract class
abstract class Person
{
    public abstract void Work();
}

//Derive Class
class Developer: Person, Ipayment
{
    public void pay()
    {
        Console.WriteLine("Salary Paid Rs 50k");
    }
}

public override void Work()
    {
        Console.WriteLine("Developer is writing code");
    }

    //Sealed Class
    public sealed class Company
{
    public void Show()
    {
        Console.WriteLine("This is swaled class");
    }
}
class program
{
    public static void Main()
    {
        Employee employee;

        employee.id=101;
        employee.name = "Raju";

        Console.WriteLine($"Employee Id is (employee.id) and Name is {employee.Name}");

         //Enum
         EmployeeType employeeType= Employee.Developer;
         Console.Writeline("Employee Type:"+ employeeType;


         //Abstract class
         Developer dev=.name.Developer
         dev.Work();
         dev.pay();

         //Sealed class
         Company company= new Company();
         company.Show();

         Console.WriteLine("Program has been terminated");

    }
}
}
}