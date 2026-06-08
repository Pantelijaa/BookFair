using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace CommunityHub.Application.Core.Domain
{
    public abstract class AssemblyTheme
    {
        public long Id { get; private set; }
        public string Description { get; private set; }
        public long AssemblyId { get; private set; }

        //za ucitavanje postojece
        public AssemblyTheme(long id, string description, long assemblyId)
        {
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Opis teme ne može biti prazan.");
            Id = id;
            Description = description;
            AssemblyId = assemblyId;
        }
        // za kreiranje nove
        public AssemblyTheme(string description, long assemblyId)
        {
            Id = 0;
            Description = description;
            AssemblyId = assemblyId;
        }

        // za kreiranje nove bez poznatog id-a i skupštine
        public AssemblyTheme(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Opis teme ne može biti prazan.");
            Id = 0;
            Description = description;
            AssemblyId = 0;
        }
    }
}
