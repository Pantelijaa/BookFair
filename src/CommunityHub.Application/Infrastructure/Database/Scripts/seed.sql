ALTER TABLE district_meeting ALTER COLUMN subject TYPE character varying(50);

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
(-23, 'andrej', 'andrej123', 'Andrej', 'Andrejović', '1992-07-19', 'Servicer'),
(-24, 'maja', 'maja123', 'Maja', 'Majić', '2000-03-15', 'Resident'),
(-23, 'andrej', 'andrej123', 'Andrej', 'Andrejović', '1992-07-19', 'Servicer'),
(-30, 'novi_gradjanin', 'novi123',  'Novi',     'Novković',   '1999-01-10', 'Citizen'),
(-31, 'neaktivan1', 'neakt123', 'Neaktivan', 'Neaktivić', '1988-03-15', 'Citizen'),
(-32, 'aktivan1', 'aktiv123', 'Aktivan',  'Aktivović',  '1990-06-20', 'Citizen'),
(-33, 'istaknut1', 'istaknuti123','Istaknut','Istaknović','1985-09-05', 'Citizen'),
(-34, 'poverenje1', 'pover123', 'Poverenje','Poverović',  '1982-12-01', 'Citizen'),
(-35, 'stanar', 'stanar123', 'Stanar',   'Stanarović', '1995-04-20', 'Resident'),
(-36, 'andrej123', 'andrej1234', 'Andrej',   'Andrejović', '1992-07-19', 'Resident'),
(-37, 'aleksa', 'aleksa123', 'Aleksa',   'Aleksandrovic', '1990-01-01', 'Resident'),
(-38, 'milan123', 'milan1234', 'Milan',    'Milanović',  '1994-02-13', 'Resident'),
(-39, 'jovana123', 'jovana1234', 'Jovana',   'Jovanović', '1999-11-30', 'Resident'),
(-40, 'lana','lana123', 'Lana', 'Lanić', '1997-05-10', 'Resident'),
(-41, 'milos' , 'milos123', 'Milos', 'Milović', '1993-08-25', 'Resident')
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
(-1, -1, 1), 
(-2, -1, 2), 
(-3, -1, 3),
(-4, -2, 1), 
(-5, -2, 2), 
(-6, -2, 3), 
(-7, -2, 4)
ON CONFLICT DO NOTHING;

INSERT INTO apartment (id, floor_id, number) VALUES
(-1, -1, 101),
(-2, -1, 102),
(-3, -2, 201),
(-4, -2, 202),
(-5, -3, 301),
(-6, -3, 302),
(-7, -4, 101),
(-8, -4, 102),
(-9, -5, 201),
(-10, -5, 202),
(-11, -5, 203),
(-12, -6, 301),
(-13, -6, 302),
(-14, -7, 401),
(-15, -1, 103),
(-16, -1, 104),
(-17, -1, 105),
(-16, -2, 203),
(-18, -2, 204),
(-19, -2, 205),
(-20, -3, 303),
(-21, -3, 304),
(-22, -3, 305)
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
(-7, -4, -2, 401, '2026-01-20', 'approved'),
(-8, -3, -1, 101, '2026-01-18', 'approved'),
(-9, -4, -1, 201, '2026-01-19', 'approved'),
(-10, -24, -1, 301, '2026-01-20', 'approved'),
(-11, -35, -1, 102, '2026-01-21', 'pending'),
(-12, -36, -1, 105, '2026-01-22', 'pending'),
(-13, -37, -1, 203, '2026-01-23', 'pending'),
(-14, -38, -1, 204, '2026-01-24', 'pending'),
(-15, -39, -1, 205, '2026-01-25', 'pending'),
(-16, -40, -1, 303, '2026-01-26', 'approved'),
(-17, -41, -1, 304, '2026-01-27', 'approved')
ON CONFLICT DO NOTHING;

INSERT INTO building_membership(id, user_id, building_id, floor_number, apartment_number, join_date) VALUES
(-1, -4, -2, 4, 401, '2026-02-15'),
(-2, -3, -1, 1, 101, '2026-01-20'),
(-3, -4, -1, 2, 201, '2026-01-22'),
(-4, -24, -1, 3, 301, '2026-02-01'),
(-5, -40, -1, 3, 303, '2026-02-10'),
(-6, -41, -1, 3, 304, '2026-02-12')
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
(-11, -18, -3, -3), (-12, -19, -1, -1), (-13, -20, -2, -2), (-14, -21, -3, -3), (-15, -22, -1, -1),
(-30, -30, -1, -1), (-31, -31, -1, -1), (-32, -32, -1, -1), (-33, -33, -1, -1), (-34, -34, -1, -1)
ON CONFLICT (user_id) DO NOTHING;

INSERT INTO district_membership (id, citizen_id, district_id, join_date, last_activity_date, is_prominent, is_trusted) VALUES
(-1, -1, -1, '2024-03-01', NULL, FALSE, FALSE),
(-2, -2, -2, '2024-04-15', NULL, FALSE, FALSE),
(-3, -3, -3, '2025-06-10', NULL, FALSE, FALSE),
(-4, -4, -1, '2026-01-20', NULL, FALSE, FALSE),
(-5, -5, -2, '2023-11-05', NULL, FALSE, FALSE),
(-6, -6, -1, '2023-03-01', '2026-05-06', TRUE, FALSE),
(-7, -7, -2, '2023-03-02', '2026-05-04', FALSE, TRUE),
(-8, -8, -3, '2023-03-03', '2026-04-20', FALSE, FALSE),
(-9, -9, -1, '2023-03-04', NULL, TRUE, TRUE),
(-10, -10, -2, '2023-03-05', '2026-04-28', FALSE, FALSE),
(-11, -11, -3, '2023-03-06', '2026-05-01', TRUE, FALSE),
(-12, -12, -1, '2023-03-07', '2026-04-15', FALSE, TRUE),
(-13, -13, -2, '2026-03-08', NULL, FALSE, FALSE),
(-14, -14, -3, '2026-03-09', '2026-04-25', TRUE, TRUE),
(-15, -15, -1, '2026-03-10', '2026-05-07', FALSE, FALSE),
(-30, -30, -1, '2026-02-01', NULL, FALSE, FALSE),
(-31, -31, -1, '2024-01-01', NULL, FALSE, FALSE),
(-32, -32, -1, '2023-06-01', NULL, FALSE, FALSE),
(-33, -33, -1, '2022-01-01', NULL, FALSE, FALSE),
(-34, -34, -1, '2021-01-01', NULL, FALSE, FALSE)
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
(-2, -2, 18000.00, '2026-04-01', '2026-12-31'),
(-3,-4,10.0,'2026-04-01','2026-04-18'),
(-4,-4,100.0,'2026-04-19','2026-04-20'),
(-5,-4,1000.0,'2026-04-21','2026-04-22'),
(-6,-4,10000.0,'2026-04-23','2026-04-24')
ON CONFLICT DO NOTHING;

