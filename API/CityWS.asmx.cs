using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using SOAP_Service_MariaDB.DB;
using SOAP_Service_MariaDB.Entities;

namespace SOAP_Service_MariaDB.API
{
    /// <summary>
    /// Summary description for CityWS
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class CityWS : System.Web.Services.WebService
    {

        [WebMethod]
        public string HelloWorld()
        {
            return "Hello World";
        }
        [WebMethod]
        public List<City> GetAllCities()
        {
            CityRepository countryRepository = new CityRepository();
            return countryRepository.getAllCities();
        }
    }
}
