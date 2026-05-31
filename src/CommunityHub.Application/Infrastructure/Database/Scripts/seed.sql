ALTER TABLE district_meeting ALTER COLUMN subject TYPE character varying(50);

-- ============================================================
-- SEED PODACI
-- Originalni podaci + podaci za prezentaciju (Nikola, 4.3/4.4/4.5)
-- ============================================================

-- ===== KORISNICI =====
INSERT INTO users (id, username, password, name, surname, birthday, role) VALUES
(-1, 'marko', 'marko123', 'Marko', 'Marković', '2000-05-15', 'BuildingManager'),
(-2, 'ana', 'ana123', 'Ana', 'Anić', '1998-08-22', 'BuildingManager'),
(-3, 'petar', 'petar123', 'Petar', 'Petrović', '2001-03-10', 'Resident'),
(-4, 'jovana', 'jovana123', 'Jovana', 'Jovanović', '1999-11-30', 'Resident'),
(-5, 'stefan', 'stefan123', 'Stefan', 'Stefanović', '2002-01-25', 'NeighborhoodCoordinator'),
(-6, 'milica', 'milica123', 'Milica', 'Milić', '2000-07-08', 'NeighborhoodCoordinator'),
(-7, 'nikola', 'nikola123', 'Nikola', 'Nikolić', '1997-12-18', 'Citizen'),
(-8, 'ivana', 'ivana123', 'Ivana', 'Ivanović', '2001-09-05', 'Servicer'),
(-9, 'jovan', 'jovan123', 'Jovan', 'Jovanović', '1993-10-08', 'Citizen'),
(-10, 'milan', 'milan123', 'Milan', 'Milanović', '1994-02-13', 'Citizen'),
(-11, 'ivan', 'ivan123', 'Ivan', 'Ivanović', '1999-05-23', 'Citizen'),
(-12, 'lazar', 'lazar123', 'Lazar', 'Lazarević', '1998-08-22', 'Citizen'),
(-13, 'marija', 'marija123', 'Marija', 'Marjović', '1996-03-20', 'Citizen'),
(-14, 'aleksandar', 'aleksandar123', 'Aleksandar', 'Aleksandrović', '1995-07-14', 'Citizen'),
(-15, 'dragana', 'dragana123', 'Dragana', 'Dragić', '1992-11-09', 'Citizen'),
(-16, 'nemanja', 'nemanja123', 'Nemanja', 'Nemanjić', '1998-06-25', 'Citizen'),
(-17, 'vesna', 'vesna123', 'Vesna', 'Vesić', '1991-09-03', 'Citizen'),
(-18, 'bojan', 'bojan123', 'Bojan', 'Bojić', '1997-02-17', 'Citizen'),
(-19, 'jelena', 'jelena123', 'Jelena', 'Jelenić', '1999-04-12', 'Citizen'),
(-20, 'dejan', 'dejan123', 'Dejan', 'Dejanović', '1994-10-28', 'Citizen'),
(-21, 'snežana', 'snezana123', 'Snežana', 'Snežanić', '1993-05-15', 'Citizen'),
(-22, 'vladimir', 'vladimir123', 'Vladimir', 'Vladimirović', '1990-12-01', 'Citizen'),
(-23, 'andrej', 'andrej123', 'Andrej', 'Andrejović', '1992-07-19', 'Servicer')
ON CONFLICT DO NOTHING;

-- ===== DRZAVE / GRADOVI / ADRESE =====
INSERT INTO country (id, name, label) VALUES
(-1, 'Srbija', 'SRB'),
(-2, 'Hrvatska', 'HRV'),
(-3, 'Bosna i Hercegovina', 'BIH')
ON CONFLICT DO NOTHING;