INSERT INTO servicer_forum (id, creator_id, title, description, creation_time, status) VALUES
(-1, -8, 'Šta raditi sa kamencem?', 'Opis...', '2026-04-10 10:00:00', 0)
ON CONFLICT DO NOTHING;

-- ===== ZAJEDNICKE PROSTORIJE =====
INSERT INTO shared_room (id, name, description, floor_id, building_id, rent_type) VALUES
(-1, 'Soba za sastanke', 'Opis...', -1, -1, 'OneDay'),
(-2, 'Teretana', 'Opis...', -3, -1, 'MultipleDays'),
(-3, 'ostava 2', 'Opis...', -3, -1, 'OneDay'),
(-4, 'Soba za sastanke', 'Opis...', -7, -2, 'OneDay'),
(-5, 'Ostava', 'Opis...', -2, -1, 'MultipleDays')
ON CONFLICT DO NOTHING;

INSERT INTO shared_room_booking (id, shared_room_id, booking_period) VALUES
(-1, -1, '[2026-06-06, 2026-06-06]'),
(-2, -2, '[2026-06-05, 2026-06-07]'),
(-3, -1, '[2026-07-10, 2026-07-10]'),
(-4, -2, '[2026-06-15, 2026-06-19]'),
(-5, -2, '[2026-06-03, 2026-06-07]'),
(-6, -1, '[2026-08-20, 2026-08-20]'),
(-7, -1, '[2026-06-12, 2026-06-12]'),
(-8, -1, '[2026-06-15, 2026-06-15]'),
(-9, -4, '[2026-10-01, 2026-10-01]'),
(-10, -1, '[2026-06-08, 2026-06-08]')
ON CONFLICT DO NOTHING;

INSERT INTO shared_room_booking_request(id, shared_room_id, resident_id, booking_period, original_booking_period, status) VALUES
(-1, -1, -3, '[2026-06-06, 2026-06-09]', NULL,                              'Pending'),
(-2, -1, -4, '[2026-06-07, 2026-06-10]', NULL,                              'Pending'),
(-3, -2, -3, '[2026-06-05, 2026-06-07]', NULL,                              'Pending'),
(-4, -2, -4, '[2026-06-08, 2026-06-09]', NULL,                              'Pending'),
(-5, -2, -3, '[2026-06-10, 2026-06-12]', NULL,                              'Pending'),
(-6, -2, -3, '[2026-09-22, 2026-09-26]', '[2026-09-20, 2026-09-24]',        'DateChange'),
(-7, -1, -4, '[2026-08-10, 2026-08-15]', NULL,                              'Pending'),
(-8, -1, -4, '[2026-08-15, 2026-08-15]', '[2026-08-20, 2026-08-20]',        'DateChange'),
(-9, -2, -3, '[2026-10-03, 2026-10-07]', '[2026-10-01, 2026-10-05]',        'DateChange');

