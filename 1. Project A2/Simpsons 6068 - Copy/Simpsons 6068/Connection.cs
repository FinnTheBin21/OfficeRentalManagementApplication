using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simpsons_6068
{
    class Connection
    {

        private string myConnections;
        public Connection()
        {   
            this.myConnections = @"Data Source = LOCALHOST; Initial Catalog = Simpsons; Integrated Security = True";
        }


        public string MyConnections
        {
            get { return myConnections; }
            set { value = myConnections; }
        }
    }
}
