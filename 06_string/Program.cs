namespace _06_string
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Learn string data type in C-sharp");


            // string is immutable create krna ka baad wo change nhi hoti
            // string method new string return krta hn
            // ToUpper()
            // ToLower()
            // Replace(old,new)
            // Insert(index,value)
            // Substring(start_index,length)
            // Length

            String fullName = "Mansoor Ahmed";
            String upper = fullName.ToUpper();
            String lower = fullName.ToLower();
            Console.WriteLine($"Upper Case:{upper}");
            Console.WriteLine($"Lower Case:{lower}");
            Console.WriteLine($"Length of fullName:{fullName.Length}");

            String phoneNumber = "@92371/1942571";
            phoneNumber = phoneNumber.Replace("@", "+");
            phoneNumber = phoneNumber.Replace("/", "-");
            phoneNumber = phoneNumber.Replace("2", "5");
            phoneNumber = phoneNumber.Replace("9", "10");
            phoneNumber = phoneNumber.Replace("1", "11");
            phoneNumber = phoneNumber.Replace("1", "20");
            phoneNumber = phoneNumber.Replace("1", "200");
            phoneNumber = phoneNumber.Replace("1", "300");
            phoneNumber = phoneNumber.Replace("3", "400");
            phoneNumber = phoneNumber.Replace("4", "7");
            phoneNumber = phoneNumber.Replace("4", "12");
            phoneNumber = phoneNumber.Replace("4", "112");
            phoneNumber = phoneNumber.Replace("9", "122");
            phoneNumber = phoneNumber.Replace("5", "71");
            phoneNumber = phoneNumber.Replace("5", "2571");
            phoneNumber = phoneNumber.Replace("2", "2572");
            phoneNumber = phoneNumber.Replace("2", "2573");
            phoneNumber = phoneNumber.Replace("9", "2574");
            phoneNumber = phoneNumber.Replace("400", "23");









            Console.WriteLine(phoneNumber);

            String userName = fullName.Insert(0, "@");
            userName = userName.Insert(8, "-");
            userName = userName.Insert(2, "$");
            userName = userName.Insert(3, "!");
            userName = userName.Insert(4, "&");
            userName = userName.Insert(5, "%");
            userName = userName.Insert(6, "*");
            userName = userName.Insert(7, "M");
            userName = userName.Insert(8, "^");
            userName = userName.Insert(9, "$");
            userName = userName.Insert(10, "+");
            userName = userName.Insert(11, "-");
            userName = userName.Insert(12, ")");
            userName = userName.Insert(13, "(");
            userName = userName.Insert(14, "/");
            userName = userName.Insert(15, "-");
            userName = userName.Insert(15, "+");
            userName = userName.Insert(16, "T");
            userName = userName.Insert(17, "M");
            userName = userName.Insert(18, "N");
            userName = userName.Insert(19, "O");
            userName = userName.Insert(20, "O");
            userName = userName.Insert(21, "P");
            userName = userName.Insert(22, "A");
            userName = userName.Insert(23, "I");
            userName = userName.Insert(24, "Q");
            userName = userName.Insert(25, "Q");
            userName = userName.Insert(26, "B");
            userName = userName.Insert(27, "F");
            userName = userName.Insert(28, "L");
            userName = userName.Insert(29, "A");
            Console.WriteLine($"UserName:{userName}");

            String firstName = fullName.Substring(0, 7);
            String lastName = fullName.Substring(8, 5);
            Console.WriteLine($"firstName:{firstName}");
            Console.WriteLine($"lastName:{lastName}");
        }
    }
}
