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
(-12, 'lazar', 'lazar123', 'Lazar', 'Lazarević', '1998-08-22', 'Citizen');

INSERT INTO country (id, name, label) VALUES
(-1, 'Srbija', 'SRB'),
(-2, 'Hrvatska', 'HRV'),
(-3, 'Bosna i Hercegovina', 'BIH');

INSERT INTO city (id, name, country_id) VALUES
(-1, 'Beograd', -1),
(-2, 'Novi Sad', -1),
(-3, 'Niš', -1),
(-4, 'Zagreb', -2),
(-5, 'Split', -2),
(-6, 'Sarajevo', -3),
(-7, 'Banja Luka', -3);

INSERT INTO address (id, street, number) VALUES
(-1, 'Knez Mihailova', 10),
(-2, 'Bulevar Kralja Aleksandra', 50),
(-3, 'Nemanjina', 20),
(-4, 'Ilica', 30),
(-5, 'Obala', 15);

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
(-10, 'Banjalučka Pivara', -7);

INSERT INTO building(id, manager_id, address_id, neighborhood_id, city_id, number_of_floors) VALUES
(-1, -1, -1, -1, -1, 2),
(-2, -2, -2, -2, -1, 3),
(-3, -1, -3, -3, -1, 3),
(-4, -2, -4, -4, -2, 4);

INSERT INTO floor (id, building_id, number) VALUES
(-1, -1, 1),
(-2, -1, 2),
(-3, -2, 1),
(-4, -2, 2),
(-5, -2, 3),
(-6, -3, 1),
(-7, -3, 2),
(-8, -3, 3),
(-9, -4, 1),
(-10, -4, 2),
(-11, -4, 3),
(-12, -4, 4);

INSERT INTO apartment(id, floor_id, number) VALUES
(-1, -1, 101),
(-2, -1, 102),
(-3, -2, 201),
(-4, -2, 202),
(-5, -3, 301),
(-6, -3, 302),
(-7, -4, 401),
(-8, -4, 402),
(-9, -5, 501),
(-10, -5, 502),
(-11, -6, 601),
(-12, -6, 602),
(-13, -9, 101),
(-14, -9, 102);

INSERT INTO building_image(id, building_id, url) VALUES
(-1, -1, 'path/to/image1.jpg'),
(-2, -2, 'path/to/image2.jpg'),
(-3, -3, 'path/to/image3.jpg'),
(-4, -4, 'path/to/image4.jpg');

INSERT INTO building_access_request(id, user_id, building_id, apartment_number, created_at, status) VALUES
(-1, -3, -1, 101, '2026-01-15', 'pending'),
(-2, -4, -2, 102, '2026-01-16', 'pending'),
(-3, -3, -4, 101, '2025-12-12', 'rejected'),
(-4, -3, -4, 101, '2025-12-15', 'pending'),
(-5, -3, -2, 102, '2026-01-16', 'pending'),
(-6, -4, -2, 202, '2026-01-18', 'pending');

INSERT INTO building_membership(id, user_id, building_id, floor_number, apartment_number, join_date) VALUES
(-1, -3, -2, 1, 102, '2026-02-15');

INSERT INTO street(id, name, start_number, end_number) VALUES
(-1, 'Knez Mihailova', 1, 100),
(-2, 'Bulevar Kralja Aleksandra', 10, 150),
(-3, 'Nemanjina', 5, 120),
(-4, 'Ilica', 1, 200),
(-5, 'Obala', 15, 180);

INSERT INTO district(id, coordinator_id, name, description, city_id, budget) VALUES
(-1, -5, 'Vračar', 'Istorijski deo Beograda sa bogatom kulturnom baštinom i znamenitostima.', -1, 500000.00),
(-2, -6, 'Stari Grad', 'Centralna opština sa najbogatijom koncentracijom poslovnih i kulturnih sadržaja.', -1, 450000.00),
(-3, -5, 'Novo Polje', 'Moderniji deo Novog Sada sa razvojnim potencijalom i dobrom infrastrukturom.', -2, 350000.00);

INSERT INTO district_street(district_id, street_id) VALUES
(-1, -1),
(-1, -2),
(-2, -3),
(-2, -4),
(-3, -5);

INSERT INTO district_image(id, district_id, url) VALUES
(-1, -1, 'path/to/district_image1.jpg'),
(-2, -2, 'path/to/district_image2.jpg'),
(-3, -3, 'path/to/district_image3.jpg');

INSERT INTO citizen (id, user_id, address_id, current_district_id) VALUES
(-1, -7, -1, -1),
(-2, -9, -2, -2),
(-3, -10, -3, -3),
(-4, -11, -3, -1),
(-5, -12, -4, -2)
ON CONFLICT (user_id) DO NOTHING;

INSERT INTO district_access_request(id, citizen_id, district_id, created_at, status, rejection_reason) VALUES
(-1, -1, -1, '2026-02-22', 'pending', NULL),
(-2, -2, -2, '2026-02-23', 'pending', NULL),
(-3, -3, -3, '2026-02-24', 'pending', NULL),
(-4, -4, -3, '2026-02-25', 'pending', NULL);


INSERT INTO servicer_service (id, provider_id, name, description, payment_type, city_id) VALUES
(-1, -8, 'Popravka bojlera', 'Dijagnostika i popravka kvarova na bojlerima.', 0, -2),
(-2, -8, 'Montaža klime', 'Montaža i osnovno puštanje klima uređaja u rad.', 1, -2);

INSERT INTO servicer_service_price (id, service_id, amount, valid_from, valid_to) VALUES
(-1, -1, 2500.00, '2026-04-01', '2026-12-31'),
(-2, -2, 18000.00, '2026-04-01', '2026-12-31');

INSERT INTO servicer_service_image (id, service_id, path) VALUES
(-1, -1, 'Images/Services/boiler1.jpg'),
(-2, -2, 'Images/Services/airconditioner1.jpg');

INSERT INTO servicer_forum (id, creator_id, title, description, creation_time, status) VALUES
(-1, -8, 'Šta raditi sa kamencem?', 'Da li imate provereno sredstvo za skidanje kamenca iz bojlera?', '2026-04-10 10:00:00', 0),
(-2, -8, 'Preporuka za montažu klima', 'Koji nosači su vam se pokazali najbolje za spoljne jedinice?', '2026-04-11 09:30:00', 1);

INSERT INTO servicer_forum_comment (id, forum_id, author_id, author_city_id, content, creation_time) VALUES
(-1, -1, -8, -2, 'Ja prvo proverim stepen zapušenosti, pa tek onda biram sredstvo.', '2026-04-10 10:20:00'),
(-2, -1, -8, -2, 'Kod tvrdokornog kamenca se najbolje pokazalo mehaničko čišćenje uz hemiju.', '2026-04-10 11:10:00');

INSERT INTO servicer_comment_reaction (id, comment_id, author_id, type) VALUES
(-1, -1, -8, 0);
