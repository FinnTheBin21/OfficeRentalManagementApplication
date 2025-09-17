using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simpsons_6068
{
    class Client
    {
        private string clientFN;
        private string clientSN;
        private int clientID;
        private int companyID;
        private string tell;
        private string email;
        private string add1;
        private string postCode;
        private string county;
        private DateTime dateOfRegistration;
        private int active;

        /*
    [ClientFN] VARCHAR(255) ,
    [ClientSN] VARCHAR(255) ,
    [ClientID] INTEGER ,
    [CompanyID] INTEGER ,
    [Tell] VARCHAR(100) ,
    [Email] VARCHAR(255) ,
    [Add1] VARCHAR(255) ,
    [PostCode] VARCHAR(10) ,
    [County] VARCHAR(50) ,
    [Active] INTEGER ,
    [FirstOrderDate] VARCHAR(255),
        */
        
        

        public static string errorMessage;




        public Client()
        {


        }



        public Client(string ClientFN, string ClientSN, int ClientID, int CompanyID, string Tell,
            string Email, string Add1, string PostCode, string County, DateTime DateOfRegistration, int Active)
        {
            this.clientFN = ClientFN;
            this.clientSN = ClientSN;
            this.clientID = ClientID;
            this.companyID = CompanyID;
            this.tell = Tell;
            this.email = Email;
            this.add1 = Add1;
            this.postCode = PostCode;
            this.county = County;
            this.dateOfRegistration = DateOfRegistration;
            this.active = Active;
            
            
            

        }

        public int ClientID
        {
            get { return clientID; }
            set { clientID = value; }
        }

        

        public string ClientFN
        {
            get { return clientFN; }

            set
            {
                bool validate = validateNames(value);
                if (validate == true)
                {
                    clientFN = value;
                }
                else
                {
                    clientFN = null;
                    throw new Exception1(errorMessage);
                }
            }
        }

        public string ClientSN
        {
            get { return clientSN; }
            set
            {
                bool validate = validateNames(value);
                if (validate == true)
                {
                    clientSN = value;
                }
                else
                {
                    clientSN = null;
                    throw new Exception1(errorMessage);
                }
            }
        }

        public int CompanyID
        {
            get { return companyID; }
            set { companyID = value; }
        }

        

        public string Tell
        {
            get { return tell; }
            set
            {
                bool validate = validateTelephoneNo(value);
                if (validate == true)
                {
                    tell = value;
                }
                else
                {
                    tell = null;
                    throw new Exception1(errorMessage);
                }
            }
        }

        public string Add1
        {
            get { return add1; }


            set
            {
                bool validate = validateaddi(value);
                if (validate == true)
                {
                    add1 = value;
                }
                else
                {
                    add1 = null;
                    throw new Exception1(errorMessage);
                }
            }
        }

        public string Email
        {
            get { return email; }
            set
            {
                bool validate = validateEmail(value);
                if (validate == true)
                {
                    email = value;
                }
                else
                {
                    email = null;
                    throw new Exception1(errorMessage);
                }
            }
        }

        public string County
        {
            get { return county; }
            set
            {
                bool validate = validateNames(value);
                if (validate == true)
                {
                    county = value;
                }
                else
                {
                    county = null;
                    throw new Exception1(errorMessage);
                }
            }
        }

        public string PostCode
        {
            get { return postCode; }
            set
            {
                bool validate = validatePostcode(value);
                if (validate == true)
                {
                    postCode = value;
                }
                else
                {
                    postCode = null;
                    throw new Exception1(errorMessage);
                }
            }
        }


        public DateTime DateOfRegistration
        {
            get { return dateOfRegistration; }
            set { dateOfRegistration = value; }
        }

        public int Active
        {
            get { return active; }
            set { active = value; }
        }

        public static bool validatePostcode(string nametoTest)
        {
            bool valid = false;

            if (((nametoTest != "")  && (nametoTest.Length >= 5) && nametoTest.Length <=7))
            {
                valid = true;
            }
            else
            {
                valid = false;

                if (nametoTest == "")
                {
                    errorMessage = "This feild must not be left blank";
                }
                else if (nametoTest.Length < 5)
                {
                    errorMessage = "Postcodes must be more than 4 characters";
                }
                else if (nametoTest.Length > 7)
                {
                    errorMessage = "Postcodes must be than 8 characters";
                }
                
            }

            return valid;
        }

        public static bool validateaddi(string nametoTest)
        {
            bool valid = false;

            if (((nametoTest != "") && (nametoTest.Length >= 2)))
            {
                valid = true;
            }
            else
            {
                valid = false;

                if (nametoTest == "")
                {
                    errorMessage = "This feild must not be left blank";
                }
                else if (nametoTest.Length < 2 )
                {
                    errorMessage = "Adressline1 must be longer than 2 characters";
                }
                

            }

            return valid;
        }

        public static bool validateNames(string nametoTest)
        {
            bool valid = false;
            bool cheekyName = false;

            

            if (((nametoTest != "") && (nametoTest.All(char.IsLetter) == true) && nametoTest.Length > 1 && nametoTest.Length < 20) && !nametoTest.Contains("poo"))
            {
                valid = true;
            }
            else
            {
                valid = false;
                if (nametoTest.All(char.IsLetter) != true)
                {
                    errorMessage = "All characters must be letters for this field";
                }
                else if (nametoTest == "")
                {
                    errorMessage = "This field must not be left blank";
                }
                else if (nametoTest.Length < 2)
                {
                    errorMessage = "This feild must have more than 1 letter";
                }
                else if (nametoTest.Length > 20)
                {
                    errorMessage = "This feild must have less than 20 letters";
                }
                else if (nametoTest.Contains("poo"))
                {
                    errorMessage = "This name is inaproporate please change it or be terminated";

                    
                }
            }

            return valid;
        }

        public static bool validateTelephoneNo(string telephoneNo)
        {
            bool valid = false;

            if (((telephoneNo != "") && (telephoneNo.All(char.IsNumber) == true) && telephoneNo.Length == 11))
            {
                valid = true;
            }
            else
            {
                valid = false;
                if (telephoneNo.All(char.IsNumber) != true)
                {
                    errorMessage = "All characters must be numbers for this field";
                }
                else if (telephoneNo == "")
                {
                    errorMessage = "This field must not be left blank";
                }
                else if (telephoneNo.Length != 11)
                {
                    errorMessage = "phone number must contain 11 digits";
                }

            }

            return valid;
        }

        public static bool validateID(int toBeTested)
        {
            bool valid = false;

            if (((toBeTested <= 200000)  && (toBeTested > 0)))
            {
                valid = true;
            }
            else
            {
                valid = false;
                if (toBeTested > 200000)
                {
                    errorMessage = "Company ID must be smaller than 200000";
                }
                else if (toBeTested <= 0)
                {
                    errorMessage = "Company ID must be larger than 0";
                }
                

            }

            return valid;
        }

        public static bool validateEmail(string nametoTest)
        {
            bool valid = false;
            



            if (( nametoTest.Length >= 3 && nametoTest.Length <= 40) && !nametoTest.Contains("poo") && nametoTest.Contains("@"))
            {
                valid = true;
            }
            else
            {
                valid = false;
                
                if (nametoTest == "")
                {
                    errorMessage = "This field must not be left blank";
                }
                else if (nametoTest.Length < 3)
                {
                    errorMessage = "This feild must have more than 3 characters";
                }
                else if (nametoTest.Length > 40)
                {
                    errorMessage = "This feild must have less than 40 characters";
                }
                else if (nametoTest.Contains("poo"))
                {
                    errorMessage = "This email is inaproporate please change it or be terminated";

                }
                else if (!nametoTest.Contains("@"))
                {
                    errorMessage = " email must contain @ symbol";

                }

            }

            return valid;
        }


    }
}