-- ===== DOGAĐAJI =====
INSERT INTO district_event (id, organizer_citizen_id, district_id, title, description, date, start_time, duration, min_volunteers, status) VALUES
(-1,   -1, -1, 'Čišćenje parka Tašmajdan', '...', '2026-07-15', '09:00', '03:00:00', 3, 'Scheduled'),
(-3,   -1, -1, 'Uređenje igrališta', '...', '2026-04-01', '08:00', '04:00:00', 4, 'Finished'),
(-100, -1, -1, 'Sadnja drveća u parku', 'Organizujemo sadnju novih sadnica u parku Tašmajdan...', '2026-06-20', '10:00', '02:00:00', 3, 'Preparation'),
(-101, -1, -1, 'Čišćenje fasade zgrade', 'Akcija čišćenja i osvežavanja fasade stambene zgrade...', '2026-06-25', '08:00', '04:00:00', 2, 'Scheduled'),
(-102, -1, -1, 'Kvartovski reciklažni dan', 'Prikupljanje i sortiranje reciklabilnog otpada u kvartu.', '2026-05-10', '09:00', '03:00:00', 2, 'Finished'),
(-103, -1, -1, 'Popravka klupe u parku', 'Planirano popravka drvenih klupa, ali nismo skupili dovoljno volontera.', '2026-05-18', '10:00', '02:00:00', 5, 'Canceled'),
(-104, -9, -1, 'Uređenje cvećnjaka',    'Sadnja cveća oko ulaza u zgradu.',          '2026-04-05', '10:00', '02:00:00', 1, 'Finished'),
(-105, -9, -1, 'Bojenje ograde',         'Farbanje metalne ograde u ulici.',          '2026-04-12', '09:00', '03:00:00', 1, 'Finished'),
(-106, -9, -1, 'Krečenje stepeništa',    'Krečenje zajedničkih prostora.',            '2026-04-20', '08:00', '04:00:00', 1, 'Finished'),
(-107, -9, -1, 'Čišćenje podruma',       'Iznošenje starih stvari iz podruma.',       '2026-04-28', '10:00', '03:00:00', 1, 'Finished'),
(-108, -9, -1, 'Popravka brave',         'Popravka ulaznih vrata zgrade.',            '2026-05-05', '11:00', '01:00:00', 1, 'Finished'),
(-109, -9, -1, 'Zamena sijalica',        'Zamena sijalica u hodniku.',                '2026-05-12', '10:00', '01:00:00', 1, 'Finished'),
(-110, -9, -1, 'Montaža table',          'Postavljanje table sa imenima stanara.',    '2026-05-15', '10:00', '01:00:00', 1, 'Finished'),
(-200, -31, -1, 'Akcija -31 org #1', 'Čišćenje ulaze', '2025-03-10', '10:00', '02:00:00', 1, 'Finished'),
(-210, -32, -1, 'Akcija -32 org #1', 'Farbanje ograde', '2025-01-15', '09:00', '03:00:00', 1, 'Finished'),
(-211, -32, -1, 'Akcija -32 org #2', 'Krečenje hodnika', '2025-02-20', '08:00', '04:00:00', 1, 'Finished'),
(-212, -32, -1, 'Akcija -32 org #3', 'Sadnja cveća', '2025-03-25', '10:00', '02:00:00', 1, 'Finished'),
(-220, -33, -1, 'Akcija -33 org #1', 'Čišćenje dvorišta',   '2024-04-10', '09:00', '03:00:00', 1, 'Finished'),
(-221, -33, -1, 'Akcija -33 org #2', 'Popravka klupe',      '2024-05-15', '10:00', '02:00:00', 1, 'Finished'),
(-222, -33, -1, 'Akcija -33 org #3', 'Uređenje žardinjere', '2024-06-20', '09:00', '02:00:00', 1, 'Finished'),
(-223, -33, -1, 'Akcija -33 org #4', 'Zamena sijalica hodnik','2024-07-10','10:00', '01:00:00', 1, 'Finished'),
(-224, -33, -1, 'Akcija -33 org #5', 'Čišćenje podruma',    '2024-08-05', '08:00', '03:00:00', 1, 'Finished'),
(-225, -33, -1, 'Akcija -33 org #6', 'Farbanje ograde',     '2024-09-10', '09:00', '03:00:00', 1, 'Finished'),
(-226, -33, -1, 'Akcija -33 org #7', 'Sadnja cveća',        '2024-10-15', '10:00', '02:00:00', 1, 'Finished'),
(-227, -33, -1, 'Akcija -33 org #8', 'Krečenje ulaza',      '2024-11-20', '08:00', '04:00:00', 1, 'Finished'),
(-228, -33, -1, 'Akcija -33 org #9', 'Montaža klupa',       '2024-12-05', '09:00', '02:00:00', 1, 'Finished'),
(-229, -33, -1, 'Akcija -33 org #10','Čišćenje fasade 2',   '2025-01-10', '08:00', '03:00:00', 1, 'Finished'),
(-240, -34, -1, 'Akcija -34 org #1', 'Uređenje parka',       '2023-03-10', '09:00', '03:00:00', 1, 'Finished'),
(-241, -34, -1, 'Akcija -34 org #2', 'Bojenje ograde',        '2023-04-15', '09:00', '03:00:00', 1, 'Finished'),
(-242, -34, -1, 'Akcija -34 org #3', 'Sadnja drveća',         '2023-05-20', '10:00', '04:00:00', 1, 'Finished'),
(-243, -34, -1, 'Akcija -34 org #4', 'Krečenje stepeništa',   '2023-06-10', '08:00', '04:00:00', 1, 'Finished'),
(-244, -34, -1, 'Akcija -34 org #5', 'Čišćenje fasade',       '2023-07-05', '08:00', '05:00:00', 1, 'Finished'),
(-245, -34, -1, 'Akcija -34 org #6', 'Reciklažna akcija',     '2023-08-20', '09:00', '03:00:00', 1, 'Finished'),
(-246, -34, -1, 'Akcija -34 org #7', 'Montaža info table',    '2023-09-15', '10:00', '02:00:00', 1, 'Finished'),
(-247, -34, -1, 'Akcija -34 org #8', 'Postavljanje klupa',   '2023-10-10', '09:00', '02:00:00', 1, 'Finished'),
(-248, -34, -1, 'Akcija -34 org #9', 'Farbanje ograde 2',    '2023-11-05', '09:00', '03:00:00', 1, 'Finished'),
(-249, -34, -1, 'Akcija -34 org #10','Čišćenje kanala',      '2023-12-01', '08:00', '04:00:00', 1, 'Finished'),
(-300, -1, -1, 'Priprema - nema vol. niti stavki', 'Događaj u pripremi...', '2026-07-10', '10:00', '03:00:00', 3, 'Preparation'),
(-301, -1, -1, 'Priprema - dovoljno vol., čeka se poslednja stavka', 'Ima dovoljno volontera...', '2026-07-15', '09:00', '02:00:00', 3, 'Preparation'),
(-302, -1, -1, 'Priprema - sve stavke ok, čekaju se volonteri', 'Sve stavke preuzete...', '2026-07-20', '11:00', '02:00:00', 2, 'Preparation'),
(-303, -1, -1, 'Zakazan - uslov ispunjen', 'Zakazan događaj...', '2026-07-25', '09:00', '04:00:00', 2, 'Scheduled'),
(-304, -1, -1, 'Otkazan - nedovoljno volontera', 'Otkazan jer nisu prijavljeni...', '2026-05-28', '10:00', '03:00:00', 3, 'Canceled'),
(-305, -1, -1, 'Otkazan - neoznačene stavke', 'Otkazan jer nisu sve stavke...', '2026-05-29', '10:00', '02:00:00', 1, 'Canceled'),
(-306, -1, -1, 'Završen - organizator beleži prisustvo', 'Završen događaj...', '2026-05-25', '09:00', '03:00:00', 2, 'Finished')
ON CONFLICT DO NOTHING;

