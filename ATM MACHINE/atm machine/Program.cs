using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication8
{
    class Program
    {
        static void Main(string[] args)
        {
            //Console.BackgroundColor = ConsoleColor.Blue;



            int amount = 0, depo = 0, withdraw = 0, pin2 = 0;

            int choice, pin = 0, x = 0;
            //Variables to store customer information while creating account
            string cust_name = "";
            string cust_account_type = "";
            string cust_father_name = "";
            string cust_mother_name = "";
            string cust_cnic = "";
            string cust_email = "";
            string cust_source_income = "";
            string cust_kin = "";
            bool account_holder = false;

            string account_type = "";
            string name = "";
            string father = "";
            string mother = "";
            string cnic = "";
            string cell = "";
            string email = "";
            string income = "";
            string namee = "";



            //Console.WriteLine("\t\t\t\t__ ");
            //Console.WriteLine("\t\t\t\tWELCOME TO laiba ATM BANK ");
            //Console.WriteLine("\t\t\t\t___");
            Console.WriteLine("WELCOME TO ZAIN ATM BANK");
            Console.WriteLine();
            Console.WriteLine();
            //Console.WriteLine("\t \t This is the online portal of digital banking service! How may we help you?");
            //Console.WriteLine();
            //Console.WriteLine("\t \t We are here to facilitate you for your financial management in this current pandemic !");
            Console.WriteLine(" This is the online portal of digital banking service!");
            Console.WriteLine(" We are here to facilitate you for your financial management in this current pandemic !");


            Console.WriteLine("\t\t\t\t__");
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();

            Console.WriteLine("Enter your CNIC");
            string cnic_p = Console.ReadLine();

            string batchperiod = cnic_p;
            string BatchInPath = @"D:\";
            IEnumerable<string> fileList = Directory.EnumerateFiles(BatchInPath);
            var CurrentBatchName = (from file in fileList
                                    let fileName = Path.GetFileName(file)
                                    where fileName.Contains(batchperiod)
                                    select fileName).FirstOrDefault();

            string account_details = @"D:\" + CurrentBatchName;



            while (true)
            {
                if (File.Exists(account_details))
                {
                    account_holder = true;
                    // create reader & open file
                    TextReader tr = new StreamReader(account_details);

                    // read lines of text
                    cust_account_type = tr.ReadLine();
                    pin = Convert.ToInt32(tr.ReadLine());
                    cust_name = tr.ReadLine();
                    cust_father_name = tr.ReadLine();
                    cust_mother_name = tr.ReadLine();
                    cust_cnic = tr.ReadLine();
                    cust_email = tr.ReadLine();
                    cust_source_income = tr.ReadLine();
                    cust_kin = tr.ReadLine();
                    depo = Convert.ToInt32(tr.ReadLine());

                    // close the stream
                    tr.Close();
                    Console.WriteLine(cust_name + " WELCOME TO DIGITAL BANK ATM SERVICE\n");
                }


                //Console.WriteLine("WELCOME TO DIGITAL BANK ATM SERVICE\n");
                Console.Beep(1300, 1000);
                Console.WriteLine("\t\t\t\t__");
                Console.WriteLine();

                if (account_holder)
                {
                    Console.WriteLine("\t\t\t\t1. Current Balance\n");

                    Console.WriteLine("\t\t\t\t2. Withdraw \n");

                    Console.WriteLine("\t\t\t\t3. Deposit \n");

                    Console.WriteLine("\t\t\t\t5. Cancel \n");

                    Console.WriteLine("\t\t\t\t6. Bill Payment \n");

                }
                else
                {
                    Console.WriteLine("\t\t\t\t4. Open Account\n");
                    Console.WriteLine("\t\t\t\t5. Cancel \n");
                }







                Console.WriteLine("\t\t\t\t__");



                Console.WriteLine("\t\t\t\tENTER YOUR CHOICE : ");

                choice = int.Parse(Console.ReadLine());


                switch (choice)
                {

                    case 1:
                        Console.WriteLine("Kindly enter your pin code.");
                        pin2 = Convert.ToInt32(Console.ReadLine());
                        if (pin2 == pin)
                        {
                            Console.WriteLine("\n YOUR CURRENT BALANCE IS Rs :  " + depo);
                        }

                        else
                        {
                            Console.WriteLine("\t\t\t\txxxx Invalid pin code. xxxx");

                        }
                        break;

                    case 2:
                        Console.WriteLine("Kindly enter your pin code.");
                        pin2 = Convert.ToInt32(Console.ReadLine());
                        if (pin2 == pin)
                        {
                            Console.WriteLine("\n ENTER THE WITHDRAW AMOUNT : ");

                            Console.Beep(300, 400);

                            withdraw = int.Parse(Console.ReadLine());
                            //if (withdraw <= 99)
                            //{

                            //    Console.WriteLine("\n PLEASE ENTER THE AMOUNT ABOVE 100");

                            //}
                            if (withdraw % 100 != 0)
                            {
                                Console.WriteLine("\n PLEASE ENTER THE AMOUNT IN MULTIPLES OF 100");
                            }

                            else if (withdraw > depo)
                            {
                                Console.WriteLine("Sorry ! Insuficient balance.");

                            }

                            else if (withdraw > 100)
                            {

                                depo = depo - withdraw;
                                string fullpath = @"D:\" + cust_cnic + ".txt";
                                Directory.CreateDirectory(Path.GetDirectoryName(fullpath));
                                TextWriter tw = new StreamWriter(fullpath);

                                // write lines of text to the file
                                tw.WriteLine(cust_account_type);
                                tw.WriteLine(pin);
                                tw.WriteLine(cust_name);
                                tw.WriteLine(cust_father_name);
                                tw.WriteLine(cust_mother_name);
                                tw.WriteLine(cust_cnic);
                                tw.WriteLine(cust_email);
                                tw.WriteLine(cust_source_income);
                                tw.WriteLine(cust_kin);
                                tw.WriteLine(depo);

                                // close the stream     
                                tw.Close();
                                Console.WriteLine(amount);
                                Console.WriteLine("\n\n PLEASE COLLECT YOUR CASH");
                                Console.WriteLine("COLLECT YOUR CASH");
                                Console.WriteLine("\n CURRENT BALANCE IS Rs : " + depo);
                                Console.Beep(2000, 2000);
                            }

                        }
                        else
                        {
                            Console.WriteLine("xxx INVALID PIN xxx");

                        }
                        break;

                    case 3:
                        Console.WriteLine("Kindly enter your pin code.");
                        pin2 = Convert.ToInt32(Console.ReadLine());
                        if (pin2 == pin)
                        {
                            Console.WriteLine("\n ENTER THE DEPOSIT AMOUNT");

                            amount = int.Parse(Console.ReadLine());

                            depo = amount + depo;

                            string fullpath = @"D:\" + cust_cnic + ".txt";
                            Directory.CreateDirectory(Path.GetDirectoryName(fullpath));
                            TextWriter tw = new StreamWriter(fullpath);

                            // write lines of text to the file
                            tw.WriteLine(cust_account_type);
                            tw.WriteLine(pin);
                            tw.WriteLine(cust_name);
                            tw.WriteLine(cust_father_name);
                            tw.WriteLine(cust_mother_name);
                            tw.WriteLine(cust_cnic);
                            tw.WriteLine(cust_email);
                            tw.WriteLine(cust_source_income);
                            tw.WriteLine(cust_kin);
                            tw.WriteLine(depo);

                            // close the stream     
                            tw.Close();


                            Console.WriteLine("YOUR AMOUNT HAS BEEN DEPOSITED SUCCESSFULLY..");

                            Console.WriteLine("YOUR TOTAL BALANCE IS Rs : " + depo);
                            Console.Beep(2000, 2000);
                        }
                        else
                        {
                            Console.WriteLine("\t\t\t\txxxx Invalid pin code. xxxx");
                        }
                        break;

                    case 4:

                        Console.WriteLine("1. Asaan Account \n2. Super Account \n3. Young saver's Account");
                        int ch = Convert.ToInt32(Console.ReadLine());

                        if (ch == 1)
                        {
                            account_type = "Asaan Account";
                            Console.WriteLine("\t\t\t\tASAAN CURRENT ACCOUNT IS AN ACCOUNT WHERE NO MINIMUM BALANCE IS REQUIRED. \n\t\t\t\t1. First Cheque Book free \n\t\t\t\t2. Optimal for salaried person");

                            Console.WriteLine(" \t\t\tIf you agree to our terms and conditions. Type yes.");

                            string ok = Console.ReadLine();

                            Console.WriteLine("__");
                            Console.WriteLine("Enter your full name : ");
                            name = Console.ReadLine();
                            Console.WriteLine("Enter Father's name : ");
                            father = Console.ReadLine();
                            Console.WriteLine("Enter Mother's name : ");
                            mother = Console.ReadLine();
                            Console.WriteLine("Enter CNIC : ");
                            cnic = Console.ReadLine();
                            Console.WriteLine("Enter Cell number : ");
                            cell = Console.ReadLine();
                            Console.WriteLine("Enter Email address : ");
                            email = Console.ReadLine();
                            Console.WriteLine("Source of Income : ");
                            income = Console.ReadLine();
                            Console.WriteLine("Next of kin : ");
                            namee = Console.ReadLine();
                            Console.WriteLine("\t How much are you willing to deposit initially?");

                            depo = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("kindly pay " + depo + "rupees through bank transfer or cash ");

                            string paid = Console.ReadLine();
                            Console.WriteLine();


                            Console.WriteLine("Please enter 4 digit pin  code.");
                            pin = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Remember, not to share this pincode with anyone, try not to forget it, else you'll lose this account and your balance.");
                            Console.WriteLine("\t\t\tACCOUNT OPENING SUCCESSFUL ! our representative will get back to you shortly");

                            //Saving Account details to a text file
                            // File name pattern is AccountType_Pin_FullName.txt
                            //This file will be created at this path: bin\debug\accounts\
                            string fullpath = @"D:\" + cnic + ".txt";
                            Directory.CreateDirectory(Path.GetDirectoryName(fullpath));
                            TextWriter tw = new StreamWriter(fullpath);

                            // write lines of text to the file
                            tw.WriteLine(account_type);
                            tw.WriteLine(pin);
                            tw.WriteLine(name);
                            tw.WriteLine(father);
                            tw.WriteLine(mother);
                            tw.WriteLine(cnic);
                            tw.WriteLine(email);
                            tw.WriteLine(income);
                            tw.WriteLine(namee);
                            tw.WriteLine(depo);

                            // close the stream     
                            tw.Close();

                            Console.WriteLine("Press any Key to exit");
                            Environment.Exit(0);


                        }


                        else if (ch == 2)
                        {
                            account_type = "Super Current Account";
                            Console.WriteLine("\tSUPER CURRENT ACCOUNT IS AN ACCOUNT WHERE DEPOSITING AMOUNT OVER 50, 000 IS REQUIRED, WHICH IN PROFIT THE FOLLOWING SERVICES ARE PROVIDED TO YOU \n\t\t\t\t1. First Cheque Book free \n\t\t\t\t2. Free SMS alert\n\t\t\t\t3. Free Web banking allowance");
                            Console.WriteLine("SUPER CURRENT ACCOUNT IS AN ACCOUNT WHERE DEPOSITING AMOUNT OVER 50 Thousand is REQUIRED, WHICH IN PROFIT THE FOLLOWING SERVICES ARE PROVIDED TO YOU \n\t\t\t\t The first Cheque Book issued to you will be free \n\t\t\t\tSecond Free SMS alert\n\t\t\t\t and third\t Free Web banking allowance");
                            Console.WriteLine(" \t\t\tIf you agree to our terms and conditions. Type yes.");
                            string ok = Console.ReadLine();
                            Console.WriteLine("Enter your full name : ");
                            name = Console.ReadLine();
                            Console.WriteLine("Enter Father's name : ");
                            father = Console.ReadLine();
                            Console.WriteLine("Enter Mother's name : ");
                            mother = Console.ReadLine();
                            Console.WriteLine("Enter CNIC : ");
                            cnic = Console.ReadLine();
                            Console.WriteLine("Enter Cell number : ");
                            cell = Console.ReadLine();
                            Console.WriteLine("Enter Email address : ");
                            email = Console.ReadLine();
                            Console.WriteLine("Source of Income : ");
                            income = Console.ReadLine();
                            Console.WriteLine("Next of kin : ");
                            namee = Console.ReadLine();
                            Console.WriteLine("\t How much are you willing to deposit initially?");

                            depo = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("kindly pay " + depo + "rupees through bank transfer or cash ");

                            string paid = Console.ReadLine();
                            Console.WriteLine("Please enter 4 digit pin  code.");
                            pin = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Remember, not to share this pincode with anyone, try not to forget it, else you'll lose this account and your balance.");
                            Console.WriteLine("\t\t\tACCOUNT OPENING SUCCESSFUL ! our representative will get back to you shortly");

                            //Saving Account details to a text file
                            // File name pattern is AccountType_Pin_FullName.txt
                            //This file will be created at this path: bin\debug\accounts\
                            string fullpath = @"D:\" + cnic + ".txt";
                            Directory.CreateDirectory(Path.GetDirectoryName(fullpath));
                            TextWriter tw = new StreamWriter(fullpath);

                            // write lines of text to the file
                            tw.WriteLine(account_type);
                            tw.WriteLine(pin);
                            tw.WriteLine(name);
                            tw.WriteLine(father);
                            tw.WriteLine(mother);
                            tw.WriteLine(cnic);
                            tw.WriteLine(email);
                            tw.WriteLine(income);
                            tw.WriteLine(namee);
                            tw.WriteLine(depo);

                            // close the stream     
                            tw.Close();

                            Console.WriteLine("Press any Key to exit");
                            Environment.Exit(0);
                        }
                        else if (ch == 3)
                        {
                            account_type = "Young's Saver Account";
                            Console.WriteLine("\tYOUNG SAVER'S ACCOUNT IS AN ACCOUNT WHERE DEPOSITING IS CONTINUED FOR THE ACCOUNT UNTIL THE ACCOUNT HOLDER IS 18 YEARS OLD,\t BEFORE THE HOLDER'S AGE BECOMES 18 CASH CANNOT BE WITHDRAW.ONLY A CHEQUE BOOK WILL BE ALLOTED TO YOU FOR BANK TRANSFER.\t\tYOUNG SAVER 'S ACCOUNT IS NUMBER ONE ACCOUNT FOR SAVERS");

                            Console.WriteLine(" \t\t\tIf you agree to our terms and conditions. Type yes.");

                            string ok = Console.ReadLine();
                            Console.WriteLine("__");
                            Console.WriteLine("Enter your full name : ");
                            name = Console.ReadLine();
                            Console.WriteLine("Enter Father's name : ");
                            father = Console.ReadLine();
                            Console.WriteLine("Enter Mother's name : ");
                            mother = Console.ReadLine();
                            Console.WriteLine("Enter CNIC : ");
                            cnic = Console.ReadLine();
                            Console.WriteLine("Enter Cell number : ");
                            cell = Console.ReadLine();
                            Console.WriteLine("Enter Email address : ");
                            email = Console.ReadLine();
                            Console.WriteLine("Source of Income : ");
                            income = Console.ReadLine();
                            Console.WriteLine("Next of kin : ");
                            namee = Console.ReadLine();
                            Console.WriteLine("\t How much are you willing to deposit initially?");
                            depo = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("kindly pay " + depo + "rupees through bank transfer or cash ");
                            Console.WriteLine("and type paid");
                            string paid = Console.ReadLine();
                            Console.WriteLine("Please enter 4 digit pin  code.");
                            pin = Convert.ToInt32(Console.ReadLine());

                            Console.WriteLine("\t\t\tACCOUNT OPENING SUCCESSFUL ! our representative will get back to you shortly");

                            //Saving Account details to a text file
                            // File name pattern is AccountType_Pin_FullName.txt
                            //This file will be created at this path: bin\debug\accounts\
                            string fullpath = @"D:\" + cnic + ".txt";
                            Directory.CreateDirectory(Path.GetDirectoryName(fullpath));
                            TextWriter tw = new StreamWriter(fullpath);

                            // write lines of text to the file
                            tw.WriteLine(account_type);
                            tw.WriteLine(pin);
                            tw.WriteLine(name);
                            tw.WriteLine(father);
                            tw.WriteLine(mother);
                            tw.WriteLine(cnic);
                            tw.WriteLine(email);
                            tw.WriteLine(income);
                            tw.WriteLine(namee);
                            tw.WriteLine(depo);

                            // close the stream     
                            tw.Close();
                            Console.WriteLine("Press any Key to exit");
                            Environment.Exit(0);
                        }

                        break;

                    case 5:



                        Console.WriteLine("\n THANK YOU FOR VISITING US…");
                        Environment.Exit(0);


                        break;

                    case 6:
                        Console.WriteLine("Kindly enter your pin code.");
                        pin2 = Convert.ToInt32(Console.ReadLine());
                        if (pin2 == pin)
                        {
                            Console.WriteLine("1. Electricity \n2. KWSB \n3. SUI GAS ");
                            string chi = Console.ReadLine();
                            if (chi == "1")
                            {
                                Console.WriteLine("For payment of electricity bill");
                                Console.WriteLine("ENTER CONSUMER NUMBER");
                                string con = Console.ReadLine();
                                Console.WriteLine("ENTER AMOUNT PAYABLE");
                                int payable = Convert.ToInt32(Console.ReadLine());
                                if (payable < depo)
                                {
                                    Console.WriteLine("BILL PAYMENT OF CONSUMER NUMBER " + con + "SUCCESSFUL");
                                    depo = depo - payable;
                                    string fullpath = @"D:\" + cust_cnic + ".txt";
                                    Directory.CreateDirectory(Path.GetDirectoryName(fullpath));
                                    TextWriter tw = new StreamWriter(fullpath);

                                    // write lines of text to the file
                                    tw.WriteLine(cust_account_type);
                                    tw.WriteLine(pin);
                                    tw.WriteLine(cust_name);
                                    tw.WriteLine(cust_father_name);
                                    tw.WriteLine(cust_mother_name);
                                    tw.WriteLine(cust_cnic);
                                    tw.WriteLine(cust_email);
                                    tw.WriteLine(cust_source_income);
                                    tw.WriteLine(cust_kin);
                                    tw.WriteLine(depo);

                                    // close the stream     
                                    tw.Close();
                                }
                                else
                                {
                                    Console.WriteLine("Sorry !insufficient balance");

                                }
                            }
                            else if (chi == "2")
                            {
                                Console.WriteLine("For payment of KWSB bill");
                                Console.WriteLine("ENTER CONSUMER NUMBER");
                                string con = Console.ReadLine();
                                Console.WriteLine("ENTER AMOUNT PAYABLE");
                                int payable = Convert.ToInt32(Console.ReadLine());
                                if (payable < depo)
                                {
                                    Console.WriteLine("BILL PAYMENT OF CONSUMER NUMBER " + con + "SUCCESSFUL");
                                    depo = depo - payable;
                                    string fullpath = @"D:\" + cust_cnic + ".txt";
                                    Directory.CreateDirectory(Path.GetDirectoryName(fullpath));
                                    TextWriter tw = new StreamWriter(fullpath);

                                    // write lines of text to the file
                                    tw.WriteLine(cust_account_type);
                                    tw.WriteLine(pin);
                                    tw.WriteLine(cust_name);
                                    tw.WriteLine(cust_father_name);
                                    tw.WriteLine(cust_mother_name);
                                    tw.WriteLine(cust_cnic);
                                    tw.WriteLine(cust_email);
                                    tw.WriteLine(cust_source_income);
                                    tw.WriteLine(cust_kin);
                                    tw.WriteLine(depo);

                                    // close the stream     
                                    tw.Close();
                                }
                                else
                                {
                                    Console.WriteLine("Balance insufficient");
                                    Console.WriteLine("Sorry ! insufficient balance");
                                }
                            }
                            else if (chi == "3")
                            {
                                Console.WriteLine("For payment of SUI bill");
                                Console.WriteLine("For payment of sui gas bill Kindly provide some of your details");
                                Console.WriteLine("ENTER CONSUMER NUMBER");
                                string con = Console.ReadLine();
                                Console.WriteLine("ENTER AMOUNT PAYABLE");
                                int payable = Convert.ToInt32(Console.ReadLine());
                                if (payable < depo)
                                {
                                    Console.WriteLine("BILL PAYMENT OF CONSUMER NUMBER " + con + "SUCCESSFUL");
                                    depo = depo - payable;
                                    string fullpath = @"D:\" + cust_cnic + ".txt";
                                    Directory.CreateDirectory(Path.GetDirectoryName(fullpath));
                                    TextWriter tw = new StreamWriter(fullpath);

                                    // write lines of text to the file
                                    tw.WriteLine(cust_account_type);
                                    tw.WriteLine(pin);
                                    tw.WriteLine(cust_name);
                                    tw.WriteLine(cust_father_name);
                                    tw.WriteLine(cust_mother_name);
                                    tw.WriteLine(cust_cnic);
                                    tw.WriteLine(cust_email);
                                    tw.WriteLine(cust_source_income);
                                    tw.WriteLine(cust_kin);
                                    tw.WriteLine(depo);

                                    // close the stream     
                                    tw.Close();
                                }
                                else
                                {
                                    Console.WriteLine("Sorry ! insufficient balance");
                                }
                            }
                            else
                            {
                                Console.WriteLine("\t\t\t\txxxx Invalid pin code. xxxx");
                            }
                        }
                        break;
                    case 7:

                        break;
                }
            }


        }

    }
}