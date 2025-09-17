using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;



namespace Simpsons_6068
{
    class Bookings
    {

        private int bookingID;
        private string clientID;
        private int officeID;
        private string duration;
        private DateTime dateOfBooking;
        private DateTime startDate;
        


        public static string errorMessage;

        public Bookings()
        {
        }

        public Bookings(int BookingID, string ClientID, int OfficeID, string Duration, DateTime DateOfBooking, DateTime StartDate)
        {
            this.bookingID = BookingID;
            this.clientID = ClientID;
            this.officeID = OfficeID;
            this.duration = Duration;
            this.dateOfBooking = DateOfBooking;
            this.startDate = StartDate;

        }

        public int BookingID
        {
            get { return bookingID; }
            set { bookingID = value; }
        }

        public string ClientID
        {
            get { return clientID; }
            set
            {
                bool validate = validateClientID(value);
                if (validate == true)
                {
                    clientID = value;
                }
                else
                {
                    clientID = "0";
                    throw new Exception1(errorMessage);
                }
            }
        }

        public int OfficeID
        {
            get { return officeID; }
            set { officeID = value; }
        }

        public string Duration
        {
            get { return duration; }
            set
            {
                bool validate = validateDuration(value);
                if (validate == true)
                {
                    duration = value;
                }
                else
                {
                    duration = "0";
                    throw new Exception1(errorMessage);
                }
            }
        }

        public DateTime DateOfBooking
        {
            
            get { return dateOfBooking; }
            set { dateOfBooking = value; }
        }

        public DateTime StartDate
        {
            get { return startDate; }
            set { startDate = value; }
        }

        public static bool validateDuration(string nametoTest)
        {
            int numbertotest = int.Parse(nametoTest);
            bool valid = false;

            if ((numbertotest >= 3) && (numbertotest <= 36))
            {
                valid = true;
            }
            else
            {
                valid = false;

                if (numbertotest < 3)
                {
                    errorMessage = "All Bookings must be 3 or more months";
                }
                else if (numbertotest > 36)
                {
                    errorMessage = "You are not allowed to book for more than 36 months";
                }


            }

            return valid;
        }
        public static bool validateClientID(string stringToTest)
        {
            SqlDataAdapter daEmployee;
            DataSet dsSampleDatabase = new DataSet();
            SqlCommandBuilder cmdBEmployee;
            string cnstr, sqlEmployee;
            Connection connectionStr = new Connection();
            cnstr = connectionStr.MyConnections;
            sqlEmployee = @"select * from Client";
            daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
            cmdBEmployee = new SqlCommandBuilder(daEmployee);
            daEmployee.FillSchema(dsSampleDatabase, SchemaType.Source, "Client");
            daEmployee.Fill(dsSampleDatabase, "Client");
            int noRows = dsSampleDatabase.Tables["Client"].Rows.Count;
            int numToTest = int.Parse(stringToTest);


            bool valid = false;

            if ((numToTest <= noRows && numToTest > 0))
            {
                valid = true;
            }
            else
            {
                valid = false;

                if (numToTest > noRows  || numToTest <= 0)
                {
                    errorMessage = "make sure client id is valid and has been regisered to database";
                }
               
            }
            return valid;
        }

        
        }
}
