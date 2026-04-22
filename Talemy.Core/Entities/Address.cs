using System;
using System.Collections.Generic;
using System.Text;
using Talemy.Core.Exceptions;

namespace Talemy.Core.Entities
{
    public class Address
    {
        public string Governorate { get; private set; } = string.Empty;
        public string City { get; private set; } = string.Empty;
        public string NeighborhoodOrVillage { get; private set; } = string.Empty;
        private Address() { }

        public static Address Create(
            string governorate,
            string city,
            string neighborhoodOrVillage)
        {
            var address = new Address();
            address.SetGovernorate(governorate);
            address.SetCity(city);
            address.SetNeighborhoodOrVillage(neighborhoodOrVillage);
            return address;
        }

        public void Update(
            string governorate,
            string city,
            string neighborhoodOrVillage)
        {
            SetGovernorate(governorate);
            SetCity(city);
            SetNeighborhoodOrVillage(neighborhoodOrVillage);

        }

        // ══════════════════════════════════════════════════
        //               Private Setters
        // ══════════════════════════════════════════════════

        private void SetGovernorate(string governorate)
        {
            if (string.IsNullOrWhiteSpace(governorate))
                throw new DomainException("اسم المحافظة مطلوب");
            if (governorate.Length > 100)
                throw new DomainException("اسم المحافظة لا يتجاوز 100 حرف");
            Governorate = governorate.Trim();
        }

        private void SetCity(string city)
        {
            if (string.IsNullOrWhiteSpace(city))
                throw new DomainException("اسم المدينة مطلوب");
            if (city.Length > 100)
                throw new DomainException("اسم المدينة لا يتجاوز 100 حرف");
            City = city.Trim();
        }

        private void SetNeighborhoodOrVillage(string neighborhoodOrVillage)
        {
            if (string.IsNullOrWhiteSpace(neighborhoodOrVillage))
                throw new DomainException("اسم الحي أو القرية مطلوب");
            if (neighborhoodOrVillage.Length > 100)
                throw new DomainException("اسم الحي أو القرية لا يتجاوز 100 حرف");
            NeighborhoodOrVillage = neighborhoodOrVillage.Trim();
        }


    }
}