INSERT INTO city (id, name, country_id) VALUES
(-1, 'Beograd', -1),
(-2, 'Novi Sad', -1),
(-3, 'Niš', -1),
(-4, 'Zagreb', -2),
(-5, 'Split', -2),
(-6, 'Sarajevo', -3),
(-7, 'Banja Luka', -3)
ON CONFLICT DO NOTHING;

INSERT INTO address (id, street, number) VALUES
(-1, 'Knez Mihailova', 10),
(-2, 'Bulevar Kralja Aleksandra', 50),
(-3, 'Nemanjina', 20),
(-4, 'Ulica', 30),
(-5, 'Obala', 15)
ON CONFLICT DO NOTHING;

INSERT INTO neighborhood (id, name, city_id) VALUES
(-1, 'Vračar', -1),
(-2, 'Stari Grad', -1),
(-3, 'Novi Beograd', -1),
(-4, 'Petrovaradin', -2),
(-5, 'Centar', -2),
(-6, 'Medijana', -3),
(-7, 'Centar', -4),
(-8, 'Gripe', -5),
(-9, 'Centar', -6),
(-10, 'Banjalučka Pivara', -7)
ON CONFLICT DO NOTHING;

INSERT INTO building (id, manager_id, address_id, neighborhood_id, city_id, number_of_floors) VALUES
(-1, -2, -3, -3, -1, 3),
(-2, -2, -4, -4, -2, 4)
ON CONFLICT DO NOTHING;

INSERT INTO floor (id, building_id, number) VALUES
(-1, -1, 1), (-2, -1, 2), (-3, -1, 3),
(-4, -2, 1), (-5, -2, 2), (-6, -2, 3), (-7, -2, 4)
ON CONFLICT DO NOTHING;

INSERT INTO apartment (id, floor_id, number) VALUES
(-1, -1, 101), (-2, -1, 102), (-3, -2, 201), (-4, -2, 202), (-5, -3, 301), (-6, -3, 302),
(-7, -4, 101), (-8, -4, 102), (-9, -5, 201), (-10, -5, 202), (-11, -5, 203), (-12, -6, 301),
(-13, -6, 302), (-14, -7, 401)
ON CONFLICT DO NOTHING;

INSERT INTO building_image (id, building_id, url) VALUES
(-1, -1, 'Images/Buildings/building1.jpg'),
(-2, -1, 'Images/Buildingso/building2.jpg'),
(-3, -2, 'Images/Buildingso/building1.jpg'),
(-4, -2, 'Images/Buildings/building2.jpg')
ON CONFLICT DO NOTHING;

INSERT INTO building_access_request (id, user_id, building_id, apartment_number, created_at, status) VALUES
(-1, -3, -1, 101, '2026-01-15', 'pending'),
(-2, -4, -1, 202, '2026-01-16', 'pending'),
(-3, -3, -1, 101, '2025-12-12', 'rejected'),
(-4, -3, -2, 401, '2025-12-15', 'pending'),
(-5, -3, -2, 301, '2026-01-16', 'pending'),
(-6, -4, -2, 302, '2026-01-18', 'pending'),
(-7, -4, -2, 401, '2026-01-20', 'approved')
ON CONFLICT DO NOTHING;

INSERT INTO building_membership (id, user_id, building_id, floor_number, apartment_number, join_date) VALUES
(-1, -4, -2, 4, 401, '2026-02-15')
ON CONFLICT DO NOTHING;

-- ===== ULICE =====
INSERT INTO street (id, name, start_number, end_number) VALUES
(-1, 'Knez Mihailova', 1, 100),
(-2, 'Bulevar Kralja Aleksandra', 10, 150),
(-3, 'Nemanjina', 5, 120),
(-4, 'Ilica', 1, 200),
(-5, 'Obala', 15, 180)
ON CONFLICT DO NOTHING;

