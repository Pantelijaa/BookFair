using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class AssemblyDbRepository : BaseDbRepository, IAssemblyRepository
    {
        public AssemblyDbRepository(IDbSession dbSession) : base(dbSession) { }

        public Assembly? GetById(long id)
        {
            IDbCommand command = CreateCommand(@"
                SELECT 
                    a.id, a.scheduled_time, a.status, a.building_id,
                    ia.id AS initial_theme_id, ia.description AS initial_theme_description,
                    sa.id AS suggested_theme_id, sa.description AS suggested_theme_description, sa.user_id AS suggested_theme_user_id, sa.is_approved AS suggested_theme_is_approved,
                    su.name AS suggested_theme_user_name, su.surname AS suggested_theme_user_surname,
                    ar.id AS apartment_response_id, ar.has_accepted AS apartment_response_has_accepted, ar.apartment_id AS apartment_response_apartment_id,
                    ap.number AS apartment_response_apartment_number,
                    b.id AS held_at_building_id,
                    b.number_of_floors AS building_number_of_floors,
                    ba.id AS building_address_id, ba.street AS building_address_street, ba.number AS building_address_number
                FROM assembly a
                LEFT JOIN building b ON a.building_id = b.id
                LEFT JOIN address ba ON b.address_id = ba.id
                LEFT JOIN initial_assembly_theme ia ON a.id = ia.assembly_id
                LEFT JOIN suggested_assembly_theme sa ON a.id = sa.assembly_id
                LEFT JOIN users su ON sa.user_id = su.id
                LEFT JOIN apartment_assembly_response ar ON a.id = ar.assembly_id
                LEFT JOIN apartment ap ON ar.apartment_id = ap.id
                WHERE a.id = @id
                ORDER BY a.id");

            AddParameter(command, "@id", id);

            return ReadSingleGrouped(
                command,
                MapReaderToAssembly,
                MapReaderToChildren,
                new Action<Assembly, List<object>>((a, l) => { return; })
            );

        }
        public List<Assembly> GetAll()
        {
            IDbCommand command = CreateCommand(@"
                SELECT 
                    a.id, a.scheduled_time, a.status, a.building_id,
                    ia.id AS initial_theme_id, ia.description AS initial_theme_description,
                    sa.id AS suggested_theme_id, sa.description AS suggested_theme_description, sa.user_id AS suggested_theme_user_id, sa.is_approved AS suggested_theme_is_approved,
                    su.name AS suggested_theme_user_name, su.surname AS suggested_theme_user_surname,
                    ar.id AS apartment_response_id, ar.has_accepted AS apartment_response_has_accepted, ar.apartment_id AS apartment_response_apartment_id,
                    ap.number AS apartment_response_apartment_number,
                    b.id AS held_at_building_id,
                    b.number_of_floors AS building_number_of_floors,
                    ba.id AS building_address_id, ba.street AS building_address_street, ba.number AS building_address_number
                FROM assembly a
                LEFT JOIN building b ON a.building_id = b.id
                LEFT JOIN address ba ON b.address_id = ba.id
                LEFT JOIN initial_assembly_theme ia ON a.id = ia.assembly_id
                LEFT JOIN suggested_assembly_theme sa ON a.id = sa.assembly_id
                LEFT JOIN users su ON sa.user_id = su.id
                LEFT JOIN apartment_assembly_response ar ON a.id = ar.assembly_id
                LEFT JOIN apartment ap ON ar.apartment_id = ap.id
                ORDER BY a.id");

            return ReadListGrouped(
                command,
                MapReaderToAssembly,
                MapReaderToChildren,
                 new Action<Assembly, List<object>>((a, l) => { return; })
                 );
        }

        public List<Assembly> GetAllByManagerId(long managerId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT 
                    a.id, a.scheduled_time, a.status::assembly_status, a.building_id,
                    ia.id AS initial_theme_id, ia.description AS initial_theme_description,
                    sa.id AS suggested_theme_id, sa.description AS suggested_theme_description, sa.user_id AS suggested_theme_user_id, sa.is_approved AS suggested_theme_is_approved,
                    su.name AS suggested_theme_user_name, su.surname AS suggested_theme_user_surname,
                    ar.id AS apartment_response_id, ar.has_accepted AS apartment_response_has_accepted, ar.apartment_id AS apartment_response_apartment_id,
                    ap.number AS apartment_response_apartment_number,
                    b.id AS held_at_building_id,
                    b.number_of_floors AS building_number_of_floors,
                    ba.id AS building_address_id, ba.street AS building_address_street, ba.number AS building_address_number
                FROM assembly a
                LEFT JOIN building b ON a.building_id = b.id
                LEFT JOIN address ba ON b.address_id = ba.id
                LEFT JOIN initial_assembly_theme ia ON a.id = ia.assembly_id
                LEFT JOIN suggested_assembly_theme sa ON a.id = sa.assembly_id
                LEFT JOIN users su ON sa.user_id = su.id
                LEFT JOIN apartment_assembly_response ar ON a.id = ar.assembly_id
                LEFT JOIN apartment ap ON ar.apartment_id = ap.id
                WHERE b.manager_id = @manager_id
                ORDER BY a.id");

            AddParameter(command, "@manager_id", managerId);

            return ReadListGrouped(
                command,
                MapReaderToAssembly,
                MapReaderToChildren,
                 new Action<Assembly, List<object>>((_a, _l) => { return; })
                 );
        }

        public List<Assembly> GetAllByBuildingId(long buildingId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT 
                    a.id, a.scheduled_time, a.status, a.building_id,
                    ia.id AS initial_theme_id, ia.description AS initial_theme_description,
                    sa.id AS suggested_theme_id, sa.description AS suggested_theme_description,
                    sa.user_id AS suggested_theme_user_id, sa.is_approved AS suggested_theme_is_approved,
                    su.name AS suggested_theme_user_name, su.surname AS suggested_theme_user_surname,
                    ar.id AS apartment_response_id, ar.has_accepted AS apartment_response_has_accepted,
                    ar.apartment_id AS apartment_response_apartment_id,
                    ap.number AS apartment_response_apartment_number,
                    b.id AS held_at_building_id,
                    b.number_of_floors AS building_number_of_floors,
                    ba.id AS building_address_id, ba.street AS building_address_street,
                    ba.number AS building_address_number
                FROM assembly a
                LEFT JOIN building b ON a.building_id = b.id
                LEFT JOIN address ba ON b.address_id = ba.id
                LEFT JOIN initial_assembly_theme ia ON a.id = ia.assembly_id
                LEFT JOIN suggested_assembly_theme sa ON a.id = sa.assembly_id
                LEFT JOIN users su ON sa.user_id = su.id
                LEFT JOIN apartment_assembly_response ar ON a.id = ar.assembly_id
                LEFT JOIN apartment ap ON ar.apartment_id = ap.id
                WHERE a.building_id = @buildingId
                ORDER BY a.id");

            AddParameter(command, "@buildingId", buildingId);

            return ReadListGrouped(
                command,
                MapReaderToAssembly,
                MapReaderToChildren,
                new Action<Assembly, List<object>>((a, l) => { return; })
            );
        }

        public List<Assembly> GetAllByBuildingIdInRange(long buildingId, DateTime startDate, DateTime endDate)
        {
            IDbCommand command = CreateCommand(@"
                SELECT 
                    a.id, a.scheduled_time, a.status, a.building_id,
                    ia.id AS initial_theme_id, ia.description AS initial_theme_description,
                    sa.id AS suggested_theme_id, sa.description AS suggested_theme_description,
                    sa.user_id AS suggested_theme_user_id, sa.is_approved AS suggested_theme_is_approved,
                    su.name AS suggested_theme_user_name, su.surname AS suggested_theme_user_surname,
                    ar.id AS apartment_response_id, ar.has_accepted AS apartment_response_has_accepted,
                    ar.apartment_id AS apartment_response_apartment_id,
                    ap.number AS apartment_response_apartment_number,
                    b.id AS held_at_building_id,
                    b.number_of_floors AS building_number_of_floors,
                    ba.id AS building_address_id, ba.street AS building_address_street,
                    ba.number AS building_address_number
                FROM assembly a
                LEFT JOIN building b ON a.building_id = b.id
                LEFT JOIN address ba ON b.address_id = ba.id
                LEFT JOIN initial_assembly_theme ia ON a.id = ia.assembly_id
                LEFT JOIN suggested_assembly_theme sa ON a.id = sa.assembly_id
                LEFT JOIN users su ON sa.user_id = su.id
                LEFT JOIN apartment_assembly_response ar ON a.id = ar.assembly_id
                LEFT JOIN apartment ap ON ar.apartment_id = ap.id
                WHERE a.building_id = @buildingId AND a.scheduled_time >= @startDate AND a.scheduled_time <= @endDate
                ORDER BY a.id");

            AddParameter(command, "@buildingId", buildingId);
            AddParameter(command, "@startDate", startDate);
            AddParameter(command, "@endDate", endDate);

            return ReadListGrouped(
                command,
                MapReaderToAssembly,
                MapReaderToChildren,
                new Action<Assembly, List<object>>((a, l) => { return; })
            );
        }

        public Assembly Insert(Assembly assembly)
        {
            IDbCommand dbCommand = CreateCommand(@"
                INSERT INTO assembly (scheduled_time, status, building_id)
                VALUES (@scheduled_time::timestamp, @status::assembly_status, @building_id)
                RETURNING id;");
            AddParameter(dbCommand, "@scheduled_time", assembly.ScheduledTime);
            AddParameter(dbCommand, "@status", assembly.Status.ToString());
            AddParameter(dbCommand, "@building_id", assembly.HeldAt.Id);
            long assemblyId = Convert.ToInt64(dbCommand.ExecuteScalar());

            InsertInitialThemes(assembly.InitialThemes, assemblyId);
            InsertSuggestedThemes(assembly.SuggestedThemes, assemblyId);
            InsertApartmentResponses(assembly.ApartmentResponses, assemblyId);

            Assembly insertedAssembly = new Assembly(assemblyId, assembly.ScheduledTime, assembly.Status, assembly.HeldAt, assembly.InitialThemes, assembly.SuggestedThemes, assembly.ApartmentResponses);

            return insertedAssembly;
        }


        public Assembly Update(Assembly assembly)
        {
            IDbCommand dbCommand = CreateCommand(@"
                UPDATE assembly
                SET scheduled_time = @scheduled_time::timestamp,
                    status = @status::assembly_status,
                    building_id = @building_id
                WHERE id = @id;");

            AddParameter(dbCommand, "@scheduled_time", assembly.ScheduledTime);
            AddParameter(dbCommand, "@status", assembly.Status.ToString());
            AddParameter(dbCommand, "@building_id", assembly.HeldAt.Id);
            AddParameter(dbCommand, "@id", assembly.Id);

            dbCommand.ExecuteNonQuery();

            UpdateInitialThemes(assembly.InitialThemes, assembly.Id);
            UpdateSuggestedThemes(assembly.SuggestedThemes, assembly.Id);
            UpdateApartmentResponses(assembly.ApartmentResponses, assembly.Id);

            return assembly;
        }

        private void InsertInitialThemes(List<InitialAssemblyTheme> themes, long assemblyId)
        {
            if (themes == null) return;
            foreach (var theme in themes)
            {
                IDbCommand cmd = CreateCommand(@"
                    INSERT INTO initial_assembly_theme (assembly_id, description)
                    VALUES (@assembly_id, @description);");
                AddParameter(cmd, "@assembly_id", assemblyId);
                AddParameter(cmd, "@description", theme.Description);
                cmd.ExecuteNonQuery();
            }
        }

        private void InsertSuggestedThemes(List<SuggestedAssemblyTheme> themes, long assemblyId)
        {
            if (themes == null) return;
            foreach (var theme in themes)
            {
                IDbCommand cmd = CreateCommand(@"
                    INSERT INTO suggested_assembly_theme (assembly_id, description, user_id, is_approved)
                    VALUES (@assembly_id, @description, @user_id, @is_approved);");
                AddParameter(cmd, "@assembly_id", assemblyId);
                AddParameter(cmd, "@description", theme.Description);
                AddParameter(cmd, "@user_id", theme.SuggestedBy.Id);
                AddParameter(cmd, "@is_approved", theme.IsApproved);
                cmd.ExecuteNonQuery();
            }
        }

        private void InsertApartmentResponses(List<ApartmentAssemblyResponse> responses, long assemblyId)
        {
            if (responses == null) return;
            foreach (var response in responses)
            {
                IDbCommand cmd = CreateCommand(@"
                    INSERT INTO apartment_assembly_response (assembly_id, apartment_id, has_accepted)
                    VALUES (@assembly_id, @apartment_id, @has_accepted);");
                AddParameter(cmd, "@assembly_id", assemblyId);
                AddParameter(cmd, "@apartment_id", response.Apartment.Id);
                AddParameter(cmd, "@has_accepted", response.HasAccepted);
                cmd.ExecuteNonQuery();
            }
        }

        private void UpdateInitialThemes(List<InitialAssemblyTheme> themes, long assemblyId)
        {
            if (themes == null) return;

            IDbCommand deleteCmd = CreateCommand(@"DELETE FROM initial_assembly_theme WHERE assembly_id = @assembly_id;");
            AddParameter(deleteCmd, "@assembly_id", assemblyId);
            deleteCmd.ExecuteNonQuery();

            InsertInitialThemes(themes, assemblyId);
        }

        private void UpdateSuggestedThemes(List<SuggestedAssemblyTheme> themes, long assemblyId)
        {
            if (themes == null) return;

            IDbCommand deleteCmd = CreateCommand(@"DELETE FROM suggested_assembly_theme WHERE assembly_id = @assembly_id;");
            AddParameter(deleteCmd, "@assembly_id", assemblyId);
            deleteCmd.ExecuteNonQuery();

            InsertSuggestedThemes(themes, assemblyId);
        }

        private void UpdateApartmentResponses(List<ApartmentAssemblyResponse> responses, long assemblyId)
        {
            if (responses == null) return;

            // Čišćenje i ponovni unos je znatno sigurniji kod relacija "više prema više"
            IDbCommand deleteCmd = CreateCommand(@"DELETE FROM apartment_assembly_response WHERE assembly_id = @assembly_id;");
            AddParameter(deleteCmd, "@assembly_id", assemblyId);
            deleteCmd.ExecuteNonQuery();

            InsertApartmentResponses(responses, assemblyId);
        }

        private Assembly MapReaderToAssembly(IDataReader reader)
        {
            long id = Convert.ToInt64(reader["id"]);
            DateTime scheduledTime = Convert.ToDateTime(reader["scheduled_time"]);
            Enum.TryParse(reader["status"].ToString(), out AssemblyStatus status);

            long buildingId = Convert.ToInt64(reader["building_id"]);
            int numberOfFloors = Convert.ToInt32(reader["building_number_of_floors"]);
            long addressId = Convert.ToInt64(reader["building_address_id"]);
            string street = reader["building_address_street"].ToString()!;
            int number = Convert.ToInt32(reader["building_address_number"]);

            Address address = new Address(addressId, street, number);
            Building building = new Building(buildingId, address, null!, null!, numberOfFloors, new List<BuildingImage>(), 0);

            return new Assembly(id, scheduledTime, status, building, new List<InitialAssemblyTheme>(), new List<SuggestedAssemblyTheme>(), new List<ApartmentAssemblyResponse>());
        }

        private object? MapReaderToChildren(IDataReader reader, Assembly assembly)
        {
            MapReaderToInitialTheme(reader, assembly);
            MapReaderToSuggestedTheme(reader, assembly);
            MapReaderToApartmentResponse(reader, assembly);

            return null;
        }

        private void MapReaderToInitialTheme(IDataReader reader, Assembly assembly)
        {
            if (reader["initial_theme_id"] != DBNull.Value)
            {
                long initialThemeId = Convert.ToInt64(reader["initial_theme_id"]);
                if (!assembly.InitialThemes.Any(t => t.Id == initialThemeId))
                {
                    string description = reader["initial_theme_description"].ToString()!;
                    assembly.InitialThemes.Add(new InitialAssemblyTheme(initialThemeId, description, assembly.Id));
                }
            }
        }

        private void MapReaderToSuggestedTheme(IDataReader reader, Assembly assembly)
        {
            if (reader["suggested_theme_id"] != DBNull.Value)
            {
                long suggestedThemeId = Convert.ToInt64(reader["suggested_theme_id"]);
                if (!assembly.SuggestedThemes.Any(t => t.Id == suggestedThemeId))
                {
                    string description = reader["suggested_theme_description"].ToString()!;
                    long userId = Convert.ToInt64(reader["suggested_theme_user_id"]);
                    bool isApproved = Convert.ToBoolean(reader["suggested_theme_is_approved"]);
                    string name = reader["suggested_theme_user_name"].ToString()!;
                    string surname = reader["suggested_theme_user_surname"].ToString()!;

                    User suggestedBy = new User(userId, name, surname);
                    assembly.SuggestedThemes.Add(new SuggestedAssemblyTheme(suggestedThemeId, description, assembly.Id, suggestedBy, isApproved));
                }
            }
        }

        private void MapReaderToApartmentResponse(IDataReader reader, Assembly assembly)
        {
            if (reader["apartment_response_id"] != DBNull.Value)
            {
                long responseId = Convert.ToInt64(reader["apartment_response_id"]);
                if (!assembly.ApartmentResponses.Any(t => t.Id == responseId))
                {
                    bool hasAccepted = Convert.ToBoolean(reader["apartment_response_has_accepted"]);
                    long apartmentId = Convert.ToInt64(reader["apartment_response_apartment_id"]);
                    int apartmentNumber = Convert.ToInt32(reader["apartment_response_apartment_number"]);

                    Apartment apartment = new Apartment(apartmentId, null!, apartmentNumber);
                    assembly.ApartmentResponses.Add(new ApartmentAssemblyResponse(responseId, hasAccepted, assembly.Id, apartment));
                }
            }
        }
    }
}