-- ===== STAVKE ZA DOGAĐAJE =====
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
(-110, -104, 'Cveće',             -9),
(-111, -105, 'Farba',             -9),
(-112, -106, 'Kreč',              -9),
(-113, -107, 'Vreće za smeće',   -9),
(-114, -108, 'Alat',              -9),
(-115, -109, 'Sijalice',         -9),
(-116, -110, 'Tabla',             -9),
(-200, -200, 'Kese za smeće', -31),
(-210, -210, 'Farba', -32),
(-211, -211, 'Kreč', -32),
(-212, -212, 'Sadnice', -32),
(-220, -220, 'Metla i lopata', -33),
(-221, -221, 'Alat za popravku', -33),
(-222, -222, 'Cveće', -33),
(-223, -223, 'Sijalice', -33),
(-224, -224, 'Vreće za smeće', -33),
(-225, -225, 'Farba', -33),
(-226, -226, 'Sadnice', -33),
(-227, -227, 'Kreč', -33),
(-228, -228, 'Klupe (delovi)', -33),
(-229, -229, 'Četke', -33),
(-240, -240, 'Alat', -34),
(-241, -241, 'Farba', -34),
(-242, -242, 'Sadnice', -34),
(-243, -243, 'Kreč', -34),
(-244, -244, 'Četke', -34),
(-245, -245, 'Kese', -34),
(-246, -246, 'Tabla', -34),
(-300, -300, 'Metla i lopata',  NULL),
(-301, -300, 'Kese za smeće',   NULL),
(-302, -300, 'Rukavice',        NULL),
(-310, -301, 'Farba bela 5L',    -1),
(-311, -301, 'Četke za farbanje',-4),
(-312, -301, 'Zaštitna folija',  NULL),
(-320, -302, 'Ašov',     -1),
(-321, -302, 'Rukavice', -9),
(-330, -303, 'Kese za reciklažu', -1),
(-331, -303, 'Markeri',           -6),
(-340, -304, 'Alat za popravku', -1),
(-341, -304, 'Boja',              NULL),
(-350, -305, 'Kreč',               -1),
(-351, -305, 'Četke za kreč',     NULL),
(-360, -306, 'Vreće za smeće',    -1),
(-361, -306, 'Rukavice',          -6)
ON CONFLICT DO NOTHING;

-- ===== APLIKACIJE ZA DOGAĐAJE =====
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
(-111, -9,  -110, TRUE),
(-200, -31, -200, TRUE),
(-201, -31, -104, TRUE),
(-210, -32, -210, TRUE),
(-211, -32, -211, TRUE),
(-212, -32, -212, TRUE),
(-213, -32, -105, TRUE),
(-214, -32, -106, TRUE),
(-215, -32, -107, TRUE),
(-216, -32, -108, TRUE),
(-220, -33, -220, TRUE),
(-221, -33, -221, TRUE),
(-222, -33, -222, TRUE),
(-223, -33, -223, TRUE),
(-224, -33, -224, TRUE),
(-225, -33, -104, TRUE),
(-226, -33, -105, TRUE),
(-227, -33, -106, TRUE),
(-228, -33, -107, TRUE),
(-229, -33, -108, TRUE),
(-230, -33, -109, TRUE),
(-231, -33, -110, TRUE),
(-240, -34, -240, TRUE),
(-241, -34, -241, TRUE),
(-242, -34, -242, TRUE),
(-243, -34, -243, TRUE),
(-244, -34, -244, TRUE),
(-245, -34, -245, TRUE),
(-246, -34, -246, TRUE),
(-247, -34, -104, TRUE),
(-248, -34, -105, TRUE),
(-249, -34, -106, TRUE),
(-250, -34, -107, TRUE),
(-251, -34, -108, TRUE),
(-252, -34, -109, TRUE),
(-253, -34, -110, TRUE),
(-254, -34, -200, TRUE),
(-255, -34, -210, TRUE),
(-301, -4,  -301, NULL),
(-302, -6,  -301, NULL),
(-312, -1,  -302, NULL),
(-320, -1,  -303, NULL),
(-321, -6,  -303, NULL),
(-331, -1,  -304, NULL),
(-341, -1,  -305, NULL),
(-350, -1,  -306, TRUE),
(-351, -6,  -306, FALSE),
(-352, -9,  -306, TRUE),
(-260, -6,  -1,   NULL),
(-261, -9,  -1,   NULL)
ON CONFLICT DO NOTHING;

-- ===== VEZA APLIKACIJA I STAVKI =====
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
(-111, -116),
(-200, -200),
(-210, -210),
(-211, -211),
(-212, -212),
(-220, -220),
(-221, -221),
(-222, -222),
(-223, -223),
(-224, -224),
(-240, -240),
(-241, -241),
(-242, -242),
(-243, -243),
(-244, -244),
(-245, -245),
(-246, -246),
(-301, -310),
(-302, -311),
(-312, -320),
(-320, -330),
(-321, -331),
(-331, -340),
(-341, -350),
(-350, -360),
(-351, -361)
ON CONFLICT DO NOTHING;

-- ===== SASTANCI =====
INSERT INTO district_meeting (id, district_id, subject, hold_time, date_range_start, date_range_end, final_date, status) VALUES
(-1, -1, 'WelcomingNewCitizens', '18:00', '2026-06-01', '2026-06-15', '2026-06-10', 'Scheduled'),
(-2, -1, 'WelcomingNewCitizens', '18:00', '2026-05-19', '2026-06-15', NULL, 'Preparation'),
(-3, -1, 'WelcomingNewCitizens', '18:00', '2026-05-19', '2026-06-15', NULL, 'Preparation'),
(-4, -1, 'WelcomingNewCitizens', '18:00', '2026-05-19', '2026-06-15', NULL, 'Preparation'),
(-200, -1, 'WelcomingNewCitizens',       '18:00', '2026-06-10', '2026-06-25', NULL, 'Preparation'),
(-201, -1, 'MotivatingInactiveCitizens', '08:00', '2026-06-01', '2026-06-10', NULL, 'Preparation'),
(-202, -1, 'WelcomingNewCitizens',       '19:00', '2026-06-05', '2026-06-20', '2026-06-12', 'Scheduled'),
(-203, -1, 'MotivatingInactiveCitizens', '17:30', '2026-07-01', '2026-07-15', NULL, 'Preparation'),
(-204, -1, 'WelcomingNewCitizens',       '10:00', '2026-04-01', '2026-04-10', NULL, 'Canceled')
ON CONFLICT DO NOTHING;

