SELECT 
    d.id, d.name, d.description, d.city_id, d.budget, d.coordinator_id,
    u.id, u.username, u.password, u.name, u.surname, u.birthday, u.role,
    ci.id, ci.name,
    co.id, co.name, co.label,
    COUNT(CASE WHEN (CURRENT_DATE - dm.join_date) < 30 THEN 1 END) as new_citizens,
    COUNT(CASE WHEN dm.last_activity_date > CURRENT_DATE - 30 THEN 1 END) as active_citizens,
    COUNT(CASE WHEN dm.last_activity_date IS NULL OR dm.last_activity_date <= CURRENT_DATE - 30 THEN 1 END) as inactive_citizens,
    COUNT(CASE WHEN dm.is_prominent THEN 1 END) as prominent_citizens,
    COUNT(CASE WHEN dm.is_trusted THEN 1 END) as trusted_citizens
FROM district d
LEFT JOIN district_membership dm ON d.id = dm.district_id
JOIN users u ON d.coordinator_id = u.id
JOIN city ci ON d.city_id = ci.id
JOIN country co ON ci.country_id = co.id
WHERE d.coordinator_id = -5
GROUP BY d.id, d.name, d.description, d.city_id, d.budget, d.coordinator_id,
         u.id, u.username, u.password, u.name, u.surname, u.birthday, u.role,
         ci.id, ci.name, co.id, co.name, co.label