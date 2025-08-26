// See https://aka.ms/new-console-template for more information

#region General Methods
void WelcomeApp(string welcomeapp)
{
    Console.Clear();
    Console.WriteLine("*******************************");
    Console.WriteLine(welcomeapp);
    Console.WriteLine("*******************************");
}

void PrintMessage(string message)
{
    Console.WriteLine("-------------------------------");
    Console.WriteLine(message);
    Console.WriteLine("-------------------------------");
}

bool ReadNumber(string filledName, out double number)
{
    Console.WriteLine($"Please enter {filledName}");
    bool bIsConverted = true;
    bIsConverted = double.TryParse(Console.ReadLine(), out number);
    if (!bIsConverted)
    {
        PrintMessage("PLease enter valid number");
        return false;
    }
    return true;
}

bool ReadIntegerNumber(string filledName, out int number)
{
    Console.WriteLine($"Please enter {filledName}");
    bool bIsConverted = true;
    bIsConverted = int.TryParse(Console.ReadLine(), out number);
    if (!bIsConverted)
    {
        PrintMessage("PLease enter valid number");
        return false;
    }
    return true;
}

bool ReadDecimalNumber(string filledName, out decimal number)
{
    Console.WriteLine($"Please enter {filledName}");
    bool bIsConverted = true;
    bIsConverted = Decimal.TryParse(Console.ReadLine(), out number);
    if (!bIsConverted)
    {
        PrintMessage("PLease enter valid number");
        return false;
    }
    return true;
}


string ReadString(string filledName)
{
    Console.WriteLine($"Please enter {filledName}");
    return Console.ReadLine();
}

bool ReadQuestion(string fieldName, out string charchter)
{
    PrintMessage($"Please enter {fieldName} y=yes n=no");
    charchter = Console.ReadLine();
    if (charchter.Length > 1)
    {
        PrintMessage("Please enter a valid char");
        return false;
    }
    if (charchter != "y" && charchter != "n")
    {
        PrintMessage("Please enter a valid char");
        return false;
    }
    return true;
}
#endregion

#region Apps Methods

#region Basics 
string ReadName()
{
    WelcomeApp("welcome to this app");
    Console.WriteLine("please enter your name");
    string name = Console.ReadLine();
    return name;
}

void PrintName(string name)
{

    Console.WriteLine("Your Name is : ");
    PrintMessage(name);

}

void Add()
{
    WelcomeApp("Welcome to sum 2 numbers app");
    double dFirstNumber = 0;
    if (!ReadNumber("First Number", out dFirstNumber))
        return;
    double dSecondNumber = 0;
    if (!ReadNumber("Second Number", out dSecondNumber))
        return;
    PrintMessage($"the sumation of 2 numbers = {dFirstNumber + dSecondNumber}");
}

void Average()
{
    WelcomeApp("Welcome To Average of 3 Numbers App");
    double dFirstNumber = 0;
    if (!ReadNumber("First Number", out dFirstNumber))
        return;
    double dSecondNumber = 0;
    if (!ReadNumber("Second Number", out dSecondNumber))
        return;
    double dThirdNumber = 0;
    if (!ReadNumber("Second Number", out dThirdNumber))
        return;
    PrintMessage($"the average of 3 numbers = {(dFirstNumber + dSecondNumber + dThirdNumber) / 3}");
}

void AreaOfReactangle()
{
    WelcomeApp("Welcome to Area of Rectangle app");
    double dHeight = 0;
    if (!ReadNumber("Height", out dHeight))
        return;
    double dLength = 0;
    if (!ReadNumber("Length", out dLength))
        return;
    PrintMessage($"Area = {dHeight * dLength}");
}

void AreaOfTriangle()
{
    WelcomeApp("Welcome to Area of Triangle app");
    double dBase = 0;
    if (!ReadNumber("Base", out dBase))
        return;
    double dHeight = 0;
    if (!ReadNumber("Height", out dHeight))
        return;
    PrintMessage($"Area = {(dBase / 2) * dHeight}");
}

void AreaOfCircle()
{
    WelcomeApp("Welcome to Area of Circle app");
    double dDiameter = 0;
    if (!ReadNumber("Diameter", out dDiameter))
        return;
    PrintMessage($"Area = {(3.14 * 4) / (dDiameter * dDiameter)}");
}

void PrintInfo()
{
    WelcomeApp("Welcome to Print full name app");
    PrintMessage($"""
        My name is {ReadString("your Name")} 
        Working as {ReadString("your Title")} at {ReadString("your Company Name")}
        """);
}

void HalfNumber()
{
    WelcomeApp("WElcome to half number app");
    double dNumber = 0;
    if (!ReadNumber("Number to half", out dNumber))
        return;
    PrintMessage($"your Number after operation = {dNumber / 2}");

}