INSERT INTO shared_room_booking_request(id, shared_room_id, resident_id, booking_period, original_booking_period, status) VALUES
(-1, -1, -3, '[2026-06-06, 2026-06-06]', NULL,                              'Pending'),
(-2, -1, -4, '[2026-06-07, 2026-06-07]', NULL,                              'Pending'),
(-3, -2, -3, '[2026-06-05, 2026-06-07]', NULL,                              'Pending'),
(-4, -2, -4, '[2026-06-08, 2026-06-09]', NULL,                              'Pending'),
(-5, -2, -3, '[2026-06-10, 2026-06-10]', NULL,                              'Pending'),
(-6, -2, -3, '[2026-09-22, 2026-09-26]', '[2026-09-20, 2026-09-24]',        'DateChange'),
(-7, -1, -4, '[2026-08-10, 2026-08-10]', NULL,                              'Pending'),
(-8, -1, -4, '[2026-08-15, 2026-08-15]', '[2026-08-20, 2026-08-20]',        'DateChange'),
(-9, -2, -3, '[2026-10-03, 2026-10-07]', '[2026-10-01, 2026-10-05]',        'DateChange');
-- ===== REZERVACIJE PROSTORIJA =====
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
(-6, -3, -1, 'Nudim pomoć za selidbu, imam kombi i snagu', '2026-06-01', '2026-06-10', 'Moving', 'Offering', 'Active'),
(-7, -4, -2, 'Nudim usluge čišćenja', '2026-06-25', '2026-07-05', 'Other', 'Offering', 'Active'),
(-8, -4, -1, 'Trebam pomoć sa selidbom nameštaja', '2026-06-01', '2026-06-10', 'Moving', 'Requesting', 'Active')
(-7, -4, -2, 'Nudim usluge čišćenja', '2026-06-25', '2026-07-05', 'Other', 'Offering', 'Active')
ON CONFLICT DO NOTHING;

-- ===== GLASOVI ZA SASTANCE =====
INSERT INTO district_meeting_vote (id, citizen_id, meeting_id, preferred_date) VALUES
(-1, -1, -1, '2026-06-10'),
(-2, -1, -2, '2026-05-19'),
(-3, -1, -3, '2026-05-19'),
(-4, -2, -2, '2026-05-20'),
(-200, -1,  -200, '2026-06-12'),
(-201, -4,  -200, '2026-06-15'),
(-202, -6,  -200, '2026-06-12'),
(-210, -1, -201, '2026-06-03'),
(-211, -9, -201, '2026-06-05'),
(-220, -1,  -202, '2026-06-12'),
(-221, -4,  -202, '2026-06-12'),
(-222, -6,  -202, '2026-06-10'),
(-230, -1,  -203, '2026-07-05'),
(-231, -4,  -203, '2026-07-08'),
(-232, -6,  -203, '2026-07-05'),
(-233, -9,  -203, '2026-07-10'),
(-234, -12, -203, '2026-07-05')
ON CONFLICT DO NOTHING;

-- ===== TERMINI =====
INSERT INTO time_slot (id, advertisement_id, date, start_time, end_time, is_available) VALUES
(-1, -1, '2026-06-01', '09:00', '10:00', TRUE),
(-2, -1, '2026-06-01', '10:00', '11:00', TRUE),
(-3, -2, '2026-06-05', '08:00', '09:00', TRUE),
(-4, -2, '2026-06-05', '09:00', '10:00', TRUE),
(-5, -7, '2026-06-25', '09:00', '10:00', TRUE)
ON CONFLICT DO NOTHING;

-- Seed podataka za 4.7 - primeri recenzija (pretpostavlja da postoje citizen_id=1,2,3 i district_id=1)
INSERT INTO coordinator_review (citizen_id, district_id, rating, explanation, created_at, report_count, is_removed)
VALUES
    (-1, -1, 5, NULL,                               NOW() - INTERVAL '10 days', 0, FALSE),
    (-2, -1, 4, NULL,                               NOW() - INTERVAL '8 days',  0, FALSE),
    (-3, -1, 2, 'Koordinator nije dostupan.',       NOW() - INTERVAL '5 days',  0, FALSE)
    ON CONFLICT DO NOTHING;


-- Obrisi stare kategorije i resetuj (zbog ON CONFLICT DO NOTHING koji ne update-uje)
DELETE FROM district_expense WHERE category_id IN (SELECT id FROM district_category);
DELETE FROM donation WHERE category_id IN (SELECT id FROM district_category WHERE id < 0);
DELETE FROM district_category WHERE id < 0;

INSERT INTO district_category (id, district_id, name) VALUES
-- Kvart -1: sve 6 kategorija iz specifikacije
(-1,  -1, 'Uređenje ulica'),
(-2,  -1, 'Uređenje parkova'),
(-3,  -1, 'Rasveta'),
(-4,  -1, 'Čistoća'),
(-5,  -1, 'Zelenilo'),
(-6,  -1, 'Hitne popravke'),
-- Kvart -2
(-7,  -2, 'Uređenje ulica'),
(-8,  -2, 'Uređenje parkova'),
(-9,  -2, 'Rasveta'),
(-10, -2, 'Čistoća'),
(-11, -2, 'Zelenilo'),
(-12, -2, 'Hitne popravke'),
-- Kvart -3
(-13, -3, 'Uređenje ulica'),
(-14, -3, 'Uređenje parkova'),
(-15, -3, 'Rasveta'),
(-16, -3, 'Čistoća'),
(-17, -3, 'Zelenilo'),
(-18, -3, 'Hitne popravke')
ON CONFLICT DO NOTHING;

-- Seed podataka za 4.8 - donacije za kvart -1
INSERT INTO donation (citizen_id, amount, category_id, donated_at)
VALUES
    (-1, 5000.00,  -1, NOW() - INTERVAL '30 days'),
    (-2, 3000.00,  -2, NOW() - INTERVAL '20 days'),
    (-3, 1500.00,  -3, NOW() - INTERVAL '10 days'),
    (-1, 2000.00,  -4, NOW() - INTERVAL '5 days'),
    (-2, 1000.00,  -5, NOW() - INTERVAL '3 days'),
    (-3,  800.00,  -6, NOW() - INTERVAL '1 days')
ON CONFLICT DO NOTHING;

-- Ažurirati budžet kvarta na osnovu donacija (po kvartu, kroz kategoriju)
UPDATE district SET budget = (
    SELECT COALESCE(SUM(d.amount), 0)
    FROM donation d
    JOIN district_category dc ON d.category_id = dc.id
    WHERE dc.district_id = district.id
)
WHERE id IN (-1, -2, -3);