-- ===== KVARTOVI =====
INSERT INTO district (id, coordinator_id, name, description, city_id, budget) VALUES
(-1, -5, 'Vračar', 'Istorijski deo Beograda...', -1, 500000.00),
(-2, -6, 'Stari Grad', 'Centralna opština...', -1, 450000.00),
(-3, -5, 'Novo Polje', 'Moderniji deo Novog Sada...', -2, 350000.00)
ON CONFLICT DO NOTHING;

INSERT INTO district_street (district_id, street_id) VALUES
(-1, -1), (-1, -2), (-2, -3), (-2, -4), (-3, -5)
ON CONFLICT DO NOTHING;

-- ===== GRADJANI I CLANSTVA =====
INSERT INTO citizen (id, user_id, address_id, current_district_id) VALUES
(-1, -7, -1, -1), (-2, -9, -2, -2), (-3, -10, -3, -3), (-4, -11, -3, -1), (-5, -12, -4, -2),
(-6, -13, -1, -1), (-7, -14, -2, -2), (-8, -15, -3, -3), (-9, -16, -1, -1), (-10, -17, -2, -2),
(-11, -18, -3, -3), (-12, -19, -1, -1), (-13, -20, -2, -2), (-14, -21, -3, -3), (-15, -22, -1, -1)
ON CONFLICT (user_id) DO NOTHING;

INSERT INTO district_membership (id, citizen_id, district_id, join_date, last_activity_date, is_prominent, is_trusted) VALUES
(-1, -1, -1, '2024-03-01', NULL, FALSE, FALSE),
(-2, -2, -2, '2024-04-15', NULL, FALSE, FALSE),
(-3, -3, -3, '2025-06-10', NULL, FALSE, FALSE),
(-4, -4, -1, '2026-01-20', NULL, FALSE, FALSE),
(-5, -5, -2, '2023-11-05', NULL, FALSE, FALSE),
(-6, -6, -1, '2026-03-01', '2026-05-06', TRUE, FALSE),
(-7, -7, -2, '2026-03-02', '2026-05-04', FALSE, TRUE),
(-8, -8, -3, '2026-03-03', '2026-04-20', FALSE, FALSE),
(-9, -9, -1, '2026-03-04', NULL, TRUE, TRUE),
(-10, -10, -2, '2026-03-05', '2026-04-28', FALSE, FALSE),
(-11, -11, -3, '2026-03-06', '2026-05-01', TRUE, FALSE),
(-12, -12, -1, '2026-03-07', '2026-04-15', FALSE, TRUE),
(-13, -13, -2, '2026-03-08', NULL, FALSE, FALSE),
(-14, -14, -3, '2026-03-09', '2026-04-25', TRUE, TRUE),
(-15, -15, -1, '2026-03-10', '2026-05-07', FALSE, FALSE)
ON CONFLICT DO NOTHING;

INSERT INTO district_access_request (id, citizen_id, district_id, created_at, status, rejection_reason) VALUES
(-1, -1, -1, '2026-02-22', 'pending', NULL),
(-2, -2, -2, '2026-02-23', 'pending', NULL),
(-3, -3, -3, '2026-02-24', 'pending', NULL),
(-4, -4, -3, '2026-02-25', 'pending', NULL),
(-6, -6, -1, '2026-03-01', 'approved', NULL),
(-7, -7, -2, '2026-03-02', 'approved', NULL),
(-15, -15, -1, '2026-03-10', 'approved', NULL)
ON CONFLICT DO NOTHING;

