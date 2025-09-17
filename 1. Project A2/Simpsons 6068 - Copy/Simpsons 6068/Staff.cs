using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simpsons_6068
{
    class Staff
    {
        private int staffID;
        private string staffFN;
        private string staffSN;
        private string staffNIN;
        private string add1;
        private string county;
        private string postcode;
        private string tell;
        private DateTime dateOfHire;

        public static string errorMessage;

        public Staff()
        {

        }

        public Staff(string StaffFN, string StaffSN, int StaffID, string StaffNIN, string Tell
            , string Add1, string Postcode, string County, DateTime DateOfHire)
        {
            this.staffID = StaffID;
            this.staffFN = StaffFN;
            this.staffSN = StaffSN;
            this.staffNIN = StaffNIN;
            this.tell = Tell;
            this.add1 = Add1;
            this.postcode = Postcode;
            this.county = County;
            this.dateOfHire = DateOfHire;
            

        }

        public int StaffID
        {
            get { return staffID; }
            set { staffID = value; }
        }

        public string StaffFN
        {
            get { return staffFN; }

            set
            {
                bool validate = validateNames(value);
                if (validate == true)
                {
                    staffFN = value;
                }
                else
                {
                    staffFN = null;
                    throw new Exception1(errorMessage);
                }
            }
        }

        public string StaffSN
        {
            get { return staffSN; }

            set
            {
                bool validate = validateNames(value);
                if (validate == true)
                {
                    staffSN = value;
                }
                else
                {
                    staffSN = null;
                    throw new Exception1(errorMessage);
                }
            }
        }

        public string StaffNIN
        {
            get { return staffNIN; }

            set
            {
                bool validate = validateNIN(value);
                if (validate == true)
                {
                    staffNIN = value;
                }
                else
                {
                    staffNIN = null;
                    throw new Exception1(errorMessage);
                }
            }
        }

        public string Add1
        {
            get { return add1; }

            set
            {
                bool validate = validateadd1(value);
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

        public DateTime DateOfHire
        {
            get { return dateOfHire; }
            set { dateOfHire = value; }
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

        public static bool validateNames(string nametoTest)
        {
            bool valid = false;
            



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

        public static bool validateNIN(string ninToTest)
        {

            bool valid = false;
            bool wrongfirstletters = false;
            bool wrongmiddleletter = false;
            bool wronglastletter = false;
            string first2Characters = "";
            string middle6Characters = "";
            string lastcharacter = "";
            bool reasonFound = false;

            char[] charArr = ninToTest.ToCharArray();



            try
            {
                

                for (int i = 0; i <= 1; i++)
                {
                    string charToTest = charArr[i].ToString();
                    
                    if ( charToTest.All(char.IsLetter) == false)
                    {
                        wrongfirstletters = true;
                    }
                }

                for (int i = 2; i <= 7; i++)
                {
                    string charToTest = charArr[i].ToString();

                    if (charToTest.All(char.IsLetter) == true)
                    {
                        wrongmiddleletter = true;
                    }
                }

                
                    string finalcharToTest = charArr[8].ToString();

                    if (finalcharToTest.All(char.IsLetter) == false)
                    {
                        wronglastletter = true;
                    }


                if (wrongfirstletters != true && wrongmiddleletter != true && wronglastletter != true && ninToTest.Length == 9)
                {
                    valid = true;
                }

               
                
            }
            catch
            {
                valid = false;
                errorMessage = "National insurance number is not the correct length";
                reasonFound = true;
            }

            /*
            if( valid == false && reasonFound == false)
            {
                

                if (first2Characters.All(char.IsLetter) != true)
                {
                    errorMessage = "First 2 characters must be letters, national insurance number must be in form AA123456A";
                }
                else if (middle6Characters.All(char.IsNumber) != true)
                {
                    errorMessage = "Middle 6 characters must be numbers, national insurance number must be in form AA123456A";
                }
                else if (lastcharacter.All(char.IsLetter) != true)
                {
                    errorMessage = "Last character must be letter, national insurance number must be in form AA123456A";
                }

            }
            */
            if (valid == false && reasonFound == false)
            {
                if (ninToTest.Length != 9)
                {
                    errorMessage = "National insurance number is not the correct length";
                }
                else if (wrongfirstletters == true)
                {
                    errorMessage = "First 2 characters must be letters, national insurance number must be in form AA123456A";

                }
                else if (wrongmiddleletter == true)
                {
                    errorMessage = "Middle 6 characters must be numbers, national insurance number must be in form AA123456A";
                }
                else if (wronglastletter == true)
                {
                    errorMessage = "Last character must be letter, national insurance number must be in form AA123456A";
                }
                
            }
            

                return valid;
        }

        public static bool validateadd1(string nametoTest)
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
    }
}