INSERT INTO district_expense (amount, category_id, description, recorded_at)
VALUES
-- Uređenje ulica (-1): trošak 2000 (donacija 5000 → ostaje 3000)
(2000.00, -1, 'Asfaltiranje trotoara u Ulici Kneza Miloša.',         NOW() - INTERVAL '25 days'),
-- Uređenje parkova (-2): trošak 1200 (donacija 3000 → ostaje 1800)
(1200.00, -2, 'Postavljanje novih klupa i staza u parku.',           NOW() - INTERVAL '15 days'),
-- Rasveta (-3): trošak 800 (donacija 1500 → ostaje 700)
( 800.00, -3, 'Zamena 8 javnih svetiljki na Bulevaru Oslobođenja.',  NOW() - INTERVAL '7 days'),
-- Čistoća (-4): bez troška (donacija 2000 → ostaje 2000) — testiranje kategorije sa 0 troška
-- Zelenilo (-5): trošak 600 (donacija 1000 → ostaje 400)
( 600.00, -5, 'Sadnja 20 novih stabala duž ulice.',                  NOW() - INTERVAL '2 days')
-- Hitne popravke (-6): bez troška (donacija 800 → ostaje 800) — prikazuje pun iznos
ON CONFLICT DO NOTHING;

    -- ============================================================
-- SEED: Gradski objekti (4.6)
-- Pokriva: lista, glasanje, broj glasova, datum poslednjeg obilaska,
--          mesečna/godišnja statistika, istorija rezervacija
-- Koristi: district -1 (Vračar), district -2 (Stari Grad)
--          citizens u kvartu -1: -1,-4,-6,-9,-12,-15,-30,-31,-32,-33,-34
--          citizens u kvartu -2: -2,-5,-7,-10,-13
-- ============================================================

INSERT INTO city_object (id, name, description, district_id, vote_count, last_visit_date) VALUES
-- Vračar (-1): 4 objekta
(-1, 'Botanička bašta',       'Zelena oaza u srcu Vračara sa bogatom zbirkom biljaka.',     -1, 6,  '2026-05-15'),
(-2, 'Sportski centar Vračar','Moderan centar sa bazenima, teretanom i sportskim salama.',  -1, 3,  '2026-05-20'),
(-3, 'Gradska biblioteka',    'Biblioteka sa čitaonicom i digitalnim arhivom.',              -1, 5,  NULL),
(-4, 'Eko park',              'Novoizgrađen park namenjen ekološkoj edukaciji.',              -1, 0,  NULL),
-- Stari Grad (-2): 2 objekta
(-5, 'Kalemegdan',            'Tvrđava i park sa pogledom na ušće Save i Dunava.',           -2, 5,  '2026-05-25'),
(-6, 'Etnografski muzej',     'Muzej koji čuva tradiciju i kulturu Srbije.',                 -2, 2,  '2026-04-03')
ON CONFLICT (id) DO NOTHING;

-- ============================================================
-- Glasovi (UNIQUE citizen+object)
-- ============================================================
INSERT INTO city_object_vote (id, citizen_id, city_object_id, voted_at) VALUES
-- Botanička bašta (-1): 6 glasova
(-1,  -1,  -1, NOW() - INTERVAL '20 days'),
(-2,  -4,  -1, NOW() - INTERVAL '19 days'),
(-3,  -6,  -1, NOW() - INTERVAL '18 days'),
(-4,  -9,  -1, NOW() - INTERVAL '17 days'),
(-5,  -12, -1, NOW() - INTERVAL '16 days'),
(-6,  -15, -1, NOW() - INTERVAL '15 days'),
-- Sportski centar (-2): 3 glasa
(-7,  -1,  -2, NOW() - INTERVAL '10 days'),
(-8,  -4,  -2, NOW() - INTERVAL '9 days'),
(-9,  -6,  -2, NOW() - INTERVAL '8 days'),
-- Gradska biblioteka (-3): 5 glasova
(-10, -1,  -3, NOW() - INTERVAL '30 days'),
(-11, -4,  -3, NOW() - INTERVAL '29 days'),
(-12, -6,  -3, NOW() - INTERVAL '28 days'),
(-13, -9,  -3, NOW() - INTERVAL '27 days'),
(-14, -12, -3, NOW() - INTERVAL '26 days'),
-- Kalemegdan (-5): 5 glasova (citizens u kvartu -2)
(-15, -2,  -5, NOW() - INTERVAL '15 days'),
(-16, -5,  -5, NOW() - INTERVAL '14 days'),
(-17, -7,  -5, NOW() - INTERVAL '13 days'),
(-18, -10, -5, NOW() - INTERVAL '12 days'),
(-19, -13, -5, NOW() - INTERVAL '11 days'),
-- Etnografski muzej (-6): 2 glasa
(-20, -2,  -6, NOW() - INTERVAL '5 days'),
(-21, -5,  -6, NOW() - INTERVAL '4 days')
ON CONFLICT (id) DO NOTHING;

-- ============================================================
-- Rezervacije (obilasci)
-- Pokriva: istorija po objektu; mesečna statistika (maj 2026);
--          godišnja (2026); starije za kontrast (2025)
-- ============================================================
INSERT INTO city_object_reservation (id, city_object_id, district_id, reservation_date_start, reservation_date_end, created_at) VALUES
-- Botanička bašta, Vračar -- posećena 3x u 2026, 1x u 2025
(-1,  -1, -1, '2026-05-15', '2026-05-15', NOW() - INTERVAL '17 days'),
(-2,  -1, -1, '2026-03-20', '2026-03-20', NOW() - INTERVAL '73 days'),
(-3,  -1, -1, '2026-01-08', '2026-01-08', NOW() - INTERVAL '144 days'),
(-4,  -1, -1, '2025-11-12', '2025-11-12', NOW() - INTERVAL '202 days'),

-- Sportski centar, Vračar -- posećen 2x u 2026
(-5,  -2, -1, '2026-05-20', '2026-05-20', NOW() - INTERVAL '12 days'),
(-6,  -2, -1, '2026-02-14', '2026-02-14', NOW() - INTERVAL '108 days'),

-- Gradska biblioteka (-3) -- nikad posećena, nema rezervacija

