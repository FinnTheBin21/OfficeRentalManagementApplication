using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simpsons_6068
{
    class Company
    {
        private int companyID;
        private string companyName;
        private string add1;
        private string postcode;
        private string county;
        public static string errorMessage;


        public Company()
        {

        }

        public Company(int CompanyID, string CompanyName, string Add1, string Postcode, string County)
        {
            this.companyID = CompanyID;
            this.companyName = CompanyName;
            this.add1 = Add1;
            this.postcode = Postcode;
            this.county = County;
        }

        public int CompanyID
        {
            get { return companyID; }
            set { companyID = value; }
        }
        public string CompanyName
        {
            get { return companyName; }
            set
            {
                bool validate = validateCompanyName(value);
                if (validate == true)
                {
                    companyName = value;
                }
                else
                {
                    companyName = null;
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
        public string Postcode
        {
            get { return postcode; }
            set
            {
                bool validate = validatePostcode(value);
                if (validate == true)
                {
                    postcode = value;
                }
                else
                {
                    postcode = null;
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
        public static bool validatePostcode(string nametoTest)
        {
            bool valid = false;

            if (((nametoTest != "") && (nametoTest.Length >= 5) && nametoTest.Length <= 7))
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
                else if (nametoTest.Length < 2)
                {
                    errorMessage = "Adressline1 must be longer than 2 characters";
                }


            }

            return valid;
        }

        public static bool validateCompanyName(string nametoTest)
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
                else if (nametoTest.Length < 2)
                {
                    errorMessage = "Company Name must be longer than 2 characters";
                }


            }

            return valid;
        }
    }

    
}
