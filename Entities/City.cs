using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SOAP_Service_MariaDB.Entities
{
    public class City
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string CountryCode { get; set; }
        public string District { get; set; }
        public int Population { get; set; }
        public City() { }
        public City(int id, string name, string countryCode, string district, int population)
        {
            Id = id;
            Name = name;
            CountryCode = countryCode;
            District = district;
            Population = population;
        }
        public override bool Equals(object obj)
        {
            City country = obj as City;
            return Id == country.Id;
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }

        public override string ToString()
        {
            return Name;
        }
    }
}