-- Kalemegdan, Stari Grad -- posećen 3x u maju 2026
(-7,  -5, -2, '2026-05-25', '2026-05-25', NOW() - INTERVAL '7 days'),
(-8,  -5, -2, '2026-05-10', '2026-05-10', NOW() - INTERVAL '22 days'),
(-9,  -5, -2, '2026-05-01', '2026-05-01', NOW() - INTERVAL '31 days'),
(-10, -5, -2, '2026-03-10', '2026-03-10', NOW() - INTERVAL '83 days'),

-- Etnografski muzej, Stari Grad
(-11, -6, -2, '2026-04-03', '2026-04-03', NOW() - INTERVAL '59 days'),
(-12, -6, -2, '2025-12-20', '2025-12-20', NOW() - INTERVAL '163 days')
ON CONFLICT (id) DO NOTHING;
-- Sinhronizacija sekvenci za auto-increment
SELECT setval(pg_get_serial_sequence('city_object', 'id'),
    COALESCE((SELECT MAX(ABS(id)) FROM city_object), 1) + 1);
SELECT setval(pg_get_serial_sequence('city_object_vote', 'id'),
    COALESCE((SELECT MAX(ABS(id)) FROM city_object_vote), 1) + 1);
SELECT setval(pg_get_serial_sequence('city_object_reservation', 'id'),
    COALESCE((SELECT MAX(ABS(id)) FROM city_object_reservation), 1) + 1);

    -- ============================================================
-- === 2. SEED SCENARIJI (dodati/zamijeniti u seed.sql) ===
-- ============================================================
-- Scenariji koji se pokrivaju:
--   A) Normalna aktivna recenzija (0 prijava)
--   B) Recenzija sa ocenom < 3 i obrazloženjem
--   C) Recenzija uklonjena sa 10 prijava (normalnih citizens)
--   D) Recenzija uklonjena sa 5 prijava privilegovanih citizens
--      (-6 je Istaknut, -9 je Istaknut+Poverenja, -12 je Poverenja)
--   E) Citizen koji ima 4 uklonjene recenzije (ne može više da piše)
-- ============================================================
 
-- Očisti stare recenzije ako postoje
DELETE FROM coordinator_review_report WHERE review_id IN (
    SELECT id FROM coordinator_review WHERE district_id = -1
);
DELETE FROM coordinator_review WHERE district_id = -1;
 
-- === AKTIVNE RECENZIJE ===
INSERT INTO coordinator_review (id, citizen_id, district_id, rating, explanation, created_at, report_count, is_removed, privileged_report_count)
VALUES
-- A) Normalna ocena 5, bez prijava (citizen -1, prošli mesec)
(-1, -1, -1, 5, NULL,
    NOW() - INTERVAL '20 days', 0, FALSE, 0),
 
-- B) Ocena 2 sa obrazloženjem, bez prijava (citizen -4)
(-2, -4, -1, 2, 'Koordinator retko odgovara na zahteve građana.',
    NOW() - INTERVAL '18 days', 0, FALSE, 0),
 
-- C) Ocena 4, ima 3 prijave ali još nije uklonjena (citizen -15)
(-3, -15, -1, 4, NULL,
    NOW() - INTERVAL '15 days', 3, FALSE, 0),
 
-- D) Recenzija uklonjena — 10 normalnih prijava (citizen -30)
(-4, -30, -1, 1, 'Loš rad koordinatora.',
    NOW() - INTERVAL '40 days', 10, TRUE, 0),
 
-- E) Recenzija uklonjena — 5 privilegovanih prijava (citizen -31)
(-5, -31, -1, 3, NULL,
    NOW() - INTERVAL '35 days', 5, TRUE, 5),
 
-- F) Citizen -32 ima 3 uklonjene recenzije — ne može više da piše (>= 3)
(-6,  -32, -1, 2, 'Prva uklonjena recenzija.',  NOW() - INTERVAL '120 days', 10, TRUE, 0),
(-7,  -32, -1, 1, 'Druga uklonjena recenzija.',  NOW() - INTERVAL '90 days',  10, TRUE, 0),
(-8,  -32, -1, 2, 'Treća uklonjena recenzija.',  NOW() - INTERVAL '60 days',  10, TRUE, 0),

-- G) Recenzija sa 9 prijava — još nije uklonjena, prijavom normalnog citizena dostiže 10 → uklonjena
(-9, -33, -1, 2, 'Koordinator ignoriše pritužbe.', NOW() - INTERVAL '25 days', 9, FALSE, 0),

-- H) Recenzija sa 4 privilegovane prijave — nije uklonjena, prijavom privilegovanog dostiže 5 → uklonjena
(-10, -34, -1, 1, 'Nikad nije dostupan.', NOW() - INTERVAL '22 days', 4, FALSE, 4),

-- I) Citizen -9 ima recenziju iz prošlog meseca — može da napravi novu (ovaj mesec slobodan)
(-11, -9, -1, 4, NULL, NOW() - INTERVAL '35 days', 0, FALSE, 0)

ON CONFLICT (id) DO NOTHING;
 
-- === PRIJAVE RECENZIJA ===
 
-- Scenarij C: 3 prijave na recenziji -3 (normalni citizens)
INSERT INTO coordinator_review_report (review_id, citizen_id, reported_at)
VALUES
(-3, -1,  NOW() - INTERVAL '14 days'),
(-3, -4,  NOW() - INTERVAL '13 days'),
(-3, -6,  NOW() - INTERVAL '12 days')
ON CONFLICT DO NOTHING;
 
-- Scenarij D: 10 prijava na recenziji -4 (uklonjena normalno)
-- 10 razlicitih citizens iz kvarta -1
INSERT INTO coordinator_review_report (review_id, citizen_id, reported_at)
VALUES
(-4, -1,  NOW() - INTERVAL '39 days'),
(-4, -4,  NOW() - INTERVAL '38 days'),
(-4, -6,  NOW() - INTERVAL '37 days'),
(-4, -9,  NOW() - INTERVAL '36 days'),
(-4, -12, NOW() - INTERVAL '35 days'),
(-4, -15, NOW() - INTERVAL '34 days'),
(-4, -33, NOW() - INTERVAL '33 days'),
(-4, -34, NOW() - INTERVAL '32 days'),
(-4, -30, NOW() - INTERVAL '31 days'),
(-4, -31, NOW() - INTERVAL '30 days')
ON CONFLICT DO NOTHING;
 