void Swap2Numbers()
{
    WelcomeApp("Welcome to Swap numbers app");
    int nFirstNumber1 = 0;
    if (!ReadIntegerNumber("First Number", out nFirstNumber1))
        return;
    int nSecondNumber2 = 0;
    if (!ReadIntegerNumber("Second Number", out nSecondNumber2))
        return;
    int ntemp = 0;
    ntemp = nFirstNumber1;
    nFirstNumber1 = nSecondNumber2;
    nSecondNumber2 = ntemp;
    PrintMessage($"""
        First Number = {nFirstNumber1}
        Second Number =  {nSecondNumber2}
        """);
}
#endregion

#region Condition

void PassOrFail()
{
    WelcomeApp("Welcome to pass or fail app");
    double dDegree = 0;
    if (!ReadNumber("your degree", out dDegree))
        return;
    string sStatus = (dDegree < 50) ? "you are failed" : "you are passed";
    PrintMessage(sStatus);
}

void CanEnterCollege()
{
    WelcomeApp("Welcome to Can Enter College App");
    double dnumber = 0;
    string sChoice = "";
    if (!ReadNumber("Your Grade", out dnumber))
        return;
    if (dnumber >= 90)
    {
        PrintMessage("Accepted");
        return;
    }
    if (!ReadQuestion("if you can pay", out sChoice))
        return;
    if (sChoice == "y")
        PrintMessage("Accepted");
    else
        PrintMessage("Rejected");
}

void OddOrEven()
{
    WelcomeApp("Welcome to odd or even number");
    int number = 0;
    if (!ReadIntegerNumber("number", out number))
        return;
    string sResult = (number % 2 == 0) ? "Even Number" : "Odd Number";
    PrintMessage(sResult);
    //if (number % 2 == 0)
    //    PrintMessage("Even Number");
    //else
    //    PrintMessage("Odd Number");
}

void CenturyOfTheYear()
{
    WelcomeApp("Welcome to Century of the Year number");
    int nYears = 0;
    if (!ReadIntegerNumber("number of years", out nYears))
        return;
    if (nYears % 100 == 0)
        PrintMessage($"the Centure is : {nYears / 100}");
    else
        PrintMessage($"the Centure is : {(nYears / 100) + 1}");
}

void ValidatePercentage()
{
    WelcomeApp("Welcome to Validate Percentage number");
    double dPercentage = 0;
    if (!ReadNumber("Percentage", out dPercentage))
        return;
    string sResult = (dPercentage >= 0 && dPercentage <= 100) ? "Valid Percentage" : "Invalid Percentage";
    PrintMessage(sResult);
}

void WhichIsGreater()
{
    WelcomeApp("Welcome to Which greater number");
    int nFirstNumber = 0;
    if (!ReadIntegerNumber("Fisrt Number", out nFirstNumber))
        return;
    int nSecondNumber = 0;
    if (!ReadIntegerNumber("Second Number", out nSecondNumber))
        return;
    //string sResult = (nFirstNumber > nSecondNumber) ? "the first number greater than second number" : "the second number greater than first number";
    //PrintMessage(sResult);
    if (nFirstNumber == nSecondNumber)
    {
        PrintMessage("Please enter different numbers");
        return;
    }
    else if (nFirstNumber > nSecondNumber)
        PrintMessage("the first number greater than second number");
    else
        PrintMessage("the second number greater than first number");
}

void Compare3Numbers()
{
    WelcomeApp("Welcome to Compare 3 Numbers");
    int nFirstNumber = 0;
    if (!ReadIntegerNumber("Fisrt Number", out nFirstNumber))
        return;
    int nSecondNumber = 0;
    if (!ReadIntegerNumber("Second Number", out nSecondNumber))
        return;
    int nThirdNumber = 0;
    if (!ReadIntegerNumber("Third Number", out nThirdNumber))
        return;
    if ((nFirstNumber > nSecondNumber) && (nFirstNumber > nThirdNumber))
        PrintMessage("the first number greater than second number and third number");
    if ((nSecondNumber > nFirstNumber) && (nSecondNumber > nThirdNumber))
        PrintMessage("the second number greater than first number and third number");
    if ((nThirdNumber > nFirstNumber) && (nThirdNumber > nSecondNumber))
        PrintMessage("the third number greater than first number and second number");
}

void SalesSalary()
{
    WelcomeApp("Welcome to Sales Salary app");
    decimal dFixesSalary = 0;
    if (!ReadDecimalNumber("Fixed Salary", out dFixesSalary))
        return;
    decimal dTotalSales = 0;
    if (!ReadDecimalNumber("Total Sales", out dTotalSales))
        return;
    decimal dCommission = 0;
    if (dTotalSales >= 500000)
        dCommission = 0.01m;
    else if (dTotalSales >= 100000)
        dCommission = 0.02m;
    else if (dTotalSales >= 50000)
        dCommission = 0.03m;
    decimal dTotalSalary = dFixesSalary + (dCommission * dTotalSales);
    PrintMessage($"Sales Salary is : {dTotalSalary}");
}
#endregion