-- ===== SERVISI =====
INSERT INTO servicer_service (id, provider_id, name, description, payment_type, district_id) VALUES
(-1, -8, 'Popravka bojlera', 'Dijagnostika...', 0, -3),
(-2, -8, 'Montaža klime', 'Montaža...', 1, -3),
(-3, -23, 'Vodoinstalaže', 'Popravka i zamena cevi...', 0, -1),
(-4, -23, 'Elektroinstalacije', 'Reparacija el. instalacija...', 1, -1),
(-5, -8, 'Čišćenje prozora', 'Profesionalno čišćenje...', 0, -3),
(-6, -23, 'Maserstvo', 'Relaksaciono i terapijsko masiranje...', 1, -1),
(-7, -8, 'Preuređenje kuće', 'Kompletna renovacija...', 1, -3),
(-8, -23, 'Krovopokrivački radovi', 'Popravka i zamena krova...', 0, -1),
(-9, -8, 'IT podrška', 'Računarski servisi i podrška...', 1, -3),
(-10, -23, 'Obrada drveta', 'Preuređenje nameštaja...', 0, -1),
(-11, -8, 'Frizerski usluge', 'Profesionalna nega kose...', 0, -3),
(-12, -23, 'Vrtlarstvo', 'Uređenje bašte i zelenih površina...', 1, -1)
ON CONFLICT DO NOTHING;

INSERT INTO servicer_service_price (id, service_id, amount, valid_from, valid_to) VALUES
(-1, -1, 2500.00, '2026-04-01', '2026-12-31'),
(-2, -2, 18000.00, '2026-04-01', '2026-12-31')
ON CONFLICT DO NOTHING;

INSERT INTO servicer_forum (id, creator_id, title, description, creation_time, status) VALUES
(-1, -8, 'Šta raditi sa kamencem?', 'Opis...', '2026-04-10 10:00:00', 0)
ON CONFLICT DO NOTHING;

-- ===== ZAJEDNICKE PROSTORIJE =====
INSERT INTO shared_room (id, name, description, floor_id, building_id, rent_type) VALUES
(-1, 'Soba za sastanke', 'Opis...', -1, -1, 'OneDay'),
(-2, 'Teretana', 'Opis...', -3, -1, 'MultipleDays')
ON CONFLICT DO NOTHING;

INSERT INTO shared_room_booking (id, shared_room_id, booking_period) VALUES
(-1, -1, '[2026-06-06, 2026-06-06]'),
(-3, -2, '[2026-06-05, 2026-06-07]')
ON CONFLICT DO NOTHING;

INSERT INTO shared_room_booking_request (id, shared_room_id, resident_id, booking_period, status) VALUES
(-1, -1, -3, '[2026-06-06, 2026-06-06]', 'Pending'),
(-2, -1, -4, '[2026-06-07, 2026-06-07]', 'Pending'),
(-3, -2, -3, '[2026-06-05, 2026-06-07]', 'Pending'),
(-4, -2, -4, '[2026-06-08, 2026-06-09]', 'Pending'),
(-5, -2, -3, '[2026-06-10, 2026-06-10]', 'Pending')
ON CONFLICT DO NOTHING;

-- ===== OGLASI =====
INSERT INTO advertisement (id, resident_id, building_id, description, start_date, end_date, category, type, status) VALUES
(-1, -3, -1, 'Prodajem bicikl', '2026-06-01', '2026-06-10', 'Moving', 'Offering', 'Active'),
(-2, -3, -1, 'Tražim sobu za iznajmljivanje', '2026-06-05', '2026-06-15', 'Lending', 'Requesting', 'Archived'),
(-3, -4, -2, 'Poklanjam mačku', '2026-06-10', '2026-06-20', 'Lending', 'Requesting', 'Archived'),
(-4, -3, -2, 'Tražim pomoć oko selidbe', '2026-06-12', '2026-06-18', 'Moving', 'Requesting', 'Active'),
(-5, -3, -1, 'Poklanjam knjige', '2026-06-15', '2026-06-25', 'Lending', 'Offering', 'Active'),
(-7, -4, -2, 'Nudim usluge čišćenja', '2026-06-25', '2026-07-05', 'Other', 'Offering', 'Active')
ON CONFLICT DO NOTHING;

