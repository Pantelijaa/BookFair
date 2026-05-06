using System;
using System.Collections.Generic;
using System.Data;
using CommunityHub.Application.Infrastructure.Session;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public abstract class BaseDbRepository
    {
        protected readonly IDbSession _dbSession;

        protected BaseDbRepository(IDbSession dbSession)
        {
            _dbSession = dbSession;
        }

        protected IDbCommand CreateCommand(string commandText)
        {
            IDbCommand command = _dbSession.Connection.CreateCommand();
            command.CommandText = commandText;
            return command;
        }

        protected void AddParameter(IDbCommand command, string parameterName, object? value)
        {
            var parameter = command.CreateParameter();
            parameter.ParameterName = parameterName;
            parameter.Value = value ?? DBNull.Value;
            command.Parameters.Add(parameter);
        }

        /// <summary>
        /// Dobavlja samo jedan entitet iz baze, ili null ako ne postoji.<br/>
        /// Ukoliko postoji vise od jednog rezultata, vraca samo prvi.
        /// </summary>
        /// <typeparam name="T">Klasa entiteta.</typeparam>
        /// <param name="command">Komanda koja se izvrsava nad bazom podataka.</param>
        /// <param name="mapFunc">Funkcija koja mapira rezultat citaca podataka na entitet tipa T.</param>
        /// <returns>Entitet tipa T ili null ako ne postoji.</returns>
        protected T? ReadSingle<T>(IDbCommand command, Func<IDataReader, T> mapFunc) where T : class
        {
            using IDataReader reader = command.ExecuteReader();
            if (reader.Read())
            {
                return mapFunc(reader);
            }
            return null;
        }

        /// <summary>
        /// Dobavlja listu entiteta iz baze podataka. 
        /// Svaki red rezultata se mapira na entitet tipa T pomoću funkcije mapFunc, i svi entiteti se vraćaju u obliku liste.
        /// </summary>
        /// <typeparam name="T">Klasa entiteta</typeparam>
        /// <param name="command">Komanda koja se izvršava nad bazom podataka.</param>
        /// <param name="mapFunc">Funkcija koja mapira rezultat citaca podataka na entitet tipa T.</param>
        /// <returns>Lista entiteta tipa T.</returns>
        protected List<T> ReadList<T>(IDbCommand command, Func<IDataReader, T> mapFunc) where T : class
        {
            var results = new List<T>();
            using IDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                results.Add(mapFunc(reader));
            }
            return results;
        }

        /// <summary>
        /// Dobavlja listu entiteta iz baze.<br/>
        /// Koristi se kada postoji One-Many veza izmedju entiteta i zelimo dobaviti lista roditeljskih entiteta sa njihovim povezanim entitetima.<br/>
        /// <example>
        /// <strong>Primer koriscenja:</strong><br/>
        /// Dobavljanje liste zajednickih prostorija sa njihovim rezervacijama.<br/>
        /// SQL upit bi vratio rezultat koji sadrzi podatke o zajednickoj prostoriji i njihovim rezervacijama, gde bi se zajednicke prostorije ponavljale za svaku rezervaciju.<br/>
        /// Funkcija ReadListGrouped omogućava da se ti rezultati grupišu po zajednickoj prostoriji i da se rezervacije dodaju u odgovarajucu listu unutar objekta zajednicke prostorije.<br/>
        /// </example>
        /// </summary>
        /// <typeparam name="TParent">Klasa roditeljskog entiteta.</typeparam>
        /// <typeparam name="TChild">Klasa povezanog entiteta.</typeparam>
        /// <param name="command">Komanda koja se izvršava nad bazom podataka.</param>
        /// <param name="parentMap">Funkcija koja mapira rezultat citaca podataka na roditeljski entitet tipa TParent.</param>
        /// <param name="childMap">Funkcija koja mapira rezultat citaca podataka na povezani entitet tipa TChild.</param>
        /// <param name="setChild">Funkcija koja dodaje povezane entitete u roditeljski entitet.</param>
        /// <returns>Lista roditeljskih entiteta sa njihovim povezanim entitetima.</returns>
        protected List<TParent> ReadListGrouped<TParent, TChild>(
            IDbCommand command, 
            Func<IDataReader, TParent> parentMap, 
            Func<IDataReader, TParent, TChild?> childMap,
            Action<TParent, List<TChild>> setChild)
            where TParent : class
            where TChild : class
        {
            Dictionary<long, TParent> lookup = new Dictionary<long, TParent>();
            Dictionary<long, List<TChild>> childLists = new Dictionary<long, List<TChild>>();
            var order = new List<long>();

            using IDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                long id = Convert.ToInt64(reader["id"]);
                if (!lookup.TryGetValue(id, out var parent))
                {
                    parent = parentMap(reader);
                    lookup[id] = parent;
                    childLists[id] = new List<TChild>();
                    order.Add(id);
                }
                var child = childMap(reader, parent);
                if (child != null)
                    childLists[id].Add(child);
            }

            foreach (var (id, parent) in lookup)
                setChild(parent, childLists[id]);

            return order.Select(id => lookup[id]).ToList();
        }
    }
}