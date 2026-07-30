namespace DataTypeExplorer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string DisplayName = "Katherine Vail";
            string YearsAtCompany = "2";
            int ConvertedYears = Convert.ToInt32(YearsAtCompany);
            double HoursWorked = 30.5;
            bool AccountActive = true;
            DateTime AccountCreated = DateTime.Now;
            string EmployeeNumText = "1234567";
            int EmployeeNum = int.Parse(EmployeeNumText);
            string EmployeeNumDisplay = EmployeeNum.ToString();

            Console.WriteLine($"===Data Type Explorer===");
            Console.WriteLine();
            Console.WriteLine($"Display Name: {DisplayName}");
            Console.WriteLine($"Years at Company: {ConvertedYears}");
            Console.WriteLine($"Hours Worked: {HoursWorked}");
            Console.WriteLine($"Account Active: {AccountActive}");
            Console.WriteLine($"Account Created: {AccountCreated}");
            Console.WriteLine($"Employee Number: {EmployeeNum}");
            Console.WriteLine($"Employee Number (TextDisplay): {EmployeeNumDisplay}");
        }
    }
}