-- Scenarij E: 5 prijava od privilegovanih na recenziji -5
INSERT INTO coordinator_review_report (review_id, citizen_id, reported_at)
VALUES
(-5, -6,  NOW() - INTERVAL '34 days'),  -- Istaknut građanin
(-5, -9,  NOW() - INTERVAL '33 days'),  -- Istaknut + Poverenja
(-5, -12, NOW() - INTERVAL '32 days'),  -- Poverenja
(-5, -1,  NOW() - INTERVAL '31 days'),  -- normalan
(-5, -4,  NOW() - INTERVAL '30 days');   -- normalan (5 ukupno => uklonjena)

INSERT INTO district_meeting_vote (id, citizen_id, meeting_id, preferred_date) VALUES
(-1, -1, -1, '2026-06-10')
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

INSERT INTO assembly (id, scheduled_time, status, building_id)
VALUES
    -- Buduća skupština (>24h) — za testiranje RegisterAttendance i SuggestTheme
    (-1, NOW() + INTERVAL '10 days', 'Scheduled', -1),

    -- Skupština unutar 24h sa malo prisustva — testira auto-otkazivanje
    -- (pri prvom učitavanju stranice treba postati Canceled jer nema >50%)
    (-2, NOW() + INTERVAL '12 hours', 'Scheduled', -1),

    -- Skupština za zgradu -2
    (-3, NOW() + INTERVAL '5 days', 'Scheduled', -2),

    -- Prošla skupština — za prikaz historije
    (-4, NOW() - INTERVAL '7 days', 'Confirmed', -1)
ON CONFLICT DO NOTHING;

-- Inicijalne teme skupština
INSERT INTO initial_assembly_theme (id, assembly_id, description)
VALUES
    (-1, -1, 'Uređenje zajedničkih prostorija'),
    (-2, -1, 'Popravka lifta'),
    (-3, -2, 'Hitna sanacija krovišta'),
    (-4, -3, 'Parking prostor'),
    (-5, -4, 'Usvajanje kućnog reda 2026.'),
    (-6, -2, 'Test tema 1'),
    (-7, -3, 'Test tema 2'),
    (-8, -4, 'Test tema 3')
ON CONFLICT DO NOTHING;

-- Predložene teme od stanara (is_approved=false)
-- user_id -3 i -4 su stanari u zgradi -1 (vidi building_membership u seed-u)
INSERT INTO suggested_assembly_theme (id, assembly_id, description, user_id, is_approved)
VALUES
    (-1, -1, 'Problem sa bukom u prizemlju', -3, false),
    (-2, -1, 'Zamena interfona', -4, false),
    (-3, -4, 'Renovacija ulaznih vrata', -3, true),   -- odobrena od menadžera
    (-4, -2, 'Predlozena test tema 1', -36, false),
    (-5, -3, 'Predlozena test tema 2', -37, false),
    (-6, -3, 'Predlozena test tema 3', -38, false),
    (-7, -4, 'Predlozena test tema 4', -39, false),
    (-8, -4, 'Predlozena test tema 5', -40, false)
ON CONFLICT DO NOTHING;

-- Registracije prisustva za skupštinu -4 (Confirmed — istorija)
-- apartment_id -1 = stan 101 (building -1, floor -1), apartment_id -3 = stan 201, -5 = 301
INSERT INTO apartment_assembly_response (assembly_id, apartment_id, has_accepted)
VALUES
    (-4, -1, true),
    (-4, -3, true),
    (-1, -3, true),
    (-4, -5, true);

(-5, -4,  NOW() - INTERVAL '30 days')   -- normalan (5 ukupno => uklonjena)
ON CONFLICT DO NOTHING;

-- Scenarij G: 9 prijava na recenziji -9 (jedna prijavom normalnog citizena → 10 → uklonjena)
-- Ovih 9 su već ubrojane u seed; ti se uloguješ kao citizen -15 (normalan) i prijaviš -9
INSERT INTO coordinator_review_report (review_id, citizen_id, reported_at)
VALUES
(-9, -1,  NOW() - INTERVAL '24 days'),
(-9, -4,  NOW() - INTERVAL '23 days'),
(-9, -6,  NOW() - INTERVAL '22 days'),
(-9, -12, NOW() - INTERVAL '21 days'),
(-9, -30, NOW() - INTERVAL '20 days'),
(-9, -31, NOW() - INTERVAL '19 days'),
(-9, -32, NOW() - INTERVAL '18 days'),
(-9, -34, NOW() - INTERVAL '17 days'),
(-9, -9, NOW() - INTERVAL '16 days')
ON CONFLICT DO NOTHING;

-- Scenarij H: 4 privilegovane prijave na recenziji -10 (jedna prijavom privilegovanog → 5 → uklonjena)
-- Ovih 4 su već ubrojane u seed; ti se uloguješ kao citizen -34 (DistinguishedCitizen) i prijaviš -10
INSERT INTO coordinator_review_report (review_id, citizen_id, reported_at)
VALUES
(-10, -6,  NOW() - INTERVAL '21 days'),  -- Istaknut građanin
(-10, -9,  NOW() - INTERVAL '20 days'),  -- Istaknut + Poverenja
(-10, -12, NOW() - INTERVAL '19 days'),  -- Poverenja
(-10, -33, NOW() - INTERVAL '18 days')   -- DistinguishedCitizen (10 organizovanih)
ON CONFLICT DO NOTHING;
 
-- Sinhronizacija sekvenci
SELECT setval(pg_get_serial_sequence('coordinator_review', 'id'),
    COALESCE((SELECT MAX(ABS(id)) FROM coordinator_review), 1) + 1);
SELECT setval(pg_get_serial_sequence('coordinator_review_report', 'id'),
    COALESCE((SELECT MAX(id) FROM coordinator_review_report), 1) + 1);
SELECT setval(pg_get_serial_sequence('district_category', 'id'),
    COALESCE((SELECT MAX(ABS(id)) FROM district_category), 1) + 1);
SELECT setval(pg_get_serial_sequence('donation', 'id'),
    COALESCE((SELECT MAX(ABS(id)) FROM donation), 1) + 1);
SELECT setval(pg_get_serial_sequence('district_expense', 'id'),
    COALESCE((SELECT MAX(ABS(id)) FROM district_expense), 1) + 1);
 