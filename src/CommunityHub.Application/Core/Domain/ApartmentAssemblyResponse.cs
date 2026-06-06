using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace CommunityHub.Application.Core.Domain
{
    public class ApartmentAssemblyResponse
    {
        public long Id { get; private set; }
        public bool HasAccepted { get; private set; }
        public long AssemblyId { get; private set; }
        public Apartment Apartment { get; private set; }

        public ApartmentAssemblyResponse(long id, bool hasAccepted, long assemblyId, Apartment apartment)
        {
            Id = id;
            HasAccepted = hasAccepted;
            AssemblyId = assemblyId;
            Apartment = apartment;
        }

        public ApartmentAssemblyResponse(bool hasAccepted, long assemblyId, Apartment apartment)
        {
            Id = 0;
            HasAccepted = hasAccepted;
            AssemblyId = assemblyId;
            Apartment = apartment;
        }

        public void Accept()
        {
            if (!HasAccepted)
            {
                HasAccepted = true;
            }
        }
    }
}