INSERT INTO time_slot (id, advertisement_id, date, start_time, end_time, is_available) VALUES
(-1, -1, '2026-06-01', '09:00', '10:00', TRUE),
(-2, -1, '2026-06-01', '10:00', '11:00', TRUE),
(-3, -2, '2026-06-05', '08:00', '09:00', TRUE),
(-4, -2, '2026-06-05', '09:00', '10:00', TRUE),
(-5, -7, '2026-06-25', '09:00', '10:00', TRUE)
ON CONFLICT DO NOTHING;

-- ===== DOGADJAJI (4.3 + originalni) =====
INSERT INTO district_event (id, organizer_citizen_id, district_id, title, description, date, start_time, duration, min_volunteers, status) VALUES
(-1,   -1, -1, 'Čišćenje parka Tašmajdan', '...', '2026-07-15', '09:00', '03:00:00', 3, 'Scheduled'),
(-3,   -1, -1, 'Uređenje igrališta', '...', '2026-04-01', '08:00', '04:00:00', 4, 'Finished'),
(-100, -1, -1, 'Sadnja drveća u parku', 'Organizujemo sadnju novih sadnica u parku Tašmajdan. Potrebni su nam volonteri koji će pomoći oko kopanja i sadnje.', '2026-06-20', '10:00', '02:00:00', 3, 'Preparation'),
(-101, -1, -1, 'Čišćenje fasade zgrade', 'Akcija čišćenja i osvežavanja fasade stambene zgrade u ulici Knez Mihailova.', '2026-06-25', '08:00', '04:00:00', 2, 'Scheduled'),
(-102, -1, -1, 'Kvartovski reciklažni dan', 'Prikupljanje i sortiranje reciklabilnog otpada u kvartu.', '2026-05-10', '09:00', '03:00:00', 2, 'Finished'),
(-103, -1, -1, 'Popravka klupe u parku', 'Planirano popravka drvenih klupa, ali nismo skupili dovoljno volontera.', '2026-05-18', '10:00', '02:00:00', 5, 'Canceled'),
(-104, -9, -1, 'Uređenje cvećnjaka',    'Sadnja cveća oko ulaza u zgradu.',         '2026-04-05', '10:00', '02:00:00', 1, 'Finished'),
(-105, -9, -1, 'Bojenje ograde',         'Farbanje metalne ograde u ulici.',         '2026-04-12', '09:00', '03:00:00', 1, 'Finished'),
(-106, -9, -1, 'Krečenje stepeništa',    'Krečenje zajedničkih prostora.',           '2026-04-20', '08:00', '04:00:00', 1, 'Finished'),
(-107, -9, -1, 'Čišćenje podruma',       'Iznošenje starih stvari iz podruma.',      '2026-04-28', '10:00', '03:00:00', 1, 'Finished'),
(-108, -9, -1, 'Popravka brave',         'Popravka ulaznih vrata zgrade.',           '2026-05-05', '11:00', '01:00:00', 1, 'Finished'),
(-109, -9, -1, 'Zamena sijalica',        'Zamena sijalica u hodniku.',               '2026-05-12', '10:00', '01:00:00', 1, 'Finished'),
(-110, -9, -1, 'Montaža table',          'Postavljanje table sa imenima stanara.',   '2026-05-15', '10:00', '01:00:00', 1, 'Finished')
ON CONFLICT DO NOTHING;

INSERT INTO district_event_item (id, event_id, name, assigned_citizen_id) VALUES
(-1,   -1,   'Kese za smeće',    -1),
(-6,   -3,   'Farba (crvena)',   -1),
(-100, -100, 'Ašovi (2 komada)', NULL),
(-101, -100, 'Sadnice (kesice)', -4),
(-102, -100, 'Rukavice',         NULL),
(-103, -100, 'Kante za vodu',    NULL),
(-104, -101, 'Četke za bojenje', -6),
(-105, -101, 'Boja (bela, 5L)',  -9),
(-106, -102, 'Kese za reciklažu',-6),
(-107, -102, 'Rukavice',         -12),
(-108, -103, 'Alat za popravku', NULL),
(-109, -103, 'Lakovi i boje',    NULL),
(-110, -104, 'Cveće',            -9),
(-111, -105, 'Farba',            -9),
(-112, -106, 'Kreč',             -9),
(-113, -107, 'Vreće za smeće',   -9),
(-114, -108, 'Alat',             -9),
(-115, -109, 'Sijalice',         -9),
(-116, -110, 'Tabla',            -9)
ON CONFLICT DO NOTHING;