#region Loops
void PrintSumFrom1To99()
{
    WelcomeApp("Welcome to Sum from 1 to 99 app");
    int nSum = 0;
    for (int i = 0; i <= 99; i++)
        nSum += i;
    PrintMessage($"the summation is : {nSum}");
} 

void MultiplyFromOneToOn()
{
    WelcomeApp("Welcome to Multiply from 1 to n app");
    int nMaxNumber = 0;
    if (!ReadIntegerNumber("Max Number", out nMaxNumber))
        return;
    int nMul = 1;
    for (int i = 1; i <= nMaxNumber; i++)
        nMul *= i;
    PrintMessage($"the Multiplcation is : {nMul}");
}

void SumFromNToOne()
{
    WelcomeApp("Welcome to sum from N to 1 app");
    int nMaxNumber = 0;
    if (!ReadIntegerNumber("Max Number", out nMaxNumber))
        return;
    int nSum = 0;
    int nUserChoice = 0;
    int count = nMaxNumber;
    while(count >= 1)
    {
        if(!ReadIntegerNumber("number" , out nUserChoice))
            return;
        nSum += nUserChoice;
        count--;
    }
    PrintMessage($"the summation is : {nSum}");
}

void MaxOfUserInput()
{
    WelcomeApp("Welcome to max user app");
    int nNumberOfInputs = 0;
    if(!ReadIntegerNumber("Numer of your inputs" , out nNumberOfInputs))
        return;
    int nMaxNumber = 0;
    int nUserInput = 0;
    for(int i = 0; i < nNumberOfInputs; i++)
    {
        if(!ReadIntegerNumber("Number" , out nUserInput))
            return;
        if (i == 0)
            nMaxNumber = nUserInput;
        if(nMaxNumber <  nUserInput)
            nMaxNumber = nUserInput;
    }
    PrintMessage($"The Max Number = {nMaxNumber}");
}


#endregion

#endregion

void MainProgram()
{
    string cUserChoice = "";
    bool bChecked = true;
    while (bChecked)
    {
        WelcomeApp("Welcome to problem solving app");
        PrintMessage("Please enter your Program ");
        PrintMessage("""
        1 - Print your name
        2 - Add 2 numbers 
        3 - Average of 3 numbers
        4 - Area of Rectangle
        5 - Area of Triangle
        6 - Area of Circle Through Diameter
        7 - Print your Information
        8 - Half Number
        9 - Swap Numbers
        10 - Pass or Fail
        11 - Can Enter College
        12 - Even or Odd Number
        13 - Century of the Year
        14 - Validation of Percentage
        15 - Which Greater Number
        16 - Compare 3 Numbers
        17 - Sales Salary
        18 - Sum from 1 to 99
        19 - Multiplcation from 1 to n
        20 - sum from N to 1
        21 - Max Number Of Inputs
        """);
        int number = 0;
        if (!ReadIntegerNumber("Your Choice", out number))
            return;
        SelectChoice(number);
        if(!ReadQuestion("to continue" , out cUserChoice))
            return;
        bChecked = (cUserChoice == "y");
    }
}

void SelectChoice(int nUserChoice)
{
    switch (nUserChoice)
    {
        case 1:
            {
                string name = ReadName();
                PrintName(name);
                break;
            }
        case 2:
            {
                Add();
                break;
            }
        case 3:
            {
                Average();
                break;
            }
        case 4:
            {
                AreaOfReactangle();
                break;
            }
        case 5:
            {
                AreaOfTriangle();
                break;
            }
        case 6:
            {
                AreaOfCircle();
                break;
            }
        case 7:
            {
                PrintInfo();
                break;
            }
        case 8:
            {
                HalfNumber();
                break;
            }
        case 9:
            {
                Swap2Numbers();
                break;
            }
        case 10:
            {
                PassOrFail();
                break;
            }
        case 11:
            {
                CanEnterCollege();
                break;
            }
        case 12:
            {
                OddOrEven();
                break;
            }
        case 13:
            {
                CenturyOfTheYear();
                break;
            }
        case 14:
            {
                ValidatePercentage();
                break;
            }
        case 15:
            {
                WhichIsGreater();
                break;
            }
        case 16:
            {
                Compare3Numbers();
                break;
            }
        case 17:
            {
                SalesSalary();
                break;
            }
            case 18:
            {
                PrintSumFrom1To99();
                break;
            }
            case 19:
            {
                MultiplyFromOneToOn();
                break;
            }
            case 20:
            {
                SumFromNToOne();
                break;
            }
            case 21:
            {
                MaxOfUserInput();
                break;
            }
        default:
            {
                PrintMessage("Please enter number between those numbers ");
                break;
            }
    }
}

MainProgram();