INSERT INTO district_event_application (id, citizen_id, event_id, was_present) VALUES
(-1,   -1,  -1,   NULL),
(-4,   -1,  -3,   TRUE),
(-100, -4,  -100, NULL),
(-101, -6,  -101, NULL),
(-102, -9,  -101, NULL),
(-103, -6,  -102, TRUE),
(-104, -12, -102, FALSE),
(-105, -9,  -104, TRUE),
(-106, -9,  -105, TRUE),
(-107, -9,  -106, TRUE),
(-108, -9,  -107, TRUE),
(-109, -9,  -108, TRUE),
(-110, -9,  -109, TRUE),
(-111, -9,  -110, TRUE)
ON CONFLICT DO NOTHING;

INSERT INTO district_event_application_item (application_id, event_item_id) VALUES
(-1,   -1),
(-4,   -6),
(-100, -101),
(-101, -104),
(-102, -105),
(-103, -106),
(-104, -107),
(-105, -110),
(-106, -111),
(-107, -112),
(-108, -113),
(-109, -114),
(-110, -115),
(-111, -116)
ON CONFLICT DO NOTHING;

-- ===== SASTANCI I GLASANJE (4.5 + originalni) =====
INSERT INTO district_meeting (id, district_id, subject, hold_time, date_range_start, date_range_end, final_date, status) VALUES
(-1,   -1, 'WelcomingNewCitizens',        '18:00', '2026-06-01', '2026-06-15', '2026-06-10', 'Scheduled'),
(-100, -1, 'MotivatingInactiveCitizens',  '19:00', '2026-06-10', '2026-06-20', NULL,         'Preparation'),
(-101, -1, 'WelcomingNewCitizens',        '18:30', '2026-06-05', '2026-06-18', NULL,         'Preparation'),
(-102, -1, 'WelcomingNewCitizens',        '17:00', '2026-05-20', '2026-05-30', '2026-05-25', 'Scheduled')
ON CONFLICT DO NOTHING;

INSERT INTO district_meeting_vote (id, citizen_id, meeting_id, preferred_date) VALUES
(-1,   -1, -1,   '2026-06-10'),
(-100, -4, -100, '2026-06-12'),
(-101, -6, -100, '2026-06-15'),
(-102, -9, -100, '2026-06-12'),
(-103, -1, -101, '2026-06-07')
ON CONFLICT DO NOTHING;

INSERT INTO problem(id, reporter_id, building_id, description, priority_level, created_at, status) VALUES
(-1, -3, -1, 'Problem sa liftom', 'Low', '2026-06-01', 'Unresolved'),
(-2, -4, -1, 'Problem sa grejanjem', 'High', '2026-06-02', 'Resolved'),
(-3, -3, -1, 'Problem sa vodom', 'Medium', '2026-06-03', 'OptionallyResolved'),
(-4, -3, -2, 'Problem sa prozorima', 'Low', '2026-06-04', 'Unresolved'),
(-5, -4, -2, 'Problem sa strujom', 'High', '2026-06-05', 'Resolved'),
(-6, -3, -2, 'Problem sa parkiranjem', 'Medium', '2026-06-06', 'OptionallyResolved'),
(-7, -4, -1, 'Problem sa buđavim zidovima', 'Low', '2026-06-07', 'Unresolved'),
(-8, -3, -1, 'Problem sa bukom', 'Medium', '2026-06-08', 'Unresolved');
